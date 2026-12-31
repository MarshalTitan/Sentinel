using SentinelScheduler.Core;
using SentinelCore.Diagnostics;
using SentinelCore.UI;

namespace SentinelScheduler;

internal sealed partial class Monitor(
    Configuration configuration, ClientObserver client, IActivityStatusSource fishing, IActivityStatusSource pvp,
    Func<OceanForecast> loadOcean, Action save, Action<string> notify, Func<Proposal, bool> send, SentinelSignals signals)
{
    private readonly Supervision supervision = new();
    private volatile WindowStatus? observed;
    private bool? ready;
    private PlanState? lastState;

    public int ReadWindow() => observed?.Read(Environment.TickCount64) ?? WindowStatus.Unavailable;

    private void PublishObservation(bool providersReady)
    {
        var prior = observed;
        var sample = WindowStatus.Observe(Now, Environment.TickCount64, Plan, Client, Fishing.Activity, Pvp.Activity);
        observed = sample;
        if (providersReady != ready)
        {
            ready = providersReady;
            signals.Emit(providersReady ? SignalKind.DependencyReady : SignalKind.DependencyLost);
        }
        if (Plan.State != lastState)
        {
            lastState = Plan.State;
            signals.Emit(SignalKind.StateChanged, (int)Plan.State);
        }
        if (prior?.Busy != sample.Busy)
            signals.Emit(sample.Busy ? SignalKind.Busy : SignalKind.Idle);
        if (prior?.Minutes != sample.Minutes && sample.Minutes >= 0)
            signals.Emit(SignalKind.WindowMinutes, sample.Minutes);
    }
    private DateTimeOffset nextFishRead;
    private ActivityWindow[] forecasts = [];
    private bool fishComplete;
    private PlanState? lastAlert;
    public Proposal Offer { get; private set; } = Proposal.Hold("Start monitoring to see available actions.");
    public string Receipt { get; private set; } = "";

    public void Confirm(Proposal confirmed)
    {
        Tick(DateTimeOffset.UtcNow);
        if (confirmed.Step == Step.None || confirmed != Offer)
        {
            signals.Emit(SignalKind.Rejected);
            Receipt = "Conditions changed. No command sent.";
            return;
        }
        if (!providerLease.TryAcquire())
        {
            signals.Emit(SignalKind.Rejected);
            Receipt = "A Sentinel workflow is active. Wait for a safe pause before confirming.";
            return;
        }
        if (!movement.Acquire())
        {
            providerLease.Release();
            movement.Release();
            Receipt = $"Waiting for {SentinelCore.Navigation.MtrLease.Owner} to finish moving. No command sent.";
            signals.Emit(SignalKind.Rejected);
            return;
        }
        pendingUntil = Now.AddSeconds(30);
        // Consume even an ambiguous failure. Replaying /apsg finish would undo the toggle.
        supervision.Sent(confirmed, Now);
        try
        {
            var accepted = send(confirmed);
            if (!accepted)
            {
                pendingUntil = default;
                ReleaseProvider();
            }
            signals.Emit(accepted ? SignalKind.Validated : SignalKind.Rejected, (int)confirmed.Step);
            Receipt = accepted
                ? $"{confirmed.Step} sent at {Now.LocalDateTime:T}. Check the provider for progress."
                : "Request was not accepted. Check the provider directly.";
        }
        catch
        {
            signals.Emit(SignalKind.ControllerFailed);
            Receipt = "Could not verify the request. Inspect the provider before continuing.";
        }
        Tick(DateTimeOffset.UtcNow);
    }

    private readonly MissedWindowTracker missed = new();
    private OceanForecast? ocean;
    private IReadOnlyList<ActivityWindow> voyages = [];
    private DateTimeOffset nextOceanRead;
    private DateTimeOffset? lastObservedAt;
    private DateTimeOffset lastSavedAt;
    private ClientActivity lastClient;
    private string? lastReservation;
    private bool statsDirty;
    private bool seenVoyage;
    private bool holdingAfterVoyage;

    public MonitorMode Mode { get; private set; }
    public DateTimeOffset Now { get; private set; } = DateTimeOffset.UtcNow;
    public ClientActivity Client { get; private set; }
    public ProviderStatus Fishing { get; private set; }
    public ProviderStatus Pvp { get; private set; }
    public Plan Plan { get; private set; } = new(PlanState.Disabled, "Start monitoring to receive scheduling decisions.", null, null, null, []);
    public bool OceanForecastAvailable => ocean is not null;

    public void SetMode(MonitorMode mode)
    {
        if (Mode != mode) signals.Emit(mode switch
        {
            MonitorMode.Paused => SignalKind.Paused,
            MonitorMode.Disabled => SignalKind.Stopped,
            _ => Mode == MonitorMode.Paused ? SignalKind.Resumed : SignalKind.Started
        });
        if (mode == MonitorMode.Disabled || Mode == MonitorMode.Disabled)
            ResetCoordination();
        Mode = mode;
        if (mode != MonitorMode.Monitoring)
        {
            observation.Reset();
            quietUntil = default;
            lastObservedAt = null;
            lastReservation = null;
            seenVoyage = false;
            holdingAfterVoyage = false;
            Flush();
        }
        Tick(DateTimeOffset.UtcNow);
    }

    public void Refresh()
    {
        nextOceanRead = nextFishRead = default;
        Tick(DateTimeOffset.UtcNow);
    }

    public void Tick(DateTimeOffset now)
    {
        Now = now;
        Client = client.Read();
        Fishing = fishing.Read(now);
        Pvp = pvp.Read(now);
        ObserveProviderLease();
        UpdateVoyages(now);

        if (Mode == MonitorMode.Monitoring)
        {
            if (Client == ClientActivity.OceanFishing)
                seenVoyage = true;
            if (Client == ClientActivity.Clear && seenVoyage)
            {
                seenVoyage = false;
                holdingAfterVoyage = true;
            }
            if (Client == ClientActivity.Offline)
            {
                seenVoyage = false;
                holdingAfterVoyage = false;
            }
        }

        var settings = configuration.Planning;
        if (now >= nextFishRead || nextFishRead - now > TimeSpan.FromMinutes(1))
        {
            var targets = FishForecast.Targets.Where(f => !configuration.ExcludedFish.Contains(f.Id)).ToArray();
            forecasts = targets.SelectMany(f => FishForecast.Windows(f, now)).ToArray();
            fishComplete = targets.All(f => forecasts.Any(w => w.Target == f.Name && w.Opens > now));
            nextFishRead = now.AddMinutes(1);
        }
        var windows = forecasts.Concat(configuration.BigFishWindows).Concat(voyages.Where(window =>
            configuration.TrackCoralManta &&
            (!(settings.StopTrackingCaughtOceanFish && configuration.CoralMantaCaught) ||
                configuration.Outcomes.ContainsKey(window.Key))));
        bool complete = (!settings.BigFishEnabled || fishComplete) && (!settings.OceanEnabled ||
            !configuration.TrackCoralManta || settings.StopTrackingCaughtOceanFish && configuration.CoralMantaCaught || OceanForecastAvailable);
        bool pvpReady = Pvp.Enabled && Pvp.Compatible == true;
        bool wahReady = Fishing.Operational && Fishing.Version == "20.0.0.92";
        var observations = new Observations(Client, Fishing.Activity, Pvp.Activity, Pvp.Operational, false, complete, pvpReady && wahReady);
        var plan = Scheduler.Evaluate(now, Mode, settings, observations, windows, configuration.Outcomes);
        var lost = missed.Observe(now, Mode, Client, plan.Schedule);
        if (lost.Count > 0)
        {
            signals.Emit(SignalKind.TimedOut, lost.Count);
            foreach (var key in lost)
                configuration.Outcomes.TryAdd(key, new(WindowOutcome.Missed, now));
            save();
            plan = Scheduler.Evaluate(now, Mode, settings, observations, windows, configuration.Outcomes);
            if (configuration.Notifications)
                notify($"{lost.Count} fishing opportunity(s) closed while Duty Finder or a PvP match was active.");
        }
        if (!settings.ResumePvpAfterVoyage && holdingAfterVoyage && plan.State is
            PlanState.PvpDowntime or PlanState.ProviderUnavailable or PlanState.KeepingFishingReady or PlanState.AwaitingPvpConfirmation)
            plan = plan with { State = PlanState.Idle, Reason = "PvP downtime is paused after the voyage. Restart monitoring to clear the pause." };
        Plan = plan;
        Offer = supervision.Observe(now, Mode, settings, plan, Client, Fishing.Activity, pvpReady, wahReady,
            Client != ClientActivity.Offline && client.Ready(Client == ClientActivity.Pvp), complete);
        if (configuration.HandoffAlerts && Offer.Step is Step.RequestFish or Step.RequestBoat &&
            lastAlert != plan.State && lastReservation == plan.Selected?.Window.Key)
            notify($"Verify Auto PvP stopped before requesting {plan.Selected?.Window.Target} on the Dashboard.");
        if (configuration.HandoffAlerts && Offer.Step == Step.StartFrontline && lastAlert != PlanState.AwaitingPvpConfirmation)
            notify("WahTools is idle and no fishing reservation is active. Check Frontline on the Scheduler dashboard.");
        if (Offer.Step == Step.StartFrontline) lastAlert = PlanState.AwaitingPvpConfirmation;
        else if (plan.State != PlanState.AwaitingPvpConfirmation) lastAlert = Offer.Step is Step.RequestFish or Step.RequestBoat ? plan.State : null;
        PublishObservation(pvpReady && wahReady);
        RecordTime(now);
        if (Mode == MonitorMode.Monitoring && Client != ClientActivity.Offline && plan.Selected?.Window.Key != lastReservation)
        {
            lastReservation = plan.Selected?.Window.Key;
            if ((configuration.Notifications || configuration.HandoffAlerts) && plan.Selected is { } next)
            {
                var tip = Client == ClientActivity.Pvp ? " Disable requeue and finish this match normally."
                    : Client == ClientActivity.Queued ? " Check the pending queue." : " Keep PvP off until fishing is done.";
                notify($"Prepare for {next.Window.Target} at {next.Window.Opens.LocalDateTime:T}.{tip}");
            }
        }
        if (now - lastSavedAt >= TimeSpan.FromSeconds(30))
            Flush();
    }

    public void Mark(ScheduleRow row, WindowOutcome outcome)
    {
        configuration.Outcomes[row.Window.Key] = new(outcome, Now);
        save();
        Tick(DateTimeOffset.UtcNow);
    }

    public void ClearOutcome(ScheduleRow row)
    {
        configuration.Outcomes.Remove(row.Window.Key);
        save();
        Tick(DateTimeOffset.UtcNow);
    }

    public void Flush()
    {
        if (!statsDirty)
            return;
        save();
        statsDirty = false;
        lastSavedAt = Now;
    }

    private void UpdateVoyages(DateTimeOffset now)
    {
        if (!configuration.Planning.OceanEnabled)
        {
            voyages = [];
            nextOceanRead = default;
            return;
        }
        if (now < nextOceanRead && nextOceanRead - now <= TimeSpan.FromMinutes(5))
            return;
        try
        {
            ocean ??= loadOcean();
            voyages = ocean.GetWindows(now.AddHours(-24), 96, GameOceanSource.CoralManta);
        }
        catch
        {
            ocean = null;
            voyages = [];
        }
        nextOceanRead = now.AddMinutes(1);
    }

    private void RecordTime(DateTimeOffset now)
    {
        if (Mode != MonitorMode.Monitoring || Client == ClientActivity.Offline)
        {
            lastObservedAt = null;
            return;
        }
        var previous = lastObservedAt;
        var observed = lastClient;
        lastObservedAt = now;
        lastClient = Client;
        if (previous is not { } start || now <= start || now - start > TimeSpan.FromSeconds(5))
            return;
        var seconds = (now - start).TotalSeconds;
        configuration.Time.MonitoringSeconds += seconds;
        switch (observed)
        {
            case ClientActivity.Fishing: configuration.Time.FishingSeconds += seconds; break;
            case ClientActivity.OceanFishing: configuration.Time.OceanSeconds += seconds; break;
            case ClientActivity.Pvp: configuration.Time.PvpSeconds += seconds; break;
            case ClientActivity.Clear: configuration.Time.IdleSeconds += seconds; break;
        }
        statsDirty = true;
    }
}
