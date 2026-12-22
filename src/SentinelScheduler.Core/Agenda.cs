using System.Text.Json;
using System.Text.Json.Serialization;

namespace SentinelScheduler.Core;

public sealed record Approved(string Plugin, int Minutes, uint RowId = 0);
public sealed record Appointment(Guid Id, Approved Activity, DateTimeOffset Due, int Interval = 0, int Priority = 3);
public sealed record Slot(Appointment Item, DateTimeOffset Requested, DateTimeOffset Starts, DateTimeOffset Ends, bool Reserved, int Gap)
{
    public bool Moved => Starts - Requested >= TimeSpan.FromMinutes(1);
}
public sealed record Sample(string Plugin, uint Row, int Minutes, DateTimeOffset Ended);

public sealed class Agenda
{
    public List<Appointment> Items { get; set; } = [];
    public List<Sample> Completed { get; set; } = [];
    public int Lead { get; set; } = 10;
    public bool Alerts { get; set; }
    public static readonly string[] Plugins = ["SentinelHub","SentinelGoals","SentinelReset","SentinelLeves","SentinelWorkshop",
        "SentinelInventory","SentinelExchange","SentinelAzure","SentinelAtlas","SentinelFarms","SentinelGlamour","SentinelSpoils",
        "SentinelTrain","SRankSentinel","SentinelDuo","SentinelScheduler","SentinelRoster","SentinelRewind","SentinelHUD",
        "SentinelRelay","ClassySentinel","SentinelProfiles"];
    private static readonly JsonSerializerOptions Options = new() { MaxDepth = 6, UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow };
    private static bool Valid(Approved? item) => item is { Minutes: >= 1 and <= 1440 } && Plugins.Contains(item.Plugin);
    public void Clean()
    {
        Items = (Items ?? []).Where(i => i is not null && i.Id != Guid.Empty && Valid(i.Activity) && i.Due.Year is >= 2000 and < 2200 &&
            i.Interval is 0 or 1 or 7 && i.Priority is >=1 and <=5).DistinctBy(i => i.Id).Take(128).ToList();
        Completed = (Completed ?? []).Where(c => c is { Minutes: >= 1 and <= 1440 } && Plugins.Contains(c.Plugin)).TakeLast(512).ToList();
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
        if (a.Interval>0)
        {
            var next = Shift(a.Due, a.Interval);
            if (next < now) next = Shift(next, Math.Max(0,(now.LocalDateTime.Date-next.LocalDateTime.Date).Days / a.Interval * a.Interval));
            if (next <= now) next=Shift(next,a.Interval);
            Items.Add(a with { Due=next });
        }
    }

    public Slot[] Project(DateTimeOffset now, IEnumerable<ScheduleRow> windows, Guid active, DateTimeOffset started)
    {
        var reservations=windows.Where(w=>w.IsPending && w.Window.Closes>now).OrderBy(w=>w.PrepareAt).ToArray();
        var cursor=now;
        var result=new List<Slot>();
        foreach (var item in Items.OrderByDescending(i=>i.Id==active).ThenBy(i=>i.Due).ThenBy(i=>i.Priority))
        {
            var start = item.Id == active ? started : item.Due < cursor ? cursor : item.Due;
            bool reserved=false;
            foreach (var window in reservations)
            {
                if (start >= window.Window.Closes || start.AddMinutes(item.Activity.Minutes)<=window.PrepareAt) continue;
                reserved=true;
                if (item.Id!=active) start=window.Window.Closes;
            }
            var end=start.AddMinutes(item.Activity.Minutes);
            if (end<=now) end=now.AddMinutes(1);
            var free = cursor;
            int gap = 0;
            foreach(var block in reservations)
            {
                if (block.Window.Closes<=free || block.PrepareAt>=start) continue;
                gap += (int)Math.Max(0,(block.PrepareAt-free).TotalMinutes);
                free = block.Window.Closes;
            }
            gap+=(int)Math.Max(0,(start-free).TotalMinutes);
            result.Add(new(item,item.Due,start,end,reserved,gap));
            cursor=end;
        }
        return result.ToArray();
    }
}
