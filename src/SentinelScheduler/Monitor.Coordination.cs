using Agenda = SentinelScheduler.Core.Agenda;
using Dalamud.Plugin;
using SentinelCore;
using SentinelCore.Diagnostics;
using SentinelCore.Ipc;
using SentinelCore.UI;
using SentinelCore.Navigation;
using SentinelScheduler.Core;

namespace SentinelScheduler;

internal sealed partial class Monitor
{
    private readonly SentinelActivityLease providerLease = new("SentinelScheduler");
    private readonly Coordination coordinator = new();
    private readonly List<ActivitySlot> slots = new(4);
    private ulong session;
    private bool requireRestart;
    private bool providerObserved;
    private DateTimeOffset pendingUntil;
    private DateTimeOffset nextRequest;
    private DateTimeOffset began;
    private int trainSeconds = -1;
    public string CoordinationStatus { get; private set; } = "Monitoring stopped";
    // External providers have no caller-scoped cancellation. Keep their reservation
    // through acknowledgement, even if monitoring is paused. Never send a global stop.
    private readonly MtrLease movement = new("SentinelScheduler", 40);
    private void ReleaseProvider()
    {
        movement.Release();
        providerLease.Release();
    }
    public void Release()
    {
        providerLease.Dispose();
        movement.Dispose();
    }

    private void ResetCoordination()
    {
        ResetMovement();
        session = 0;
        requireRestart = false;
        coordinator.Clear();
        nextRequest = default;
        began = default;
        trainSeconds = -1;
        CoordinationStatus = "Monitoring stopped";
    }

    private void ObserveProviderLease()
    {
        if (!providerLease.IsHeld) return;
        bool active = Fishing.Activity == ProviderActivity.Working || Client is ClientActivity.Queued
            or ClientActivity.Pvp or ClientActivity.Fishing or ClientActivity.OceanFishing;
        if (active) providerObserved = true;
        if (Client == ClientActivity.Offline || !active && (providerObserved || Now >= pendingUntil))
        {
            providerObserved = false;
            pendingUntil = default;
            ReleaseProvider();
        }
    }

    // Called from the framework tick only, never from UI drawing or a reciprocal IPC callback.
    public void Coordinate(IDalamudPluginInterface pi, ulong character, Agenda? agenda, Func<bool> save)
    {
        if (session != 0 && (character != session || Client == ClientActivity.Offline))
        {
            ResetMovement();
            coordinator.Clear();
            requireRestart = true;
        }
        if (Mode != MonitorMode.Monitoring) return;
        if (began == default) began = Now;
        var options = configuration.Coordination;
        if (!options.Enabled)
        {
            trainSeconds = -1;
            if (MovementStatus != "No route observed") ResetMovement();
            CoordinationStatus = "Coordination off";
            return;
        }
        if (requireRestart || Client == ClientActivity.Offline || character == 0)
        {
            trainSeconds = -1;
            CoordinationStatus = requireRestart ? "Character changed. Stop and start Scheduler." : "Waiting for login";
            return;
        }
        session = character;
        ObserveMovement(pi, agenda);
        slots.Clear();
        foreach (var (id, name) in CoordinationSettings.Supported)
        {
            bool enabled = options.Priorities.TryGetValue(id, out var priority);
            // A selected Leves queue may be waiting for its own Workshop batch.
            // Read the child only to enforce its pause boundaries, never to start it.
            bool checkBatch = id == "SentinelWorkshop" && slots.Any(s => s.Id == "SentinelLeves" && s.Dependency == id);
            if (!enabled && !checkBatch) continue;
            if (WorkflowPort.Read(pi, id) is not { } state || (!enabled && state.Dependency != "SentinelLeves")) continue;
            var due = options.CalendarOnly && state.Phase == "Idle" ? agenda?.DueQueue(id, Now) : null;
            slots.Add(new(id, name, due?.Priority ?? Math.Clamp(priority, 1, 5), state.Phase, state.CanStart,
                state.CanPause, state.CanResume, id == "SentinelWorkshop" &&
                state.Step.StartsWith("Repair", StringComparison.OrdinalIgnoreCase), due, state.Dependency));
        }
        var train = options.ReserveForTrain ? WorkflowPort.Read(pi, "SentinelTrain") : null;
        trainSeconds = train?.Phase == "Waiting" ? train.RemainingSeconds : -1;
        var safe = Client == ClientActivity.Clear && client.Ready(false)
            && (!Fishing.Enabled || Fishing.Activity == ProviderActivity.Idle);
        if (Now < nextRequest) return;
        string controller = Coordination.LinkBatch(slots, SentinelActivityLease.CurrentOwner);
        var decision = coordinator.Choose(options, slots, safe, controller,
            Plan.Selected != null, (Plan.PvpCutoff - Now)?.TotalMinutes ?? double.MaxValue,
            trainSeconds, train?.Phase is "Running" or "Stopping", id => TravelSeconds(agenda, id), Now < quietUntil);
        CoordinationStatus = decision.Status;
        if (decision.Action == "") return;
        var owner = MtrLease.Owner;
        if (RouteObservation.Blocked(decision.Action, owner, Now < quietUntil))
        {
            CoordinationStatus = owner.Length > 0 ? $"Waiting for {owner} to release navigation." : MovementStatus;
            return;
        }
        if (decision.Action == "Start" && options.CalendarOnly && Agenda.Queue(decision.Id))
        {
            var appointment = slots.FirstOrDefault(s => s.Id == decision.Id)?.Scheduled;
            if (agenda == null || appointment == null || !agenda.Reserve(appointment, Now, save))
            {
                CoordinationStatus = "Calendar unavailable. No request sent.";
                nextRequest = Now.AddSeconds(15);
                return;
            }
        }
        var accepted = WorkflowPort.Request(pi, decision.Id, decision.Action);
        coordinator.Record(decision, accepted);
        nextRequest = Now.AddSeconds(accepted ? 2 : 15);
        if (!accepted)
            CoordinationStatus = "Request declined. Check the target plugin.";
        signals.Emit(!accepted ? SignalKind.Rejected :
            decision.Action == "Pause" ? SignalKind.Interrupted : SignalKind.Validated);
    }

    internal WorkflowState Describe()
    {
        var monitoring = Mode == MonitorMode.Monitoring;
        var held = providerLease.IsHeld;
        var phase = Mode == MonitorMode.Disabled ? "Idle" : Mode == MonitorMode.Paused ? "Paused"
            : held ? "Running" : "Waiting";
        var next = Plan.Selected ?? Plan.Next;
        string when = "No upcoming window";
        int remaining = -1;
        if (next != null)
        {
            var name = next.Window.Kind == ActivityKind.BigFish ? "Big Fish" : "Ocean Fishing";
            remaining = Math.Max(0, (int)Math.Min(int.MaxValue, (next.Window.Opens - Now).TotalSeconds));
            when = remaining > 0 ? $"{name} in {remaining / 60} min" : $"{name} window open";
        }
        if (trainSeconds >= 0 && (remaining < 0 || trainSeconds < remaining))
        {
            remaining = trainSeconds;
            when = $"Hunt train in {remaining / 60} min";
        }
        string current = !monitoring ? $"Scheduler · {phase}" : held ? "Supervised handoff"
            : configuration.Coordination.Enabled ? CoordinationStatus : Plan.State.ToString();
        return new(phase, current, when,
            ElapsedSeconds: began == default ? 0 : Math.Max(0, (int)(Now - began).TotalSeconds),
            RemainingSeconds: remaining, CanStart: phase == "Idle", CanPause: monitoring,
            CanResume: phase == "Paused", CanStop: Mode != MonitorMode.Disabled);
    }
}
