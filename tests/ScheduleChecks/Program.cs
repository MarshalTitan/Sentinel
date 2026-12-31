using System.Text.Json;
using SentinelScheduler.Core;

var now = new DateTimeOffset(2026, 12, 12, 7, 0, 0, TimeSpan.Zero);
var settings = new PlanningSettings();
var idle = new Observations(ClientActivity.Clear, ProviderActivity.Idle, ProviderActivity.Idle, true, false, true);
var fish = new ActivityWindow(ActivityKind.BigFish, "First fish", now.AddHours(1), now.AddMinutes(75));
var ocean = new ActivityWindow(ActivityKind.OceanFishing, "Coral Manta", now.AddMinutes(65), now.AddMinutes(80));
var outcomes = new Dictionary<string, OutcomeEntry>();
var checks = 0;

Plan PlanAt(DateTimeOffset time, Observations observation, params ActivityWindow[] windows) =>
    Scheduler.Evaluate(time, MonitorMode.Monitoring, settings, observation, windows, outcomes);

void Check(string name, bool pass)
{
    if (!pass)
        throw new InvalidOperationException($"FAIL {name}");
    Console.WriteLine($"PASS {name}");
    checks++;
}

var providers = new PlanningSettings();
ProviderRequirements Need(MonitorMode mode = MonitorMode.Monitoring, bool finishing = false) =>
    ProviderRequirements.For(mode, providers, true, true, finishing);
Check("forecast-only startup leaves both integrations optional", Need(MonitorMode.Disabled) == default);
Check("pause releases both requirements", Need(MonitorMode.Paused) == default);
Check("supervised Frontline uses both providers", Need() == new ProviderRequirements(true, true));
providers.PvpEnabled = false;
Check("fishing alone only needs WahTools", Need() == new ProviderRequirements(true, false));
Check("no targets or PvP leaves neither required",
    ProviderRequirements.For(MonitorMode.Monitoring, providers, false, false, false) == default);
providers.PvpEnabled = true;
providers.BigFishEnabled = providers.OceanEnabled = false;
Check("Frontline alone still checks WahTools idle status", Need() == new ProviderRequirements(true, true));
providers.PvpPriority = 5;
Check("idle priority skips Frontline launches", Need() == default);
Check("finishing a supervised match only uses Auto PvP", Need(finishing: true) == new ProviderRequirements(false, true));
providers.PvpPriority = 4;
providers.PvpMode = PvpMode.RivalWings;
Check("time estimates do not require Auto PvP", Need() == default);

var preview = WindowStatus.Observe(now, 100, PlanAt(now, idle, fish),
    ClientActivity.Clear, ProviderActivity.Idle, ProviderActivity.Idle);
Check("read-only Big Fish projection expires", preview.Read(100) == 60 && preview.Read(3100) == 60 &&
    preview.Read(3101) == -1 && preview.Read(99) == -1);
int Peek(int minute, ClientActivity client = ClientActivity.Clear, ProviderActivity activity = ProviderActivity.Idle) =>
    WindowStatus.Observe(now.AddMinutes(minute), 0, PlanAt(now.AddMinutes(minute), idle, fish),
        client, activity, ProviderActivity.Idle).Read(0);
Check("busy during preparation and duty", Peek(15) == -2 && Peek(0, ClientActivity.Duty) == -2);
Check("active, elapsed and offline windows", Peek(60) == 0 && Peek(75) == -1 && Peek(0, ClientActivity.Offline) == -1);
Check("busy when provider working", Peek(0, activity: ProviderActivity.Working) == -2);
Check("ocean reservation suppresses fish suggestions", WindowStatus.Observe(now.AddMinutes(20), 0,
    PlanAt(now.AddMinutes(20), idle, ocean), ClientActivity.Clear, ProviderActivity.Idle, ProviderActivity.Idle).Read(0) == -2);
Check("no fish with complete coverage and confirmed providers", PlanAt(now, idle).State == PlanState.PvpDowntime);
Check("no fish with missing forecast stays uncertain", PlanAt(now, idle with { ForecastComplete = false }).State == PlanState.ProviderUnavailable);
Check("single window computes 45-minute preparation", PlanAt(now, idle, fish).PvpCutoff == now.AddMinutes(15));
Check("approaching window blocks a short PvP gap", PlanAt(now, idle, fish).State == PlanState.KeepingFishingReady);
Check("cutoff equality reserves fishing", PlanAt(now.AddMinutes(15), idle, fish).State == PlanState.PreparingForFishing);
Check("multiple overlapping windows follow priority", PlanAt(now.AddMinutes(25), idle, fish, ocean).Selected?.Window == ocean);
Check("overlapping rows are highlighted", PlanAt(now.AddMinutes(25), idle, fish, ocean).Schedule.All(row => row.Overlaps));
settings.OceanPriority = 5;
Check("override resolves competing reservations", PlanAt(now.AddMinutes(25), idle, fish, ocean).Selected?.Window == fish);
settings.OceanPriority = 1;
Check("identical window deduplicated", PlanAt(now, idle, fish, fish).Schedule.Count == 1);
var following = fish with { Target = "Following fish", Opens = now.AddHours(2), Closes = now.AddHours(3) };
Check("short gap between windows keeps fishing ready", PlanAt(now.AddMinutes(76), idle, fish, following).State == PlanState.PreparingForFishing);
Check("active PvP extends past cutoff", PlanAt(now.AddMinutes(62), idle with { Client = ClientActivity.Pvp }, fish).State == PlanState.WaitingForDuty);
Check("queued client at cutoff is observed", PlanAt(now.AddMinutes(15), idle with { Client = ClientActivity.Queued }, fish).State == PlanState.WaitingForQueue);
Check("provider queued before client state changes", PlanAt(now.AddMinutes(15), idle with { Pvp = ProviderActivity.Queued }, fish).State == PlanState.WaitingForQueue);
Check("duty exit still waits for provider to finish", PlanAt(now.AddMinutes(60), idle with { Pvp = ProviderActivity.Finishing }, fish).State == PlanState.WaitingForProvider);
Check("duty and provider clear allows fishing recommendation", PlanAt(now.AddMinutes(60), idle, fish).State == PlanState.FishingWindowOpen);
Check("busy fishing provider with another reservation", PlanAt(now.AddMinutes(66), idle with { Fishing = ProviderActivity.Working }, fish, ocean).State == PlanState.WaitingForProvider);
outcomes[fish.Key] = new(WindowOutcome.Completed, now.AddMinutes(65));
Check("early completion releases the reservation", PlanAt(now.AddMinutes(66), idle, fish).Next is null);
Check("completed opportunity is retained in schedule", PlanAt(now.AddMinutes(66), idle, fish).Schedule.Single().State == WindowState.Completed);
outcomes.Clear();
Check("expiry without observed outcome is elapsed", PlanAt(fish.Closes, idle, fish).Schedule.Single().State == WindowState.Elapsed);
outcomes[ocean.Key] = new(WindowOutcome.Skipped, now);
Check("manual voyage skip clears reservation", PlanAt(now, idle, ocean).Next is null);
outcomes.Clear();
Check("completed PvP Series stays idle", PlanAt(now, idle with { PvpGoalComplete = true }).State == PlanState.Idle);
Check("missing or disabled PvP provider remains unavailable", PlanAt(now, idle with { PvpStatusAvailable = false, Pvp = ProviderActivity.Unknown }).State == PlanState.ProviderUnavailable);
Check("fishing provider error is not a free handoff", PlanAt(now, idle with { Fishing = ProviderActivity.Unknown }).State == PlanState.ProviderUnavailable);
Check("logout blocks planning", PlanAt(now, idle with { Client = ClientActivity.Offline }, fish).State == PlanState.Offline);
Check("startup after restart in disabled state", Scheduler.Evaluate(now, default, settings, idle, [fish], outcomes).State == PlanState.Disabled);
Check("pause keeps rows and stops decisions", Scheduler.Evaluate(now, MonitorMode.Paused, settings, idle, [fish], outcomes) is { State: PlanState.Paused, Schedule.Count: 1 });
Check("resuming recalculates using the new time", PlanAt(now.AddMinutes(60), idle, fish).State == PlanState.FishingWindowOpen);
settings.PvpMode = PvpMode.RivalWings;
settings.MinimumDowntimeMinutes = 34;
Check("budget includes specific mode queue and match estimate", settings.PvpTimeBudget == TimeSpan.FromMinutes(40));
settings.PvpPriority = 5;
Check("idle wins tied PvP priority", PlanAt(now, idle).State == PlanState.Idle);
settings.PvpPriority = 4;
var copy = JsonSerializer.Deserialize<PlanningSettings>(JsonSerializer.Serialize(settings))!;
Check("settings persistence round trip", copy.PvpMode == PvpMode.RivalWings && copy.MinimumDowntimeMinutes == 34);
Check("manual timestamp normalizes explicit timezone", ActivityWindow.TryParseBigFish("Fish",
    "2026-12-12 02:00 -05:00", "2026-12-12T07:45Z", out var parsed) && parsed!.Opens == now);
Check("manual timestamps require a timezone", !ActivityWindow.TryParseBigFish("Fish",
    "2026-12-12 02:00", "2026-12-12T07:45Z", out _));

var tracker = new MissedWindowTracker();
IReadOnlyList<string> Missed(DateTimeOffset time, ClientActivity client, MonitorMode mode = MonitorMode.Monitoring) =>
    tracker.Observe(time, mode, client, PlanAt(time, idle with { Client = client }, fish).Schedule);
Check("no miss before a blocking duty crosses closing time", Missed(fish.Closes.AddSeconds(-1), ClientActivity.Pvp).Count == 0);
Check("overrun records a missed window", Missed(fish.Closes, ClientActivity.Pvp).Single() == fish.Key);
Check("miss is recorded once", Missed(fish.Closes.AddSeconds(1), ClientActivity.Pvp).Count == 0);
Missed(fish.Closes.AddSeconds(-8), ClientActivity.Queued);
Check("stale samples do not imply a miss", Missed(fish.Closes, ClientActivity.Queued).Count == 0);
Missed(fish.Closes.AddSeconds(-1), ClientActivity.Queued);
Check("pause does not record a missed queue window", Missed(fish.Closes, ClientActivity.Queued, MonitorMode.Paused).Count == 0);

var regular = new OceanRoute("Other", [new(1, 2), new(2, 2), new(3, 2)]);
var rotation = Enumerable.Repeat(regular, OceanForecast.CycleSlots).ToArray();
rotation[80] = new("Northern Strait of Merlthor", [new(2, 1), new(1, 2), new(3, 3)]);
rotation[88] = new("Rhotano Sea", [new(1, 3), new(2, 1), new(4, 2)]);
var coral = new OceanTarget("Coral Manta", 2, 1);
var registrations = new OceanForecast(rotation).GetWindows(now, 24, coral);
Check("Coral Manta filters to both eligible Southern Strait night stops", registrations.Count == 2);
Check("verified forecast fixture includes both eligible registrations",
    registrations[0].Opens == now.AddHours(1) && registrations[1].Opens == now.AddHours(17));
Check("registration closes at fifteen minutes", registrations[0].Closes == registrations[0].Opens.AddMinutes(15));
Check("voyage preparation anchors to registration opening",
    PlanAt(now, idle, registrations[0]).PvpCutoff == registrations[0].Opens.AddMinutes(-45));
Check("voyage remains protected while inside the duty after registration",
    PlanAt(registrations[0].Closes.AddMinutes(5), idle with { Client = ClientActivity.OceanFishing }, registrations[0]).State == PlanState.WaitingForDuty);


var snapshot = DateTimeOffset.Parse("2026-12-12T23:20:00Z");
string[] openings = ["2026-12-13T01:30:00Z","2026-12-13T13:47:55Z","2026-12-13T19:40:50Z",
    "2027-01-09T08:00:00Z","2026-12-28T23:46:40Z","2026-12-17T23:20:00Z",
    "2026-12-19T22:46:40Z","2026-12-20T07:43:20Z"];
foreach (var (target, index) in FishForecast.Targets.Select((v,i) => (v,i)))
{
    var forecast = FishForecast.Windows(target, snapshot).First();
    Check(target.Name + " matches tracker", forecast.Opens == DateTimeOffset.Parse(openings[index]));
    Check(target.Name + " retained during open window", FishForecast.Windows(target, forecast.Closes.AddSeconds(-1)).First().Key == forecast.Key);
    Check(target.Name + " precise close", forecast.Closes - forecast.Opens == TimeSpan.FromSeconds(175 * (target.End - target.Start)));
}

settings = new PlanningSettings();
var unverified = idle with { Pvp = ProviderActivity.Unknown, PvpStatusAvailable = false, SupportsSupervision = true };
var supervised = new Supervision();
Proposal OfferAt(int sec, ClientActivity client, ProviderActivity wah = ProviderActivity.Idle, bool safe = true,
    bool complete = true, MonitorMode mode = MonitorMode.Monitoring)
{
    var t = now.AddSeconds(sec);
    var p = PlanAt(t, unverified with { Client = client, Fishing = wah, ForecastComplete = complete }, fish with { Target = "Lancetfish" });
    return supervised.Observe(t, mode, settings, p, client, wah, true, true, safe, complete);
}
Check("fresh idle needs stable observation", OfferAt(0, ClientActivity.Clear).Step == Step.None);
OfferAt(2, ClientActivity.Clear);
Check("Frontline available before cutoff", OfferAt(5, ClientActivity.Clear).Step == Step.StartFrontline);
Check("no finish before cutoff", OfferAt(899, ClientActivity.Pvp).Step == Step.None);
var finish = OfferAt(900, ClientActivity.Pvp);
Check("finish offered at 45 minutes", finish.Step == Step.FinishMatch);
supervised.Sent(finish, now.AddSeconds(900));
Check("no double toggle", OfferAt(920, ClientActivity.Pvp).Step == Step.None);
Check("hold through queue", OfferAt(921, ClientActivity.Queued).Step == Step.None);
Check("hold through zoning", OfferAt(922, ClientActivity.Clear, safe:false).Step == Step.None);
Check("hold while busy", OfferAt(923, ClientActivity.Clear, ProviderActivity.Working).Step == Step.None);
Check("unknown busy is not idle", OfferAt(924, ClientActivity.Clear, ProviderActivity.Unknown).Step == Step.None);
OfferAt(925, ClientActivity.Clear);
OfferAt(927, ClientActivity.Clear);
var request = OfferAt(930, ClientActivity.Clear);
Check("supervised fish request uses exact item ID", request.Step == Step.RequestFish && request.Item == 33244);
supervised.Sent(request, now.AddSeconds(930));
Check("no repeat request", OfferAt(940, ClientActivity.Clear).Step == Step.None);
Check("pause stops controls", OfferAt(941, ClientActivity.Pvp, mode:MonitorMode.Paused).Step == Step.None);
Check("incomplete forecast blocks restart", OfferAt(4600, ClientActivity.Clear, complete:false).Step == Step.None);
OfferAt(4602, ClientActivity.Clear);
Check("resume after expiry and stable idle", OfferAt(4605, ClientActivity.Clear).Step == Step.StartFrontline);

var boatControl = new Supervision();
Proposal Boat(int delta, ClientActivity activity = ClientActivity.Clear, bool ready = true)
{
    var t = ocean.Opens.AddSeconds(delta);
    var p = PlanAt(t, unverified with { Client = activity }, ocean);
    return boatControl.Observe(t, MonitorMode.Monitoring, settings, p, activity, ProviderActivity.Idle, true, ready, true, true);
}
Boat(-6);
Boat(-3);
Check("do not send a boat request during preparation", Boat(-1).Step == Step.None);
Check("boat request unlocked on registration", Boat(0).Step == Step.RequestBoat);
Check("unknown WahTools version blocks boat requests", Boat(1, ready:false).Step == Step.None);
Check("duty blocks another boat", Boat(2, ClientActivity.OceanFishing).Step == Step.None);
Check("duty protects voyage past close", Boat(910, ClientActivity.OceanFishing).Step == Step.None);
Check("no immediate requeue on exit", Boat(911).Step == Step.None);
Boat(913);
Check("return after boat and sustained idle", Boat(916).Step == Step.StartFrontline);
var all = FishForecast.Targets.SelectMany(f => FishForecast.Windows(f, snapshot)).ToArray();
Check("all eight next windows in order", all.GroupBy(w => w.Target).Select(g => g.First()).OrderBy(w => w.Opens)
    .Select(w => w.Target).SequenceEqual(new[] {"Lancetfish","Iron Oxydoras","Gharlichthys","Sidereal Whale","Skyfrond","Triple Threat","Purse of Riches","Cinder Surprise"}));
var coordination = new Coordination();
var choices = new CoordinationSettings();
var craft = new ActivitySlot("SentinelWorkshop", "Workshop", 3, "Idle", true, false, false);
var leves = new ActivitySlot("SentinelLeves", "Levequests", 2, "Idle", true, false, false);
var running = craft with { Phase = "Running", CanStart = false, CanPause = true };
var paused = craft with { Phase = "Paused", CanStart = false, CanResume = true };
Dispatch Decide(ActivitySlot slot, int train = -1, bool reserved = false, bool safe = true, string owner = "", double gap = 120)
    => coordination.Choose(choices, [slot], safe, owner, reserved, gap, train, false);
Check("opt in required", Decide(craft).Action == "");
choices.Enabled = true;
Check("lease holder blocks dispatch", Decide(craft, owner: "SentinelAzure").Action == "");
Check("queued or busy client blocks dispatch", Decide(craft, safe: false).Action == "");
Check("short gap", Decide(craft, gap: 3).Action == "");
Check("fishing reservation", Decide(craft, reserved: true).Action == "");
Check("train prep and minimum time", Decide(craft, train: 900).Action == "");
Check("priority winner", coordination.Choose(choices, [craft, leves], true, "", false, 75, -1, false).Id == leves.Id);
var first = Decide(craft);
Check("dispatch while waiting", first.Action == "Start");
coordination.Record(first, true);
Check("manual stop and completion are sticky", Decide(craft).Action == "");
Check("manual pause is not permission", Decide(paused).Action == "");
Check("interruptions require opt in", Decide(running, train: 300).Action == "");
choices.AllowInterruptions = true;
Check("mid-craft pause forbidden", Decide(running with { CanPause = false }, reserved: true).Action == "");
Check("repair hold belongs to Workshop", Decide(running with { RepairHold = true }, reserved: true).Action == "");
var interrupt = Decide(running, train: 60, owner: craft.Id);
Check("train can request a pause", interrupt.Action == "Pause");
coordination.Record(interrupt, true);
Check("keep paused for train", Decide(paused, owner: "SentinelTrain").Action == "");
Check("resume interrupted queue", Decide(paused).Action == "Resume");
coordination.Clear();
Check("character boundary clears permission", Decide(paused).Action == "");
Check("fishing interrupts at safe boundary", Decide(running, reserved: true).Action == "Pause");
{
    var travelBook = new Agenda();
    var routeHistory = travelBook.Travel;
    var observation = new RouteObservation();
    Check("only launches wait for a navigation lease", RouteObservation.Blocked("Start", craft.Id, false)
        && RouteObservation.Blocked("Resume", leves.Id, false) && !RouteObservation.Blocked("Pause", craft.Id, true));
    Check("player motion guards unleased starts", RouteObservation.Blocked("Start", "", true)
        && !RouteObservation.Blocked("Start", "", false));
    Check("active route does not count as an arrival", observation.Observe(craft.Id, 1, true, null, now) == 0);
    Check("measure fresh matching arrival", observation.Observe(craft.Id, 1, false, now.AddSeconds(1.5), now.AddSeconds(2)) == 2);
    Check("one arrival counts once", observation.Observe(craft.Id, 1, false, now.AddSeconds(1.5), now.AddSeconds(3)) == 0);
    observation.Observe(craft.Id, 2, true, now, now);
    Check("cancel without fresh arrival", observation.Observe(craft.Id, 2, false, now, now.AddSeconds(2)) == 0);
    observation.Observe(craft.Id, 3, true, null, now);
    Check("replacement route not merged", observation.Observe(craft.Id, 4, false, now.AddSeconds(2), now.AddSeconds(2)) == 0);
    observation.Observe(craft.Id, 4, true, null, now);
    Check("observation gap invalidates arrival", observation.Observe(craft.Id, 4, false, now.AddSeconds(5), now.AddSeconds(5)) == 0);
    observation.Observe(craft.Id, 5, true, null, now);
    Check("owner changes invalidate arrival", observation.Observe(leves.Id, 5, false, now.AddSeconds(2), now.AddSeconds(2)) == 0);
    observation.Observe(craft.Id, 6, true, null, now);
    observation.Reset();
    Check("no arrival after pause", observation.Observe(craft.Id, 6, false, now.AddSeconds(2), now.AddSeconds(2)) == 0);
    foreach (var duration in new[]{-1, 1801, 50, 60, 999}) routeHistory.Record(craft.Id,duration);
    routeHistory.Record("Unknown", 60);
    Check("bounded route median excludes invalid samples", routeHistory.Seconds(craft.Id)==60 && routeHistory.Seconds("Unknown")==0);
    for(int n=1;n<=12;n++)routeHistory.Record(leves.Id,n);
    Check("keep latest eleven durations", routeHistory.Samples[leves.Id].Count==11 && routeHistory.Seconds(leves.Id)==7);
    var loadedBook=JsonSerializer.Deserialize<Agenda>(JsonSerializer.Serialize(travelBook))!;
    loadedBook.Clean();
    Check("history persists without dirty flags", loadedBook.Travel.Seconds(craft.Id)==60 && !loadedBook.Travel.Dirty);
    Check("old calendar keeps empty history", JsonSerializer.Deserialize<Agenda>("{}")!.Travel.Seconds(craft.Id)==0);
    var travelOptions = new CoordinationSettings { Enabled=true, AllowInterruptions=true };
    var travelCoordinator = new Coordination();
    Dispatch TravelChoice(int trainIn, double fishIn, bool moving = false) =>
        travelCoordinator.Choose(travelOptions, [craft], true, "", false, fishIn, trainIn, false, routeHistory.Seconds, moving);
    Check("train preparation includes observed travel", TravelChoice(1259, 60).Action=="");
    Check("fishing preparation includes observed travel", TravelChoice(-1, 10.5).Action=="");
    Check("travel fits exactly", TravelChoice(1260, 11).Action=="Start");
    Check("manual movement holds a handoff", TravelChoice(-1, 60, true).Action=="");
    Check("reservation still pauses only at a safe boundary", travelCoordinator.Choose(travelOptions,
        [running], true, craft.Id, true, 0, -1, false, routeHistory.Seconds, true).Action=="Pause");
    travelOptions.UseTravelEstimates=false;
    Check("travel opt out preserves original gap", new Coordination().Choose(travelOptions, [craft],
        true, "", false, 10.5, 1205, false, routeHistory.Seconds).Action=="Start");
}
var coop = new Agenda();
Check("Duo requires accepted and ready",!coop.ImportDuo("""{"Minutes":25,"Ready":true}""",now) &&
    !coop.ImportDuo("""{"Minutes":25,"Accepted":true,"Ready":false}""",now));
Check("Duo rejects invalid and excessive durations",!coop.ImportDuo("invalid",now) &&
    !coop.ImportDuo("""{"Minutes":2000,"Accepted":true,"Ready":true}""",now));
var approvedDuo="""{"Minutes":25,"Accepted":true,"Ready":true,"Activity":"Private text"}""";
Check("Store a generic Duo appointment only",coop.ImportDuo(approvedDuo,now) &&
    coop.Items.Single().Activity==new Approved("SentinelDuo",25) && !JsonSerializer.Serialize(coop).Contains("Private text"));
Check("Duplicate Duo reminder rejected",!coop.ImportDuo(approvedDuo,now));
var agenda = new Agenda();
var incoming = JsonSerializer.Serialize(new[]{new Approved("SentinelWorkshop",20,9),new Approved("SentinelGoals",10,21)});
Check("reject wrong provider",!agenda.Import("[{\"Plugin\":\"Command\",\"Minutes\":2}]",now));
Check("reject extra data",!agenda.Import("[{\"Plugin\":\"SentinelGoals\",\"Minutes\":2,\"Name\":\"redact\"}]",now));
Check("invalid plan",!agenda.Import("[",now) && !agenda.Import("[]",now) && !agenda.Import("[null]",now));
Check("accept plan",agenda.Import(incoming,now) && agenda.Items.Count==2);
Check("reject duplicate",!agenda.Import(incoming,now) && agenda.Items.Count==2);
var projected=agenda.Project(now,PlanAt(now,idle,fish).Schedule,Guid.Empty,default);
Check("preserve full fishing preparation",projected[0].Reserved && projected[0].Starts==fish.Closes && projected[0].Gap==15);
Check("reflow consecutive slots",projected[1].Moved && projected[1].Starts==projected[0].Ends);
Check("ongoing activity not moved",agenda.Project(now,PlanAt(now,idle,fish).Schedule,agenda.Items[0].Id,now)[0].Starts==now);
agenda.Finish(agenda.Items[0],now.AddMinutes(19),now);
Check("time samples",agenda.Estimate("SentinelWorkshop",9)==19 && agenda.Estimate("SentinelWorkshop",0)==0);
agenda.Items[0]=agenda.Items[0] with {Interval=7};
agenda.Finish(agenda.Items[0],now.AddDays(15),null);
Check("advance recurring template",agenda.Items.Count==1 && agenda.Items[0].Due>now.AddDays(15));
var reloaded=JsonSerializer.Deserialize<Agenda>(JsonSerializer.Serialize(agenda))!;
reloaded.Clean();
Check("calendar save",reloaded.Items.SequenceEqual(agenda.Items) && reloaded.Completed.SequenceEqual(agenda.Completed));
var morning = new DateTimeOffset(DateTime.SpecifyKind(now.LocalDateTime.Date.AddHours(10),DateTimeKind.Unspecified));
var daily = new Appointment(Guid.NewGuid(),new("SentinelGoals",30),morning,1);
var weekly = new Appointment(Guid.NewGuid(),new("SentinelAtlas",15),Agenda.Shift(morning,-6),7);
var calendar = new Agenda { Items=[daily,weekly] };
var savedCalendar=JsonSerializer.Serialize(calendar);
var weekPreview=calendar.Project(morning,[],Guid.Empty,default,true);
Check("7 day preview contains daily slots and a weekly repeat",weekPreview.Count(s=>s.Preview && s.Item.Id==daily.Id)==6 &&
    weekPreview.Count(s=>s.Preview && s.Item.Id==weekly.Id)==1);
Check("forecast is read only",JsonSerializer.Serialize(calendar)==savedCalendar &&
    calendar.Project(morning,[],Guid.Empty,default).Length==2);
var runningWeek=calendar.Project(morning,[],daily.Id,morning.AddMinutes(-10),true);
Check("future repeat does not inherit running timer",runningWeek[0].Starts==morning.AddMinutes(-10) &&
    runningWeek.Where(s=>s.Preview).All(s=>s.Starts>=s.Requested));
var late = daily with {Due=morning.AddHours(13).AddMinutes(45)};
calendar.Items=[late];
Check("next day overflow is visible",calendar.Project(morning,[],Guid.Empty,default,true)[0].CrossesDay);
calendar.Items=[daily];
var tomorrow=Agenda.Shift(morning,1);
var protectedFish=new ScheduleRow(new(ActivityKind.BigFish,"Test",tomorrow.AddMinutes(20),tomorrow.AddMinutes(30)),
    tomorrow,1,WindowState.Upcoming,false);
var conflicts=calendar.Project(morning,[protectedFish],Guid.Empty,default,true);
Check("repeat respects fishing prep",conflicts[1].Preview && conflicts[1].Reserved && conflicts[1].Starts==tomorrow.AddMinutes(30));
var delayed=calendar.Project(tomorrow,[protectedFish],daily.Id,morning,true);
Check("overrun conflicts with fishing without interrupting timer",delayed[0].Reserved && delayed[0].Starts==morning &&
    delayed[0].Ends>tomorrow);
calendar.Finish(daily,tomorrow.AddMinutes(1),null);
Check("skip elapsed templates after delay",calendar.Items.Single().Due==Agenda.Shift(morning,2));
var approvedQueue = new Appointment(Guid.NewGuid(),new(leves.Id,15),morning,1);
var recurring = new Agenda {Items=[approvedQueue]};
Check("reminders never launch by default", recurring.DueQueue(leves.Id,morning)==null);
Check("imported plans cannot grant launch permissions",!recurring.Import("""[{"Plugin":"SentinelLeves","Minutes":5,"Launch":true}]""",morning));
Check("only existing queues can be armed",!Agenda.Eligible(approvedQueue with {Activity=new(leves.Id,10,7)}) &&
    !Agenda.Eligible(daily) && Agenda.Eligible(approvedQueue with {Activity=new(craft.Id,10)}));
var armed = approvedQueue with { Launch=true };
recurring.Items=[armed];
Check("only current windows can start",recurring.DueQueue(leves.Id,morning.AddSeconds(-1))==null &&
    recurring.DueQueue(leves.Id,morning)==armed && recurring.DueQueue(leves.Id,morning.AddMinutes(15))==null &&
    recurring.DueQueue(craft.Id,morning)==null);
choices.CalendarOnly=true;
coordination.Clear();
Check("calendar mode requires an armed slot",Decide(leves).Action=="" && Decide(craft).Action=="" &&
    Decide(craft with {Scheduled=armed}).Action=="" && Decide(leves with {Scheduled=approvedQueue}).Action=="");
var currentLaunch=leves with {Scheduled=armed};
Check("scheduled starts honor fishing, navigation, unsafe client and train gaps",
    Decide(currentLaunch,reserved:true).Action=="" && Decide(currentLaunch,owner:"SentinelAzure").Action=="" &&
    Decide(currentLaunch,safe:false).Action=="" && Decide(currentLaunch,train:60).Action=="" &&
    Decide(currentLaunch with {CanStart=false}).Action=="");
Check("scheduled Leves can pause Workshop at a safe boundary",coordination.Choose(choices,[running,currentLaunch],true,craft.Id,false,90,-1,false).Action=="Pause");
var fired=Decide(currentLaunch);
Check("scheduled Leves starts when idle",fired.Action=="Start");
Check("failed reservation prevents launch",!recurring.Reserve(armed,morning,()=>false) &&
    !recurring.Reserve(armed,morning,()=>throw new IOException()) && recurring.DueQueue(leves.Id,morning)==armed);
string serialized="";
Check("persist attempt before dispatch",recurring.Reserve(armed,morning,()=>{serialized=JsonSerializer.Serialize(recurring);return true;}));
coordination.Record(fired,false);
recurring=JsonSerializer.Deserialize<Agenda>(serialized)!;
Check("declined queue is not replayed after reload",recurring.DueQueue(leves.Id,morning)==null &&
    !recurring.Reserve(armed,morning,()=>true) && Decide(leves).Action=="");
Check("no synthetic completion while advancing",!recurring.AdvanceQueues(tomorrow,armed.Id) &&
    recurring.AdvanceQueues(tomorrow,Guid.Empty) && recurring.Completed.Count==0);
Check("fresh repeat can legitimately start",recurring.DueQueue(leves.Id,tomorrow) is {} tomorrowSlot &&
    Decide(leves with {Scheduled=tomorrowSlot}).Action=="Start");
var skipped=Agenda.Shift(morning,70);
recurring.Items=[armed with {Interval=7},weekly];
Check("long overdue armed repeats skip expired slots without advancing reminders",recurring.AdvanceQueues(skipped.AddMinutes(10),Guid.Empty) &&
    recurring.DueQueue(leves.Id,skipped.AddMinutes(10))?.Due==skipped && recurring.Items.Contains(weekly));
Check("the next weekly occurrence keeps local wall time",recurring.AdvanceQueues(skipped.AddMinutes(15),Guid.Empty) &&
    recurring.Items[0].Due==Agenda.Shift(skipped,7));
coordination.Clear();
var productionPause=Decide(running,reserved:true);
coordination.Record(productionPause,true);
Check("only interrupted workflows may resume after the scheduled start window",productionPause.Action=="Pause" &&
    Decide(paused,reserved:true).Action=="" && Decide(paused).Action=="Resume");
coordination.Clear();
Check("a monitoring reset cannot resume a manually paused queue",Decide(paused).Action=="");
var supervisor=leves with {Phase="Waiting",CanStart=false,CanPause=true,Dependency=craft.Id};
var worker=running with {Dependency=leves.Id};
List<ActivitySlot> pair=[supervisor,worker with {CanPause=false}];
var linkedOwner=Coordination.LinkBatch(pair,craft.Id);
Check("linked production respects Workshop synthesis boundary",linkedOwner==leves.Id && pair.Count==1 &&
    Decide(pair.Single(),reserved:true,owner:linkedOwner).Action=="");
pair=[supervisor,worker];
linkedOwner=Coordination.LinkBatch(pair,craft.Id);
var suspendLinked=Decide(pair.Single(),reserved:true,owner:linkedOwner);
Check("pause only the linked Leves supervisor",suspendLinked.Action=="Pause" && suspendLinked.Id==leves.Id);
coordination.Record(suspendLinked,true);
pair=[supervisor with {Phase="Paused",CanResume=true,CanPause=false},worker with {Phase="Paused",CanPause=false}];
linkedOwner=Coordination.LinkBatch(pair,"");
Check("linked resume returns through the Leves receipt",Decide(pair.Single(),owner:linkedOwner) is {Id:"SentinelLeves",Action:"Resume"});
pair=[worker];
Check("unselected Leves order cannot be interrupted through Workshop",Coordination.LinkBatch(pair,craft.Id)==craft.Id && pair.Count==0);
pair=[supervisor,running];
Check("independent Workshop orders retain ownership",Coordination.LinkBatch(pair,craft.Id)==craft.Id && pair.Count==2);
var grant=now.AddMinutes(17);
Check("cap forecast handles partial and complete grants",Agenda.AllowanceCap(97,grant.ToUnixTimeSeconds(),now)==grant &&
    Agenda.AllowanceCap(96,grant.ToUnixTimeSeconds(),now)==grant.AddHours(12) &&
    Agenda.AllowanceCap(100,0,now)==now);
Check("no forecast from unknown or stale allowances",Agenda.AllowanceCap(-1,grant.ToUnixTimeSeconds(),now)==null &&
    Agenda.AllowanceCap(50,0,now)==null && Agenda.AllowanceCap(80,long.MaxValue,now)==null);
Console.WriteLine($"Passed {checks} deterministic scheduling checks. No live duties were started.");
