namespace SentinelScheduler.Core;

public enum Step { None, StartFrontline, FinishMatch, RequestFish, RequestBoat }

public readonly record struct Proposal(Step Step, string? Key, uint Item, string Detail)
{
    public static Proposal Hold(string reason) => new(Step.None, null, 0, reason);
}

// A proposal is only an invitation for a single user action. A command returning true
// confirms dispatch, never ownership or the end of a match.
public sealed class Supervision
{
    private DateTimeOffset? clearSince;
    private DateTimeOffset last;
    private bool finishSent;
    private bool startSent;
    private string? requested;
    private DateTimeOffset cooldown;

    public void Sent(Proposal proposal, DateTimeOffset now)
    {
        if (proposal.Step == Step.FinishMatch) finishSent = true;
        else if (proposal.Step == Step.StartFrontline) startSent = true;
        else requested = proposal.Key;
        clearSince = null;
        cooldown = now.AddSeconds(8);
    }

    public Proposal Observe(DateTimeOffset now, MonitorMode mode, PlanningSettings settings, Plan plan,
        ClientActivity client, ProviderActivity wah, bool pvpReady, bool wahReady, bool safe, bool complete)
    {
        bool clear = client == ClientActivity.Clear && safe && wah == ProviderActivity.Idle;
        if (!clear || now < last || now - last > TimeSpan.FromSeconds(3) || mode != MonitorMode.Monitoring)
            clearSince = null;
        last = now;
        if (clear) clearSince ??= now;
        if (client == ClientActivity.Offline)
        {
            finishSent = startSent = false;
            requested = null;
        }
        if (client is ClientActivity.Pvp or ClientActivity.Queued) startSent = false;
        if (clearSince is { } since && now - since >= TimeSpan.FromSeconds(5)) finishSent = false;
        if (mode != MonitorMode.Monitoring || client == ClientActivity.Offline)
            return Proposal.Hold("Supervised controls are inactive.");
        if (client == ClientActivity.Pvp && plan.Selected is not null && settings.PvpEnabled)
        {
            if (finishSent) return Proposal.Hold("Finish requested once. Verify that requeue is off and let the match end.");
            if (pvpReady && safe && settings.PvpMode == PvpMode.Frontline)
                return new(Step.FinishMatch, plan.Selected.Window.Key, 0,
                    "Only if Auto PvP is running Frontline and finish is OFF. This toggles finish after the match.");
            return Proposal.Hold("Turn off requeue in Auto PvP and finish this match normally.");
        }
        if (client == ClientActivity.Queued) return Proposal.Hold("Resolve the pending queue in game. No queue will be cancelled.");
        if (client != ClientActivity.Clear || !safe) return Proposal.Hold("Waiting for duty exit, fishing or other activity to clear.");
        if (!wahReady) return Proposal.Hold("Supervised requests require WahTools 20.0.0.92 with working busy status.");
        if (wah != ProviderActivity.Idle)
            return Proposal.Hold(wah == ProviderActivity.Working ? "WahTools is busy. PvP is on hold." : "Waiting for a verified WahTools idle signal.");
        if (!complete) return Proposal.Hold("Waiting for a complete forecast.");
        if (now < cooldown || clearSince is null || now - clearSince.Value < TimeSpan.FromSeconds(5))
            return Proposal.Hold("Checking for five seconds of stable idle time.");
        if (plan.Selected is { } row)
        {
            if (row.Window.Key == requested) return Proposal.Hold("Already requested. Check WahTools and mark caught or skip when done.");
            if (row.Window.Kind == ActivityKind.OceanFishing)
                return row.State == WindowState.Open
                    ? new(Step.RequestBoat, row.Window.Key, 0, "Confirm Auto PvP stopped and WahTools has this Indigo sailing selected. Check bait and gear.")
                    : Proposal.Hold("Confirm Auto PvP stopped. Prepare the Indigo boat in WahTools. Boarding unlocks at registration.");
            var target = FishForecast.Targets.FirstOrDefault(f => f.Name == row.Window.Target);
            return target is null ? Proposal.Hold("Prepare this manual target in WahTools.") :
                new(Step.RequestFish, row.Window.Key, target.Id, $"Confirm Auto PvP stopped and requeue is off. Request one {target.Name} in WahTools.");
        }
        if (!pvpReady && settings.PvpEnabled) return Proposal.Hold("Frontline controls require Auto PvP Series Grind 2.18.1.0.");
        if (plan.State != PlanState.AwaitingPvpConfirmation || settings.PvpMode != PvpMode.Frontline || !pvpReady)
            return Proposal.Hold(plan.Reason);
        if (startSent) return Proposal.Hold("Start requested. Check the Auto PvP queue and Series goal.");
        return new(Step.StartFrontline, plan.Next?.Window.Key, 0,
            "Confirm Auto PvP is stopped, Frontline is selected and your Series goal is unfinished.");
    }
}
