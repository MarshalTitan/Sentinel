using Dalamud.Game.ClientState.Conditions;
using Dalamud.Plugin;
using Dalamud.Plugin.Ipc;
using Dalamud.Plugin.Services;
using Lumina.Excel.Sheets;
using SentinelScheduler.Core;

namespace SentinelScheduler;

internal readonly record struct ProviderStatus(
    string Name, bool Installed, bool Enabled, string? Version, bool? Compatible,
    bool Operational, ProviderActivity Activity, string Detail);

internal static class ProviderInventory
{
    // Development and installed copies can coexist. Use the loaded copy for
    // the version and IPC checks even when the disabled copy is listed first.
    internal static IExposedPlugin? Find(IDalamudPluginInterface pluginInterface, string internalName)
    {
        IExposedPlugin? first = null;
        foreach (var plugin in pluginInterface.InstalledPlugins)
        {
            if (plugin.InternalName != internalName) continue;
            if (plugin.IsLoaded) return plugin;
            first ??= plugin;
        }
        return first;
    }
}

internal interface IActivityStatusSource
{
    ProviderStatus Read(DateTimeOffset now);
}

internal sealed class WahToolsSource(IDalamudPluginInterface pluginInterface) : IActivityStatusSource
{
    private static readonly Version AuditedRelease = new(20, 0, 0, 92);
    private readonly ICallGateSubscriber<bool> busy = pluginInterface.GetIpcSubscriber<bool>("WahTools.IsBusy");
    private DateTimeOffset retryAt;

    public ProviderStatus Read(DateTimeOffset now)
    {
        var plugin = ProviderInventory.Find(pluginInterface, "WahTools");
        if (plugin is null || !plugin.IsLoaded)
        {
            retryAt = default;
            return new("WahTools", plugin is not null, false, plugin?.Version?.ToString(), null, false,
                ProviderActivity.Unknown, "Load WahTools to read its activity status.");
        }
        if (now < retryAt)
            return Unreachable(plugin.Version, "Busy status is unavailable. Waiting to retry.");
        try
        {
            var isBusy = busy.InvokeFunc();
            return new("WahTools", true, true, plugin.Version?.ToString(), true, true,
                isBusy ? ProviderActivity.Working : ProviderActivity.Idle,
                isBusy ? "A WahTools module is busy." : "WahTools reports idle.");
        }
        catch
        {
            retryAt = now.AddSeconds(15);
            return Unreachable(plugin.Version, "WahTools.IsBusy did not return a status.");
        }
    }

    private static ProviderStatus Unreachable(Version? version, string detail) =>
        new("WahTools", true, true, version?.ToString(), version == AuditedRelease ? true : null, false,
            ProviderActivity.Unknown, detail);
}

internal sealed class PvpSource(IDalamudPluginInterface pluginInterface) : IActivityStatusSource
{
    public ProviderStatus Read(DateTimeOffset now)
    {
        var plugin = ProviderInventory.Find(pluginInterface, "AutoPvpSeriesGrind");
        return new("Auto PvP Series Grind", plugin is not null, plugin?.IsLoaded == true, plugin?.Version?.ToString(),
            plugin?.Version?.ToString() == "2.18.1.0" ? true : null, false, ProviderActivity.Unknown,
            "Verify Auto PvP status yourself. It does not report idle or queue ownership to Scheduler.");
    }
}

internal sealed class ClientObserver(IClientState client, ICondition condition)
{
    public bool Ready(bool finishing) => client.IsLoggedIn && !condition[ConditionFlag.BetweenAreas] &&
        !condition[ConditionFlag.BetweenAreas51] && (finishing ||
        !(condition[ConditionFlag.Occupied] || condition[ConditionFlag.InCombat] || condition[ConditionFlag.Casting] ||
          condition[ConditionFlag.OccupiedInEvent] || condition[ConditionFlag.OccupiedInQuestEvent] ||
          condition[ConditionFlag.OccupiedInCutSceneEvent] || condition[ConditionFlag.OccupiedSummoningBell] ||
          condition[ConditionFlag.WatchingCutscene] || condition[ConditionFlag.Unconscious]));

    public ClientActivity Read()
    {
        if (!client.IsLoggedIn)
            return ClientActivity.Offline;
        if (client.TerritoryType is 900 or 1163)
            return ClientActivity.OceanFishing;
        if (client.IsPvPExcludingDen)
            return ClientActivity.Pvp;
        if (condition[ConditionFlag.BoundByDuty] || condition[ConditionFlag.BoundByDuty56] ||
            condition[ConditionFlag.BoundByDuty95])
            return ClientActivity.Duty;
        if (condition[ConditionFlag.InDutyQueue] || condition[ConditionFlag.WaitingForDuty] ||
            condition[ConditionFlag.WaitingForDutyFinder])
            return ClientActivity.Queued;
        return condition[ConditionFlag.Fishing] ? ClientActivity.Fishing : ClientActivity.Clear;
    }
}

internal static class GameOceanSource
{
    // Southern Strait of Merlthor, night. The game sheet encodes night as 1.
    public static readonly OceanTarget CoralManta = new("Coral Manta", 2, 1);

    public static OceanForecast Read(IDataManager data)
    {
        var table = data.GetExcelSheet<IKDRouteTable>().OrderBy(row => row.RowId).ToArray();
        if (table.Length != OceanForecast.CycleSlots ||
            table.Where((row, index) => row.RowId != (uint)index || row.Route.RowId is < 1 or > 12).Any())
            throw new InvalidDataException("The Indigo rotation table no longer matches the expected schema.");
        var routes = new Dictionary<uint, OceanRoute>();
        return new(table.Select(row =>
        {
            if (routes.TryGetValue(row.Route.RowId, out var known))
                return known;
            var route = row.Route.Value;
            var stops = Enumerable.Range(0, 3)
                .Select(i => new OceanStop(route.Spot[i].RowId, route.Time[i].Value.TimeOfDay))
                .ToArray();
            if (stops.Any(stop => stop.SpotId == 0 || stop.TimeOfDay is < 1 or > 3))
                throw new InvalidDataException("An Indigo stop or time code could not be read.");
            var resolved = new OceanRoute(route.Name.ToString(), stops);
            routes.Add(row.Route.RowId, resolved);
            return resolved;
        }));
    }
}
