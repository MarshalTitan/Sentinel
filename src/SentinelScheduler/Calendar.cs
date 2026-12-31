using System.Text.Json;
using SentinelCore.UI;
using ActivityOffer = SentinelCore.Ipc.ActivityOffer;
using Dalamud.Bindings.ImGui;
using Dalamud.Plugin.Ipc;
using SentinelScheduler.Core;
using SentinelCore.Diagnostics;

namespace SentinelScheduler;

public sealed partial class Plugin
{
    private ICallGateProvider<string,bool>? planPort;
    private ICallGateProvider<string,bool>? drawHubPort;
    private ulong owner;
    private DateTimeOffset nextAllowanceCheck, nextTravelSave;
    private bool capAnnounced;

    private void CheckAllowances(DateTimeOffset now,Agenda book)
    {
        if (now < nextAllowanceCheck) return;
        nextAllowanceCheck=now.AddSeconds(30);
        window.AllowanceTip="";
        try
        {
            var port=pluginInterface.GetIpcSubscriber<string>("Sentinel.SentinelLeves.Live.v1");
            if (!port.HasFunction || port.InvokeFunc() is not {Length:>1 and <=32768} json) return;
            using var doc=JsonDocument.Parse(json);
            var data=doc.RootElement;
            if (!data.TryGetProperty("Allowances",out var count) || !count.TryGetInt32(out int balance) ||
                !data.TryGetProperty("NextAllowance",out var next) || !next.TryGetInt64(out long tick) ||
                Agenda.AllowanceCap(balance,tick,now) is not {} cap) return;
            string deadline=balance>=100?"At the allowance cap.":$"Estimated cap {cap.ToLocalTime():ddd MMM dd HH:mm}.";
            bool soon=cap<=now.AddHours(12);
            window.AllowanceTip=$"Leves · {balance}/100. {deadline}"+(soon?" Review your queue and reserve before the next grant.":"");
            if (!soon) capAnnounced=false;
            else if (!capAnnounced && book.Alerts && monitor.Mode==MonitorMode.Monitoring)
            {
                capAnnounced=true;
                announce(window.AllowanceTip);
            }
        }
        catch { /* Leves is optional. Never infer a balance when its data is unavailable. */ }
    }
    private string? calendarPath;
    private readonly HashSet<(Guid,long)> announced=[];
    private readonly PlanningPort planning;
    private readonly Action<string> announce;
    private sealed record Preferences(bool ReducedMotion,bool TimesInUtc,bool Notifications);
    private string Backup()=>JsonSerializer.Serialize(new Preferences(configuration.ReducedMotion,configuration.TimesInUtc,configuration.Notifications));
    private bool Restore(string json,bool apply)
    {
        using var doc=JsonDocument.Parse(json);
        if(doc.RootElement.ValueKind!=JsonValueKind.Object || doc.RootElement.EnumerateObject().Count()!=3)return false;
        foreach(var key in new[]{"ReducedMotion","TimesInUtc","Notifications"})
            if(!doc.RootElement.TryGetProperty(key,out var field) || field.ValueKind is not (JsonValueKind.True or JsonValueKind.False))return false;
        if(apply && JsonSerializer.Deserialize<Preferences>(json) is {} p)
        {
            configuration.ReducedMotion=p.ReducedMotion;configuration.TimesInUtc=p.TimesInUtc;
            configuration.Notifications=p.Notifications;Save();
        }
        return true;
    }
    private bool AddDuo()
    {
        if(!Local() || window.Book is not {} book)return false;
        try
        {
            var ipc=pluginInterface.GetIpcSubscriber<string>("Sentinel.SentinelDuo.Plan.v1");
            if(!ipc.HasFunction || !book.ImportDuo(ipc.InvokeFunc(),monitor.Now))return false;
            if(SaveCalendar()){window.CalendarChanged=true;return true;}
            book.Items.RemoveAt(book.Items.Count-1);
        }
        catch { }
        return false;
    }
    private IEnumerable<ActivityOffer> Offers()
    {
        if(!Local())yield break;
        foreach(var row in monitor.Plan.Schedule.Where(r=>r.IsPending && r.Window.Closes>monitor.Now).Take(4))
        {
            var ocean=row.Window.Kind==ActivityKind.OceanFishing;
            var until=(int)Math.Ceiling((row.Window.Opens-monitor.Now).TotalMinutes);
            yield return new("Fishing",ocean?"Prepare for Ocean Fishing":"Prepare for a Big Fish window",
                until<=0?"Window open":$"Scheduled window opens in {until} minutes","Fishing opportunity",
                Math.Clamp((int)configuration.Planning.Buffer(row.Window.Kind).TotalMinutes,1,720),
                until<=45?90:30,50,DeadlineUtc:row.Window.Closes.ToUnixTimeSeconds());
        }
        foreach(var s in window.Slots.Where(s=>!s.Preview && s.Starts<=monitor.Now.AddHours(3)).Take(2))
            yield return new(s.Item.Activity.Plugin=="SentinelDuo"?"Duo":"Daily",
                $"Calendar · {s.Item.Activity.Plugin}",$"Planned {s.Starts.ToLocalTime():ddd HH:mm}","Your scheduled activity",
                s.Item.Activity.Minutes,65,40,DeadlineUtc:s.Ends.ToUnixTimeSeconds());
    }

    private void OpenPlanPort()
    {
        try
        {
            var draw = pluginInterface.GetIpcProvider<string,bool>("Sentinel.SentinelScheduler.DrawHub.v1");
            draw.RegisterFunc(section => Local() && window.DrawHub(section));
            drawHubPort = draw;
        }
        catch {signals.Emit(SignalKind.DependencyFailed);}
        try
        {
            planPort=pluginInterface.GetIpcProvider<string,bool>("Sentinel.SentinelScheduler.Plan.v1");
            planPort.RegisterFunc(json=>
            {
                if (!framework.IsInFrameworkUpdateThread || !Local() || window.Book is not {} book) return false;
                var count=book.Items.Count;
                if(!book.Import(json,DateTimeOffset.UtcNow))return false;
                if (SaveCalendar()) {window.CalendarChanged=true;return true;}
                book.Items.RemoveRange(count,book.Items.Count-count);
                return false;
            });
        }
        catch {signals.Emit(SignalKind.DependencyFailed);}
    }
    private bool Local()=>owner!=0 && owner==player.ContentId && calendarPath!=null;
    private bool SaveCalendar()
    {
        if(!Local() || window.Book==null)return false;
        try
        {
            File.WriteAllText(calendarPath+".tmp",JsonSerializer.Serialize(window.Book));
            File.Move(calendarPath+".tmp",calendarPath!,true);
            window.Book.Travel.Dirty=false;
            return true;
        }
        catch {window.CalendarError="Could not save this character’s calendar.";return false;}
    }

    private void CalendarTick(ulong character,DateTimeOffset now)
    {
        if(owner!=character)
        {
            owner=character;calendarPath=null;nextTravelSave=default;nextAllowanceCheck=default;capAnnounced=false;announced.Clear();window.SetCalendar(null);
            if(character==0)return;
            try
            {
                string path=Path.Combine(pluginInterface.ConfigDirectory.FullName,$"agenda-{owner:X16}.json");
                var data=File.Exists(path)?JsonSerializer.Deserialize<Agenda>(File.ReadAllText(path))??throw new InvalidDataException():new Agenda();
                data.Clean();calendarPath=path;window.SetCalendar(data);
            }
            catch {window.CalendarError="Could not open the calendar. The original file is preserved.";}
        }
        if (window.Book is not {} book || !Local())return;
        if(window.RequestDuo)
        {
            window.RequestDuo=false;
            window.CalendarError=AddDuo()?"Added a private Duo reminder.":"Check availability, mutual plan approval and duplicates.";
        }
        if (configuration.Coordination.Priorities.ContainsKey("SentinelLeves") || book.Items.Any(a=>a.Activity.Plugin=="SentinelLeves"))
            CheckAllowances(now,book);
        else window.AllowanceTip="";
        if (book.AdvanceQueues(now,window.Timer)) SaveCalendar();
        if (book.Travel.Dirty && now >= nextTravelSave && !window.CalendarBusy)
        {
            nextTravelSave=now.AddMinutes(2);
            SaveCalendar();
        }
        window.Recalculate(now);
        if (!book.Alerts || monitor.Mode!=MonitorMode.Monitoring) return;
        foreach(var row in window.Slots)
        {
            if (row.Preview) continue;
            int travel=monitor.TravelSeconds(book,row.Item.Activity.Plugin);
            var due=row.Requested.AddMinutes(-book.Lead).AddSeconds(-travel);
            if(now<due || now>row.Requested.AddMinutes(1) || !announced.Add((row.Item.Id,row.Requested.ToUnixTimeSeconds())))continue;
            announce($"Calendar · {row.Item.Activity.Plugin} at {row.Requested.ToLocalTime():HH:mm}"+(row.Moved?" · conflict, review the revised time":""));
            if(announced.Count>512)announced.RemoveWhere(x=>x.Item2<now.AddDays(-1).ToUnixTimeSeconds());
        }
    }
}
internal sealed partial class SchedulerWindow
{
    internal Agenda? Book;
    internal Func<bool>? SaveBook;
    internal bool RequestDuo;
    internal Action? Report;
    internal Slot[] Slots=[];
    internal bool CalendarChanged;
    internal string CalendarError="", AllowanceTip="";
    private Guid dragging, timing;
    internal Guid Timer => timing;
    internal bool CalendarBusy => timing!=Guid.Empty || dragging!=Guid.Empty;
    private bool inHub, priorities;
    internal unsafe bool DrawHub(string section)
    {
        if (inHub || Book == null || section is not ("" or "calendar" or "priorities")) return false;
        var context=ImGui.GetCurrentContext();
        if(context.Handle==null || context.CurrentWindowStack.Size<2) return false;
        using var hostTheme = EmbeddedTheme.Inherit();
        inHub=true;
        try
        {
            if(section.Length>0) priorities=section=="priorities";
            Value("Scheduler",monitor.Mode.ToString());
            MonitorControls(monitor.Mode,monitor.Mode==MonitorMode.Monitoring);
            if(ImGui.SmallButton(priorities?"Calendar":"Priorities")) priorities=!priorities;
            ImGui.Separator();
            if(priorities) DrawPriorities();
            else CalendarPage();
            return true;
        }
        finally {inHub=false;}
    }
    private DateTimeOffset beganAt;
    private int plugin,minute,hour=18,duration=30,repeat,priority=3,day;
    private bool week=true;
    internal void SetCalendar(Agenda? book)
    {
        RequestDuo=false;dragging=timing=default;CalendarError=AllowanceTip="";Slots=[];Book=book;CalendarChanged=true;
    }
    internal void Recalculate(DateTimeOffset now)
    {
        Slots=Book?.Project(now,monitor.Plan.Schedule,timing,beganAt,previewWeek:true)??[];
        CalendarChanged=false;
    }
    private void Edited()
    {
        CalendarChanged=true;
        if(SaveBook?.Invoke()==true)CalendarError="";
        else CalendarError="Calendar changed in memory. Could not save.";
    }
    private void CalendarPage()
    {
        if(CalendarError.Length>0) ImGui.TextWrapped(CalendarError);
        if(Book is not {} book){ImGui.TextWrapped("Log in to see your calendar.");return;}
        if(CalendarChanged)Recalculate(monitor.Now);
        if(AllowanceTip.Length>0) ImGui.TextWrapped(AllowanceTip);
        ImGui.TextWrapped("Local time · drag an activity to a day or another start time. Calendar entries default to reminders. Fishing buffers stay protected. Duties continue until you finish.");
        ImGui.TextWrapped("Future repeats are estimates until the previous reminder is completed. They reserve time in the preview and do not send alerts.");
        var options=config.Coordination;
        ImGui.TextWrapped(options.Enabled && options.CalendarOnly
            ? "Queue starts use the requested time and duration, even when the preview moves. A marked slot requests the current plugin queue once while monitoring. Expired windows are skipped. A decline consumes that slot."
            : "For timed starts, enable coordination, require calendar slots and select Leves or Workshop in Priorities. Mark individual calendar entries here.");
        ImGui.SetNextItemWidth(220*UiScale);
        ImGui.Combo("Activity",ref plugin,Agenda.Plugins,Agenda.Plugins.Length);
        string id=Agenda.Plugins[plugin];
        int avg=book.Estimate(id,0);
        if(avg>0 && ImGui.SmallButton($"Use average · {avg} min"))duration=avg;
        ImGui.SliderInt("Day from today",ref day,0,6);
        ImGui.SliderInt("Hour",ref hour,0,23);
        ImGui.SliderInt("Minute",ref minute,0,59);
        ImGui.InputInt("Minutes",ref duration);
        duration=Math.Clamp(duration,1,1440);
        ImGui.Combo("Repeat",ref repeat,new[]{"Once","Daily","Weekly"},3);
        ImGui.SliderInt("Priority · 1 first",ref priority,1,5);
        if (book.Items.Count<128 && ImGui.Button("Schedule activity"))
        {
            var due=DateTime.SpecifyKind(monitor.Now.LocalDateTime.Date.AddDays(day).AddHours(hour).AddMinutes(minute), DateTimeKind.Unspecified);
            if(TimeZoneInfo.Local.IsInvalidTime(due)) CalendarError="This time does not exist after the clock change.";
            else
            {
                book.Items.Add(new(Guid.NewGuid(),new(id,duration),new DateTimeOffset(due),repeat==2?7:repeat,priority));
                Edited();
            }
        }
        if(ImGui.SmallButton("Add ready Duo plan"))
            {RequestDuo=true;CalendarError="Checking current Duo approval…";}
        var alert=book.Alerts;var lead=book.Lead;
        if(ObsidianStyle.Checkbox("Local chat reminders while monitoring",ref alert)){book.Alerts=alert;Edited();}
        if(ImGui.SliderInt("Prepare minutes",ref lead,0,120)){book.Lead=lead;Edited();}
        ImGui.Separator();
        if(ImGui.SmallButton(week?"Show selected day":"Show seven days"))week=!week;
        var drop=ImGui.IsMouseReleased(ImGuiMouseButton.Left);
        var grabbed=book.Items.Find(i=>i.Id==dragging && i.Id!=timing);
        for(int d=0;d<7;d++)
        {
            if(!week && d!=day)continue;
            var date=monitor.Now.LocalDateTime.Date.AddDays(d);
            ImGui.Button($"{date:ddd MMM dd} · drop here##day{d}",new(-1,0));
            if(drop && grabbed!=null && ImGui.IsItemHovered())
            {
                book.Items[book.Items.IndexOf(grabbed)]=grabbed with {Launch=false,Due=Agenda.Shift(grabbed.Due,(date-grabbed.Due.LocalDateTime.Date).Days)};
                Edited();dragging=default;return;
            }
            foreach(var fish in monitor.Plan.Schedule.Where(x=>x.IsPending && x.PrepareAt.LocalDateTime.Date==date))
                ImGui.TextWrapped($"{fish.PrepareAt.ToLocalTime():HH:mm} – {fish.Window.Closes.ToLocalTime():HH:mm} · {fish.Window.Target} including preparation");
            foreach(var slot in Slots.Where(x=>(x.Requested.LocalDateTime.Date<monitor.Now.LocalDateTime.Date?monitor.Now.LocalDateTime.Date:x.Requested.LocalDateTime.Date)==date))
            {
                var a=slot.Item;
                bool active=a.Id==timing;
                ImGui.PushID(a.Id.ToString());
                try
                {
                    if(slot.Gap>0)ImGui.TextDisabled($"{slot.Gap} min free before this slot");
                    string title=$"{a.Due.ToLocalTime():HH:mm} · {a.Activity.Plugin}"+(a.Activity.RowId==0?"":$" #{a.Activity.RowId}");
                    if (slot.Preview)
                    {
                        ImGui.TextDisabled($"Repeat estimate · {title} · {a.Activity.Minutes} min");
                        ImGui.TextWrapped($"Projected {slot.Starts.ToLocalTime():ddd HH:mm} – {slot.Ends.ToLocalTime():ddd HH:mm}");
                        if (slot.CrossesDay) ImGui.TextWrapped("This repeat may not fit on its requested day.");
                        if (slot.Reserved || slot.Moved) ImGui.TextWrapped(slot.Reserved
                            ? "Projected conflict with a protected fishing window." : "Projected delay from another activity.");
                        continue;
                    }
                    ImGui.Button(title);
                    if(ImGui.IsItemActive() && ImGui.IsMouseDragging(ImGuiMouseButton.Left) && !active)dragging=a.Id;
                    if(drop && grabbed!=null && !active && grabbed.Id!=a.Id && ImGui.IsItemHovered())
                    {
                        book.Items[book.Items.IndexOf(grabbed)]=grabbed with {Launch=false,Due=a.Due};
                        book.Items[book.Items.IndexOf(a)]=a with {Launch=false,Due=grabbed.Due};
                        Edited();dragging=default;return;
                    }
                    ImGui.TextWrapped($"{a.Activity.Minutes} min · priority {a.Priority} · {(a.Interval==7?"weekly":a.Interval==1?"daily":"once")} · estimated end {slot.Ends.ToLocalTime():ddd HH:mm}");
                    if (Agenda.Eligible(a))
                    {
                        bool opted=options.Enabled && options.CalendarOnly && options.Priorities.ContainsKey(a.Activity.Plugin);
                        bool launch=a.Launch;
                        if ((opted || launch) && ObsidianStyle.Checkbox("Start configured queue for this slot and repeats",ref launch))
                        {
                            int index=book.Items.IndexOf(a);
                            if (index<0) return;
                            book.Items[index]=a with { Launch=launch };
                            if (SaveBook?.Invoke()!=true)
                            {
                                book.Items[index]=a;
                                CalendarError="Unable to save. Queue permission unchanged.";
                            }
                            else CalendarError="";
                            CalendarChanged=true;
                            return;
                        }
                        if (a.Launch) ImGui.TextWrapped(!opted ? "Timed starts are off in Priorities."
                            : a.Attempted>=a.Due.ToUnixTimeSeconds() ? "Request recorded for this slot. Check the provider for its result."
                            : monitor.Now>=a.Due.AddMinutes(a.Activity.Minutes) ? "Start window expired."
                            : "Waiting for the requested time, monitoring and a safe handoff.");
                    }
                    if (slot.CrossesDay) ImGui.TextWrapped("This activity no longer fits on its requested day.");
                    if(slot.Moved || slot.Reserved)
                        ImGui.TextWrapped($"Conflict · {(slot.Reserved?"fishing buffer":"delay or overlap")} · revised start {slot.Starts.ToLocalTime():ddd HH:mm}");
                    if(active)
                    {
                        var elapsed=(monitor.Now-beganAt).TotalMinutes;
                        ImGui.TextWrapped($"Timing · {elapsed:0} min");
                        if (elapsed>=a.Activity.Minutes) ImGui.TextWrapped("Over the time estimate. Later activities will keep moving until you finish.");
                    }
                    else if(timing==Guid.Empty && ImGui.SmallButton("Start timer")){timing=a.Id;beganAt=monitor.Now;CalendarChanged=true;}
                    if(ImGui.SmallButton("Complete"))
                    {
                        book.Finish(a,monitor.Now,active?beganAt:null);
                        if(active)timing=default;
                        Edited();return;
                    }
                    ImGui.SameLine();
                    if (ImGui.SmallButton(active?"Cancel timer":"Remove"))
                    {
                        if(active)timing=default;else book.Items.Remove(a);
                        Edited();return;
                    }
                }
                finally {ImGui.PopID();}
            }
        }
        if(drop)dragging=default;
        if(book.Completed.Count>0 && ImGui.CollapsingHeader("Measured durations"))
        {
            ImGui.TextWrapped("Last 20 timed completions. Estimated duration uses up to ten measurements for the matching plugin and row.");
            foreach(var sample in book.Completed.TakeLast(20).Reverse())
            {
                var row=sample.Row>0?$" #{sample.Row}":"";
                ImGui.TextWrapped($"{sample.Ended.ToLocalTime():g} · {sample.Plugin}{row} · {sample.Minutes} min · estimate {book.Estimate(sample.Plugin,sample.Row)} min");
            }
        }
    }
}
