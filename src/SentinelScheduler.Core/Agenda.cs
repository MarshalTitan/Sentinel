using System.Text.Json;
using System.Text.Json.Serialization;

namespace SentinelScheduler.Core;

public sealed record Approved(string Plugin, int Minutes, uint RowId = 0);
public sealed record Appointment(Guid Id, Approved Activity, DateTimeOffset Due, int Interval = 0, int Priority = 3)
{
    // Only locally edited appointments can opt in. Plan imports accept Approved[] only.
    public bool Launch { get; init; }
    public long Attempted { get; init; }
}
public sealed record Slot(Appointment Item, DateTimeOffset Requested, DateTimeOffset Starts, DateTimeOffset Ends, bool Reserved, int Gap)
{
    public bool Preview { get; init; }
    public bool CrossesDay => Ends.LocalDateTime.Date > Requested.LocalDateTime.Date;
    public bool Moved => Starts - Requested >= TimeSpan.FromMinutes(1);
}
public sealed record Sample(string Plugin, uint Row, int Minutes, DateTimeOffset Ended);

public sealed class Agenda
{
    public List<Appointment> Items { get; set; } = [];
    public List<Sample> Completed { get; set; } = [];
    public TravelHistory Travel { get; set; } = new();
    public int Lead { get; set; } = 10;
    public bool Alerts { get; set; }
    public static readonly string[] Plugins = ["SentinelHub","SentinelGoals","SentinelReset","SentinelLeves","SentinelWorkshop",
        "SentinelInventory","SentinelExchange","SentinelAzure","SentinelAtlas","SentinelFarms","SentinelGlamour","SentinelSpoils",
        "SentinelTrain","SRankSentinel","SentinelDuo","SentinelScheduler","SentinelRoster","SentinelRewind","SentinelHUD",
        "SentinelRelay","ClassySentinel","SentinelProfiles","SentinelPrism"];
    private static readonly JsonSerializerOptions Options = new() { MaxDepth = 6, UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow };
    private static bool Valid(Approved? item) => item is { Minutes: >= 1 and <= 1440 } && Plugins.Contains(item.Plugin);
    public void Clean()
    {
        Items = (Items ?? []).Where(i => i is not null && i.Id != Guid.Empty && Valid(i.Activity) && i.Due.Year is >= 2000 and < 2200 &&
            i.Interval is 0 or 1 or 7 && i.Priority is >=1 and <=5).DistinctBy(i => i.Id).Take(128).ToList();
        Completed = (Completed ?? []).Where(c => c is { Minutes: >= 1 and <= 1440 } && Plugins.Contains(c.Plugin)).TakeLast(512).ToList();
        (Travel ??= new()).Clean();
        Lead = Math.Clamp(Lead, 0, 120);
    }

    public int Estimate(string plugin, uint row) => (int)Math.Round(Completed.Where(c=>c.Plugin==plugin && c.Row==row)
        .TakeLast(10).Select(c=>c.Minutes).DefaultIfEmpty(0).Average());

    public bool ImportDuo(string? json,DateTimeOffset now)
    {
        if(json is not {Length:>1 and <=1024})return false;
        try
        {
            using var doc=JsonDocument.Parse(json);
            var el=doc.RootElement;
            if(el.ValueKind!=JsonValueKind.Object || !el.TryGetProperty("Ready",out var ready) ||
                !el.TryGetProperty("Accepted",out var accepted) || ready.ValueKind!=JsonValueKind.True ||
                accepted.ValueKind!=JsonValueKind.True || !el.TryGetProperty("Minutes",out var length) ||
                length.ValueKind!=JsonValueKind.Number || !length.TryGetInt32(out var minutes))return false;
            return Import(JsonSerializer.Serialize(new[]{new Approved("SentinelDuo",minutes)}),now);
        }
        catch(JsonException){return false;}
    }

    public bool Import(string json, DateTimeOffset now)
    {
        if (json is not { Length: >1 and <=8192 }) return false;
        Approved[]? plan;
        try { plan = JsonSerializer.Deserialize<Approved[]>(json, Options); }
        catch (JsonException) { return false; }
        if (plan is not { Length: >= 1 and <=24 } || Items.Count+plan.Length > 128 || !plan.All(Valid)) return false;
        var start = DateTimeOffset.FromUnixTimeSeconds((now.ToUnixTimeSeconds()/60+1)*60);
        List<Appointment> added = [];
        foreach (var a in plan)
        {
            if (Items.Any(i=>i.Activity == a && (i.Due-start).Duration() < TimeSpan.FromMinutes(2))) return false;
            added.Add(new(Guid.NewGuid(), a, start));
            start = start.AddMinutes(a.Minutes);
        }
        Items.AddRange(added);
        return true;
    }

    // Recurrences use local wall time. If a clock gap suppresses a time, use the next valid hour.
    public static DateTimeOffset Shift(DateTimeOffset time, int days)
    {
        var local = DateTime.SpecifyKind(time.LocalDateTime.AddDays(days), DateTimeKind.Unspecified);
        if (TimeZoneInfo.Local.IsInvalidTime(local)) local = local.AddHours(1);
        return new DateTimeOffset(local, TimeZoneInfo.Local.GetUtcOffset(local));
    }

    public void Finish(Appointment a, DateTimeOffset now, DateTimeOffset? started)
    {
        if (!Items.Remove(a)) return;
        if (started is { } t && t < now && now - t <= TimeSpan.FromDays(1))
        {
            Completed.Add(new(a.Activity.Plugin,a.Activity.RowId,(int)Math.Ceiling((now-t).TotalMinutes),now));
            if (Completed.Count>512) Completed.RemoveAt(0);
        }
        if (a.Interval>0) Items.Add(Next(a,now));
    }

    private static Appointment Next(Appointment item, DateTimeOffset now)
    {
        var next = Shift(item.Due, item.Interval);
        if (next < now)
        {
            // Advance by whole cycles to keep the weekly weekday even for a long overdue slot.
            var days = (now.LocalDateTime.Date - next.LocalDateTime.Date).Days;
            next = Shift(next,Math.Max(0,days / item.Interval * item.Interval));
        }
        if (next <= now) next = Shift(next,item.Interval);
        return item with { Due = next };
    }

    public static bool Queue(string id) => id is "SentinelLeves" or "SentinelWorkshop";
    public static bool Eligible(Appointment a) => a.Activity.RowId == 0 && Queue(a.Activity.Plugin);

    // The game grants three allowances every twelve hours. A missing clock
    // reading cannot establish a deadline and must never authorize a start.
    public static DateTimeOffset? AllowanceCap(int balance,long next,DateTimeOffset now)
    {
        if (balance is < 0 or > 100) return null;
        if (balance == 100) return now;
        if (next <= now.ToUnixTimeSeconds() || next > now.AddHours(12).ToUnixTimeSeconds()) return null;
        return DateTimeOffset.FromUnixTimeSeconds(next).AddHours(12*((99-balance)/3));
    }

    public Appointment? DueQueue(string plugin, DateTimeOffset now) =>
        Items.Where(i => i.Launch && Eligible(i) && i.Activity.Plugin == plugin &&
            i.Due <= now && now < i.Due.AddMinutes(i.Activity.Minutes) &&
            i.Attempted < i.Due.ToUnixTimeSeconds())
        .OrderBy(i => i.Priority).ThenBy(i => i.Due).FirstOrDefault();

    // Do not manufacture a completion sample. Missed launch windows expire even
    // during logout, while reminder-only entries keep their outstanding occurrence.
    public bool AdvanceQueues(DateTimeOffset now, Guid timer)
    {
        bool changed = false;
        for (int i = 0; i < Items.Count; ++i)
        {
            var a = Items[i];
            if (!a.Launch || a.Interval == 0 || a.Id == timer || !Eligible(a) ||
                a.Due.AddMinutes(a.Activity.Minutes) > now) continue;
            Items[i] = Next(a, now.AddMinutes(-a.Activity.Minutes));
            changed = true;
        }
        return changed;
    }

    // Persist BEFORE asking an optional IPC provider. A declined request or lost
    // reply consumes this occurrence. A write failure must never trigger a start.
    public bool Reserve(Appointment a, DateTimeOffset now, Func<bool> persist)
    {
        int index = Items.IndexOf(a);
        if (index < 0 || DueQueue(a.Activity.Plugin, now) != a) return false;
        Items[index] = a with { Attempted = a.Due.ToUnixTimeSeconds() };
        try { if (persist()) return true; }
        catch (Exception) { }
        Items[index] = a;
        return false;
    }

    private IEnumerable<(Appointment Item, bool Preview)> Occurrences(DateTimeOffset now, bool previewWeek)
    {
        var end = now.LocalDateTime.Date.AddDays(7);
        foreach (var entry in Items)
        {
            yield return (entry,false);
            if (!previewWeek || entry.Interval is not (1 or 7)) continue;
            var future = Next(entry,now);
            while (future.Due.LocalDateTime.Date < end)
            {
                yield return (future,true);
                future = Next(future,now);
            }
        }
    }

    public Slot[] Project(DateTimeOffset now, IEnumerable<ScheduleRow> windows, Guid active, DateTimeOffset started, bool previewWeek=false)
    {
        var reservations=windows.Where(w=>w.IsPending && w.Window.Closes>now).OrderBy(w=>w.PrepareAt).ToArray();
        var cursor=now;
        var result=new List<Slot>();
        foreach (var (item, preview) in Occurrences(now,previewWeek)
            .OrderByDescending(i => !i.Preview && i.Item.Id==active)
            .ThenBy(i => i.Item.Due).ThenBy(i => i.Item.Priority))
        {
            var running = !preview && item.Id == active;
            var start = running ? started : item.Due < cursor ? cursor : item.Due;
            var end = start.AddMinutes(item.Activity.Minutes);
            if (running && end <= now) end=now.AddMinutes(1);
            bool reserved=false;
            foreach (var window in reservations)
            {
                if (start >= window.Window.Closes || end<=window.PrepareAt) continue;
                reserved=true;
                if (!running)
                {
                    start=window.Window.Closes;
                    end=start.AddMinutes(item.Activity.Minutes);
                }
            }
            var free = cursor;
            int gap = 0;
            foreach(var block in reservations)
            {
                if (block.Window.Closes<=free || block.PrepareAt>=start) continue;
                gap += (int)Math.Max(0,(block.PrepareAt-free).TotalMinutes);
                free = block.Window.Closes;
            }
            gap+=(int)Math.Max(0,(start-free).TotalMinutes);
            result.Add(new(item,item.Due,start,end,reserved,gap) { Preview=preview });
            cursor=end;
        }
        return result.ToArray();
    }
}
