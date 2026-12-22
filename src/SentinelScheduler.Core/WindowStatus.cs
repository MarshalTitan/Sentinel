namespace SentinelScheduler.Core;

/// <summary>Read-only projection of Scheduler's last complete observation for local consumers.</summary>
public sealed record WindowStatus(int Minutes, bool Busy, long SampledAt)
{
    public const int Unavailable = -1;
    public const int Occupied = -2;

    public int Read(long now)
    {
        if (now < SampledAt || now - SampledAt > 3000) return Unavailable;
        return Busy ? Occupied : Minutes;
    }

    public static WindowStatus Observe(DateTimeOffset now, long sampledAt, Plan plan,
        ClientActivity client, ProviderActivity fishing, ProviderActivity pvp)
    {
        if (client == ClientActivity.Offline) return new(Unavailable, false, sampledAt);
        static bool Active(ProviderActivity provider) => provider is ProviderActivity.Working
            or ProviderActivity.Queued or ProviderActivity.Finishing;
        var busy = client != ClientActivity.Clear || Active(fishing) || Active(pvp);
        var minutes = Unavailable;
        // Schedule is ordered by opening time. Check both kinds of reservation, even
        // if an ocean voyage starts later than the earliest pending Big Fish.
        foreach (var row in plan.Schedule)
        {
            if (!row.IsPending) continue;
            if (row.State == WindowState.Reserved ||
                row.State == WindowState.Open && row.Window.Kind == ActivityKind.OceanFishing)
                busy = true;
            if (minutes == Unavailable && row.Window.Kind == ActivityKind.BigFish)
            {
                var delta = Math.Ceiling((row.Window.Opens - now).TotalMinutes);
                if (delta <= 100000) minutes = (int)Math.Max(0, delta);
            }
        }
        return new(minutes, busy, sampledAt);
    }
}
