using Dalamud.Configuration;
using SentinelCore.UI;
using SentinelScheduler.Core;

namespace SentinelScheduler;

public sealed class Configuration : IPluginConfiguration
{
    public int Version { get; set; } = 1;
    public CoordinationSettings Coordination { get; set; } = new();
    public PlanningSettings Planning { get; set; } = new();
    public List<ActivityWindow> BigFishWindows { get; set; } = [];
    public Dictionary<string, OutcomeEntry> Outcomes { get; set; } = new(StringComparer.Ordinal);
    public ObservedTime Time { get; set; } = new();
    public bool TrackCoralManta { get; set; } = true;
    public bool CoralMantaCaught { get; set; }
    public HashSet<uint> ExcludedFish { get; set; } = [];
    public bool HandoffAlerts { get; set; } = true;
    public bool Notifications { get; set; }
    public bool ReducedMotion { get; set; }
    public bool TimesInUtc { get; set; }
    public int Theme { get; set; } = Obsidian.Theme;
    public ObsidianOptions Design { get; set; } = new();
    public float WindowOpacity { get; set; } = 1;
    public string Page { get; set; } = "Dashboard";

    public void Normalize()
    {
        Design ??= new();
        Planning ??= new();
        Coordination ??= new();
        Coordination.Priorities ??= new();
        Coordination.TrainLeadMinutes = PlanningSettings.ClampMinutes(Coordination.TrainLeadMinutes);
        Coordination.MinimumGapMinutes = PlanningSettings.ClampMinutes(Coordination.MinimumGapMinutes);
        Outcomes ??= new(StringComparer.Ordinal);
        BigFishWindows ??= [];
        BigFishWindows.RemoveAll(window => window is null || !window.IsValid || window.Kind != ActivityKind.BigFish);
        ExcludedFish ??= [];
        Time ??= new();
    }
}

public sealed class ObservedTime
{
    public double MonitoringSeconds { get; set; }
    public double FishingSeconds { get; set; }
    public double OceanSeconds { get; set; }
    public double PvpSeconds { get; set; }
    public double IdleSeconds { get; set; }
}
