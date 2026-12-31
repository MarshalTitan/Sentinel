namespace SentinelScheduler.Core;

public sealed class CoordinationSettings
{
    // An empty allowlist is the default for both upgrades and fresh installs.
    public bool Enabled { get; set; }
    public bool UseTravelEstimates { get; set; } = true;
    public bool CalendarOnly { get; set; }
    public bool AllowInterruptions { get; set; }
    public bool ResumeInterrupted { get; set; } = true;
    public bool ReserveForTrain { get; set; } = true;
    public int TrainLeadMinutes { get; set; } = 10;
    public int MinimumGapMinutes { get; set; } = 10;
    public Dictionary<string, int> Priorities { get; set; } = new();
    public static readonly (string Id, string Name)[] Supported =
    [
        ("SentinelLeves", "Levequests"),
        ("SentinelWorkshop", "Workshop"),
        ("SentinelAzure", "Blue Mage"),
        ("SRankSentinel", "S rank hunts"),
    ];
}

public sealed record ActivitySlot(string Id, string Name, int Priority, string Phase,
    bool CanStart, bool CanPause, bool CanResume, bool RepairHold = false, Appointment? Scheduled = null, string Dependency = "");
public sealed record Dispatch(string Status, string Id = "", string Action = "");

// Only a successful pause grants permission to resume. Nothing is persisted across
// monitor sessions or characters, and a new start needs an unused session or a fresh scheduled slot.
public sealed class Coordination
{
    private readonly HashSet<string> used = [];
    private readonly HashSet<string> interrupted = [];
    private string? following;

    public void Clear()
    {
        used.Clear();
        interrupted.Clear();
        following = null;
    }

    public void Record(Dispatch decision, bool accepted)
    {
        if (decision.Action == "Start") used.Add(decision.Id);
        if (decision.Action == "Resume") interrupted.Remove(decision.Id);
        if (!accepted) return;
        if (decision.Action == "Pause")
        {
            interrupted.Add(decision.Id);
            following = null;
        }
        if (decision.Action is "Start" or "Resume") following = decision.Id;
    }

    // Leves owns the batch receipt. Pausing Workshop directly would bypass
    // Leves' continuation and could leave its queue waiting on a suspended order.
    // This projection changes only the local decision. Never modify either lease.
    public static string LinkBatch(List<ActivitySlot> slots, string owner)
    {
        const string parent = "SentinelLeves", child = "SentinelWorkshop";
        var worker = slots.Find(s => s.Id == child && s.Dependency == parent);
        if (worker == null) return owner;
        slots.Remove(worker);
        int index = slots.FindIndex(s => s.Id == parent && s.Dependency == child);
        if (index < 0) return owner;
        var supervisor = slots[index];
        bool active = worker.Phase is "Running" or "Waiting";
        slots[index] = supervisor with {
            CanPause = supervisor.CanPause && active && worker.CanPause,
            CanResume = supervisor.CanResume && worker.Phase is "Paused" or "Idle",
            RepairHold = worker.RepairHold || worker.Phase == "Stopping",
            Phase = active && supervisor.Phase == "Waiting" ? "Running" : supervisor.Phase
        };
        return owner == child && active ? parent : owner;
    }

    public Dispatch Choose(CoordinationSettings options, IReadOnlyList<ActivitySlot> slots,
        bool ready, string owner, bool fishingReserved, double minutesUntilFishing,
        int trainSeconds, bool trainRunning, Func<string, int>? travelSeconds = null, bool playerMoving = false)
    {
        if (!options.Enabled) return new("Coordination off");
        interrupted.RemoveWhere(id => !slots.Any(s => s.Id == id && s.Phase is "Paused" or "Stopping"));
        foreach (var s in slots)
            if (s.Phase != "Idle") used.Add(s.Id);
        var work = slots.FirstOrDefault(s => s.Id == owner)
            ?? slots.FirstOrDefault(s => s.Phase == "Running")
            ?? slots.FirstOrDefault(s => s.Id == following && s.Phase == "Waiting" && s.Id != "SRankSentinel");
        if (slots.Any(s => s.RepairHold)) return new("Workshop is handling repairs");
        if (slots.Any(s => s.Phase == "Stopping")) return new("Waiting for cleanup");
        if (!ready) return new("Waiting for a safe handoff");
        if (owner != "" && owner != work?.Id)
            return new(owner == "SentinelTrain" ? "Hunt train active" : "Another activity has control");

        var lead = PlanningSettings.ClampMinutes(options.TrainLeadMinutes) * 60;
        bool train = options.ReserveForTrain && trainSeconds >= 0 && trainSeconds <= lead;
        var gap = PlanningSettings.ClampMinutes(options.MinimumGapMinutes);
        var next = slots.Where(s => (s.CanStart && s.Phase == "Idle" &&
                (options.CalendarOnly && Agenda.Queue(s.Id)
                    ? s.Scheduled is { Launch: true } a && Agenda.Eligible(a) && a.Activity.Plugin == s.Id
                    : !used.Contains(s.Id)))
                || (s.CanResume && s.Phase == "Paused" && options.ResumeInterrupted && interrupted.Contains(s.Id)))
            .OrderBy(s => s.Priority).ThenBy(s => interrupted.Contains(s.Id) ? 0 : 1).FirstOrDefault();
        var travel = next != null && options.UseTravelEstimates
            ? Math.Clamp(travelSeconds?.Invoke(next.Id) ?? 0, 0, 1800) : 0;
        bool shortGap = minutesUntilFishing * 60 < gap * 60 + travel ||
            (options.ReserveForTrain && trainSeconds >= 0 && trainSeconds < lead + gap * 60 + travel);
        if (playerMoving && !fishingReserved && !train) return new("Waiting for movement to finish");
        if (work != null)
        {
            // The native plugin alone knows the safe boundary between crafts, quests or targets.
            bool preempt = fishingReserved || train || (!shortGap && next != null && next.Priority < work.Priority);
            if (!preempt || !options.AllowInterruptions) return new($"{work.Name} active");
            if (!work.CanPause) return new($"Waiting for {work.Name} to pause safely");
            return new($"Pausing {work.Name}", work.Id, "Pause");
        }
        if (fishingReserved) return new("Fishing preparation");
        if (trainRunning || train) return new(trainRunning ? "Hunt train active" : "Preparing for the hunt train");
        if (shortGap) return new(travel > 0 ? $"Gap too short including {travel}s travel" : "Gap too short to start a queue");
        if (next == null) return new("Waiting for an eligible queue");
        return next.Phase == "Paused" ? new($"Resuming {next.Name}", next.Id, "Resume")
            : new($"Starting {next.Name}", next.Id, "Start");
    }
}
