using System.Globalization;

namespace SentinelScheduler.Core;

public enum ActivityKind { BigFish, OceanFishing }
public enum PvpMode { Frontline, CrystallineConflict, RivalWings }
public enum MonitorMode { Disabled, Monitoring, Paused }
public enum ProviderActivity { Unknown, Idle, Working, Queued, Finishing }
public enum ClientActivity { Offline, Clear, Queued, Duty, Pvp, Fishing, OceanFishing }
public enum WindowState { Upcoming, Reserved, Open, Completed, Missed, Skipped, Elapsed }
public enum PlanState
{
    Disabled, Paused, Offline, Idle, PreparingForFishing, FishingWindowOpen,
    PreparingForOceanFishing, OceanRegistrationOpen, WaitingForDuty, WaitingForQueue,
    WaitingForProvider, ProviderUnavailable, PvpDowntime, KeepingFishingReady, AwaitingPvpConfirmation
}

// Estimate-only modes and forecasts work without either plugin. A supervised
// Frontline start also uses WahTools' idle signal to avoid overlapping tasks.
public readonly record struct ProviderRequirements(bool WahTools, bool AutoPvp)
{
    public static ProviderRequirements For(MonitorMode mode, PlanningSettings settings,
        bool fishTracked, bool voyageTracked, bool finishingMatch)
    {
        if (mode != MonitorMode.Monitoring) return default;
        bool frontline = settings.PvpEnabled && settings.PvpMode == PvpMode.Frontline;
        bool start = frontline && settings.PvpPriority < 5;
        bool fishing = (settings.BigFishEnabled && fishTracked) || (settings.OceanEnabled && voyageTracked);
        return new(fishing || start, start || (frontline && finishingMatch));
    }
}

public sealed class PlanningSettings
{
    public bool BigFishEnabled { get; set; } = true;
    public bool OceanEnabled { get; set; } = true;
    public bool PvpEnabled { get; set; } = true;
    public bool ResumePvpAfterVoyage { get; set; } = true;
    public bool StopTrackingCaughtOceanFish { get; set; } = true;
    public int BigFishBufferMinutes { get; set; } = 45;
    public int OceanBufferMinutes { get; set; } = 45;
    public int MinimumDowntimeMinutes { get; set; } = 30;
    public int OceanPriority { get; set; } = 1;
    public int OpenFishPriority { get; set; } = 2;
    public int FishPreparationPriority { get; set; } = 3;
    public int PvpPriority { get; set; } = 4;
    public PvpMode PvpMode { get; set; }
    public int FrontlineQueueAndMatchMinutes { get; set; } = 30;
    public int ConflictQueueAndMatchMinutes { get; set; } = 15;
    public int RivalWingsQueueAndMatchMinutes { get; set; } = 40;

    public TimeSpan Buffer(ActivityKind activity) => TimeSpan.FromMinutes(ClampMinutes(
        activity == ActivityKind.OceanFishing ? OceanBufferMinutes : BigFishBufferMinutes));

    public TimeSpan PvpTimeBudget => TimeSpan.FromMinutes(Math.Max(ClampMinutes(MinimumDowntimeMinutes),
        ClampMinutes(PvpMode switch
        {
            PvpMode.CrystallineConflict => ConflictQueueAndMatchMinutes,
            PvpMode.RivalWings => RivalWingsQueueAndMatchMinutes,
            _ => FrontlineQueueAndMatchMinutes
        })));

    public int Priority(ActivityKind kind, bool open) => Math.Clamp(kind switch
    {
        ActivityKind.OceanFishing => OceanPriority,
        _ when open => OpenFishPriority,
        _ => FishPreparationPriority
    }, 1, 5);

    public static int ClampMinutes(int minutes) => Math.Clamp(minutes, 1, 720);
}

public sealed record ActivityWindow(ActivityKind Kind, string Target, DateTimeOffset Opens, DateTimeOffset Closes, string Detail = "")
{
    public string Key => FormattableString.Invariant($"{Kind}:{Opens.ToUnixTimeSeconds()}:{Target.Trim().ToUpperInvariant()}");

    public bool IsValid => Enum.IsDefined(Kind) && !string.IsNullOrWhiteSpace(Target) &&
        Opens > DateTimeOffset.UnixEpoch.AddDays(30) && Closes > Opens;

    public static bool TryParseBigFish(string name, string opening, string closing, out ActivityWindow? window)
    {
        window = null;
        if (string.IsNullOrWhiteSpace(name) || name.Length > 80 ||
            !TryReadTimestamp(opening, out var opens) || !TryReadTimestamp(closing, out var closes) || closes <= opens)
            return false;
        window = new(ActivityKind.BigFish, name.Trim(), opens.ToUniversalTime(), closes.ToUniversalTime(), "Entered manually");
        return window.IsValid;
    }

    private static bool TryReadTimestamp(string input, out DateTimeOffset value)
    {
        var normalized = input.Trim();
        if (normalized.EndsWith('Z'))
            normalized = normalized[..^1] + "+00:00";
        return DateTimeOffset.TryParseExact(normalized, ["yyyy-MM-dd HH:mm zzz", "yyyy-MM-dd'T'HH:mmzzz"],
            CultureInfo.InvariantCulture, DateTimeStyles.None, out value);
    }
}

public enum WindowOutcome { Completed, Missed, Skipped }
public sealed record OutcomeEntry(WindowOutcome Outcome, DateTimeOffset RecordedAt);
public sealed record ScheduleRow(ActivityWindow Window, DateTimeOffset PrepareAt, int Priority, WindowState State, bool Overlaps)
{
    public bool IsPending => State is WindowState.Upcoming or WindowState.Reserved or WindowState.Open;
}

public readonly record struct Observations(
    ClientActivity Client, ProviderActivity Fishing, ProviderActivity Pvp,
    bool PvpStatusAvailable, bool PvpGoalComplete, bool ForecastComplete, bool SupportsSupervision = false);

public sealed record Plan(
    PlanState State, string Reason, ScheduleRow? Selected, ScheduleRow? Next, DateTimeOffset? PvpCutoff,
    IReadOnlyList<ScheduleRow> Schedule);

public static class Scheduler
{
    public static Plan Evaluate(DateTimeOffset now, MonitorMode mode, PlanningSettings settings,
        Observations observations, IEnumerable<ActivityWindow> windows, IReadOnlyDictionary<string, OutcomeEntry> outcomes)
    {
        var rows = windows.Where(window => window.IsValid)
            .Where(window => Enabled(settings, window.Kind))
            .DistinctBy(window => window.Key)
            .OrderBy(window => window.Opens)
            .ThenBy(window => window.Closes)
            .ThenBy(window => window.Key, StringComparer.Ordinal)
            .Select(window => MakeRow(window, now, settings, outcomes))
            .ToArray();
        var pending = rows.Where(row => row.IsPending).ToArray();
        for (var i = 0; i < rows.Length; i++)
        {
            var row = rows[i];
            if (row.IsPending && pending.Any(other => other != row &&
                other.PrepareAt < row.Window.Closes && row.PrepareAt < other.Window.Closes))
                rows[i] = row with { Overlaps = true };
        }
        pending = rows.Where(row => row.IsPending).ToArray();
        var next = pending.FirstOrDefault();
        var cutoff = pending.MinBy(row => row.PrepareAt)?.PrepareAt;
        var selected = pending.Where(row => row.PrepareAt <= now)
            .OrderBy(row => row.Priority)
            .ThenBy(row => row.Window.Closes)
            .ThenBy(row => row.Window.Opens)
            .FirstOrDefault();

        Plan Result(PlanState state, string reason) => new(state, reason, selected, next, cutoff, rows);
        if (mode == MonitorMode.Disabled)
            return Result(PlanState.Disabled, "Start monitoring to receive scheduling decisions.");
        if (mode == MonitorMode.Paused)
            return Result(PlanState.Paused, "Schedule monitoring is paused.");
        if (observations.Client == ClientActivity.Offline)
            return Result(PlanState.Offline, "Waiting for a character to log in.");
        if (observations.Client is ClientActivity.Pvp or ClientActivity.Duty or ClientActivity.OceanFishing)
            return Result(PlanState.WaitingForDuty, selected is null
                ? "Wait for the current duty to finish."
                : "The fishing reservation is open. Wait for the current duty to finish and exit normally.");
        if (observations.Client == ClientActivity.Queued || observations.Pvp == ProviderActivity.Queued)
            return Result(PlanState.WaitingForQueue, selected is null
                ? "Duty Finder is queued."
                : "The fishing reservation is open. Resolve the existing queue in game before switching activities.");
        if (observations.Pvp is ProviderActivity.Working or ProviderActivity.Finishing)
            return Result(PlanState.WaitingForProvider, "Wait for the PvP provider to confirm it is idle.");
        if (observations.Client == ClientActivity.Fishing || observations.Fishing == ProviderActivity.Working)
            return Result(PlanState.WaitingForProvider, "Fishing or another WahTools task is still active.");
        if (selected is not null)
        {
            return (selected.Window.Kind, selected.State) switch
            {
                (ActivityKind.OceanFishing, WindowState.Open) =>
                    Result(PlanState.OceanRegistrationOpen, "The eligible voyage is accepting registrations."),
                (ActivityKind.OceanFishing, _) =>
                    Result(PlanState.PreparingForOceanFishing, "Reserve this time for Ocean Fishing preparation."),
                (_, WindowState.Open) =>
                    Result(PlanState.FishingWindowOpen, "The Big Fish window is open."),
                _ =>
                    Result(PlanState.PreparingForFishing, "Reserve this time for Big Fish preparation.")
            };
        }
        if (!settings.PvpEnabled || observations.PvpGoalComplete)
            return Result(PlanState.Idle, observations.PvpGoalComplete ? "The PvP Series goal is complete." : "PvP downtime planning is disabled.");
        if (settings.PvpPriority >= 5)
            return Result(PlanState.Idle, "Idle wins a tied PvP priority.");
        // A supervised run may finish its last match inside the preparation buffer.
        var budgetEnd = observations.SupportsSupervision ? next?.Window.Opens : cutoff;
        if (budgetEnd is { } deadline && deadline - now < settings.PvpTimeBudget)
            return Result(PlanState.KeepingFishingReady, "There is too little time for the configured PvP budget.");
        if (!observations.ForecastComplete)
            return Result(PlanState.ProviderUnavailable, "Part of the fishing forecast is unavailable. Check for additional windows before queuing PvP.");
        if (observations.SupportsSupervision && !observations.PvpStatusAvailable &&
            observations.Pvp == ProviderActivity.Unknown && observations.Fishing == ProviderActivity.Idle &&
            settings.PvpMode == PvpMode.Frontline)
            return Result(PlanState.AwaitingPvpConfirmation, "No fishing reservation is active. Verify Auto PvP before starting Frontline.");
        if (!observations.PvpStatusAvailable || observations.Pvp != ProviderActivity.Idle ||
            (settings.BigFishEnabled || settings.OceanEnabled) && observations.Fishing != ProviderActivity.Idle)
            return Result(PlanState.ProviderUnavailable, "A provider has yet to confirm it is idle.");
        return Result(PlanState.PvpDowntime, "The configured PvP budget fits before the next fishing reservation.");
    }

    public static bool Enabled(PlanningSettings settings, ActivityKind kind) =>
        kind == ActivityKind.OceanFishing ? settings.OceanEnabled : settings.BigFishEnabled;

    private static ScheduleRow MakeRow(ActivityWindow window, DateTimeOffset now, PlanningSettings settings,
        IReadOnlyDictionary<string, OutcomeEntry> outcomes)
    {
        var prepare = window.Opens - settings.Buffer(window.Kind);
        var state = now >= window.Closes ? WindowState.Elapsed
            : now >= window.Opens ? WindowState.Open
            : now >= prepare ? WindowState.Reserved : WindowState.Upcoming;
        if (outcomes.TryGetValue(window.Key, out var result))
            state = result.Outcome switch
            {
                WindowOutcome.Completed => WindowState.Completed,
                WindowOutcome.Missed => WindowState.Missed,
                _ => WindowState.Skipped
            };
        return new(window, prepare, settings.Priority(window.Kind, now >= window.Opens), state, false);
    }
}

public sealed class MissedWindowTracker
{
    private readonly Dictionary<string, DateTimeOffset> watched = new(StringComparer.Ordinal);

    public IReadOnlyList<string> Observe(DateTimeOffset now, MonitorMode mode, ClientActivity client,
        IEnumerable<ScheduleRow> schedule)
    {
        // Observe the same blocking duty/queue through the close, with a recent sample on each side.
        if (mode != MonitorMode.Monitoring || client is not (ClientActivity.Pvp or ClientActivity.Queued))
        {
            watched.Clear();
            return [];
        }
        var previous = new Dictionary<string, DateTimeOffset>(watched, StringComparer.Ordinal);
        watched.Clear();
        var missed = new List<string>();
        foreach (var row in schedule)
        {
            if (row.State is WindowState.Reserved or WindowState.Open)
                watched[row.Window.Key] = now;
            if (row.State == WindowState.Elapsed &&
                previous.TryGetValue(row.Window.Key, out var last) &&
                last >= now.AddSeconds(-5) && last < row.Window.Closes)
                missed.Add(row.Window.Key);
        }
        return missed;
    }
}
