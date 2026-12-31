using System.Text.Json;
using Dalamud.Plugin;
using SentinelCore.Navigation;
using SentinelScheduler.Core;

namespace SentinelScheduler;

internal sealed partial class Monitor
{
    private sealed record MovementReading(int Schema, bool Moving, bool Automated);
    private readonly RouteObservation observation = new();
    private DateTimeOffset quietUntil;
    private MtrPreferences navigation = new();
    private string settingsJson = "";
    public string MovementStatus { get; private set; } = "No route observed";

    private void ResetMovement()
    {
        observation.Reset();
        quietUntil = default;
        settingsJson = "";
        navigation = new();
        MovementStatus = "No route observed";
    }

    private static string ReadMovement(IDalamudPluginInterface pi, string key, int limit)
    {
        var subscriber = pi.GetIpcSubscriber<string>(key);
        return subscriber.HasFunction && subscriber.InvokeFunc() is { Length: > 1 } json && json.Length <= limit ? json : "";
    }

    internal int TravelSeconds(Agenda? agenda, string id) =>
        configuration.Coordination is { Enabled: true, UseTravelEstimates: true } &&
        configuration.Coordination.Priorities.ContainsKey(id) &&
        navigation.Effective(id) is { Enabled: true, Prediction: true, RecordStatistics: true }
            ? agenda?.Travel.Seconds(id) ?? 0 : 0;

    // One sample per scheduler tick, limited to the current owner or its final
    // release snapshot. Never subscribe to arbitrary IDs from the movement lease.
    private void ObserveMovement(IDalamudPluginInterface pi, Agenda? agenda)
    {
        var owner = MtrLease.Owner;
        MovementStatus = owner == "" ? "Navigation free" : $"Navigation held by {owner}";
        var options = configuration.Coordination;
        if (options.Priorities.Count == 0) { observation.Reset(); return; }
        try
        {
            string live = ReadMovement(pi, "SentinelHub.Movement.Live.v1", 2048);
            if (live != "" && JsonSerializer.Deserialize<MovementReading>(live) is { Schema: 1, Moving: true, Automated: false })
                quietUntil = Now.AddSeconds(2);
            if (Now < quietUntil)
            {
                observation.Reset();
                MovementStatus = "Waiting for player movement to settle";
                return;
            }
            if (agenda == null || !options.UseTravelEstimates) { observation.Reset(); return; }
            string prefs = ReadMovement(pi, "SentinelHub.Navigation.Preferences.v1", 65536);
            if (prefs != settingsJson)
            {
                navigation = prefs == "" ? new() : JsonSerializer.Deserialize<MtrPreferences>(prefs) ?? new();
                settingsJson = prefs;
            }
            string id = owner != "" ? owner : observation.Tracked;
            if (id.Length == 0 || !options.Priorities.ContainsKey(id) ||
                !CoordinationSettings.Supported.Any(row => row.Id == id) ||
                navigation.Effective(id) is not { Enabled: true, Prediction: true, RecordStatistics: true })
            {
                observation.Reset();
                return;
            }
            string json = ReadMovement(pi, $"Sentinel.{id}.Navigation.State.v1", 8192);
            var state = json == "" ? null : JsonSerializer.Deserialize<MtrStatus>(json);
            if (state == null || state.Plugin != id || state.Sequence <= 0 || state.Paused || state.Error != "" ||
                state.Navigating && (!state.Owns || owner != id))
            {
                observation.Reset();
                return;
            }
            int elapsed = observation.Observe(id, state.Sequence, state.Navigating, state.LastSuccess, Now);
            if (elapsed > 0) agenda.Travel.Record(id, elapsed);
            if (state.Navigating && state.EtaSeconds is >= 0 and <= 86400)
                MovementStatus += $" · ETA {state.EtaSeconds:0}s";
        }
        catch
        {
            // Optional IPC may vanish during reload. The lease guard remains independent.
            observation.Reset();
        }
    }
}
