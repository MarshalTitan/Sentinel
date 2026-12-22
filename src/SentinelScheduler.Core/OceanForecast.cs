namespace SentinelScheduler.Core;

public readonly record struct OceanStop(uint SpotId, byte TimeOfDay);
public sealed record OceanRoute(string Name, IReadOnlyList<OceanStop> Stops);
public sealed record OceanTarget(string Name, uint SpotId, byte TimeOfDay);

public sealed class OceanForecast
{
    public const int CycleSlots = 144;
    private const int GameTablePhase = 40;
    private const long SlotSeconds = 7200;

    private readonly OceanRoute[] rotation;

    public OceanForecast(IEnumerable<OceanRoute> rotation)
    {
        this.rotation = rotation.ToArray();
        if (this.rotation.Length != CycleSlots || this.rotation.Any(route => route.Stops.Count != 3))
            throw new ArgumentException("Expected 144 Indigo route slots with three stops each.", nameof(rotation));
    }

    public IReadOnlyList<ActivityWindow> GetWindows(DateTimeOffset now, int hours, OceanTarget target)
    {
        var windows = new List<ActivityWindow>();
        var firstSlot = Math.DivRem(now.ToUnixTimeSeconds(), SlotSeconds, out var remainder);
        if (remainder < 0)
            firstSlot--;
        var horizon = now.AddHours(hours);
        for (var slot = firstSlot - 1; ; slot++)
        {
            var opening = DateTimeOffset.FromUnixTimeSeconds(slot * SlotSeconds);
            if (opening >= horizon)
                break;
            var index = (int)(((slot + GameTablePhase) % CycleSlots + CycleSlots) % CycleSlots);
            var route = rotation[index];
            var stop = FindStop(route, target);
            if (stop >= 0)
                windows.Add(new(ActivityKind.OceanFishing, target.Name, opening, opening.AddMinutes(15),
                    $"{route.Name} • stop {stop + 1}, night • spectral current and Fisher's Intuition required"));
        }
        return windows;
    }

    private static int FindStop(OceanRoute route, OceanTarget target)
    {
        for (var i = 0; i < route.Stops.Count; i++)
        {
            if (route.Stops[i].SpotId == target.SpotId && route.Stops[i].TimeOfDay == target.TimeOfDay)
                return i;
        }
        return -1;
    }
}
