namespace SentinelScheduler.Core;

// Local calendar history contains only allowlisted activity IDs and bounded seconds.
// A median prevents a single long path from displacing the usual preparation time.
public sealed class TravelHistory
{
    public Dictionary<string, List<int>> Samples { get; set; } = [];
    [System.Text.Json.Serialization.JsonIgnore] public bool Dirty { get; set; }

    public void Clean()
    {
        Samples = (Samples ?? []).Where(row => Known(row.Key) && row.Value != null)
            .ToDictionary(row => row.Key, row => row.Value.Where(s => s is >= 1 and <= 1800).TakeLast(11).ToList());
    }

    private static bool Known(string id) => CoordinationSettings.Supported.Any(row => row.Id == id);

    public void Record(string id, int seconds)
    {
        if (!Known(id) || seconds is < 1 or > 1800) return;
        if (!Samples.TryGetValue(id, out var durations)) Samples[id] = durations = [];
        if (durations.Count >= 11) durations.RemoveAt(0);
        durations.Add(seconds);
        Dirty = true;
    }

    public int Seconds(string id)
    {
        if (!Samples.TryGetValue(id, out var durations) || durations.Count == 0) return 0;
        var sorted = durations.Order().ToArray();
        return (sorted[(sorted.Length - 1) / 2] + sorted[sorted.Length / 2] + 1) / 2;
    }
}

// Observe an existing route. No destination, coordinates, or other game data are saved.
// An idle snapshot is a success only when the same sequence reports a fresh arrival.
public sealed class RouteObservation
{
    public string Tracked { get; private set; } = "";
    private long sequence;
    private DateTimeOffset started, last;
    private DateTimeOffset? previousArrival;

    public void Reset() => Tracked = "";

    public int Observe(string id, long key, bool active, DateTimeOffset? arrived, DateTimeOffset now)
    {
        bool same = Tracked == id && key > 0 && sequence == key && now >= last && (now - last).TotalSeconds <= 3;
        if (!active)
        {
            Reset();
            if (same && arrived is {} end && end != previousArrival && end >= last && end <= now &&
                (end - started).TotalSeconds is >= 1 and <= 1800)
                return (int)Math.Ceiling((end - started).TotalSeconds);
            return 0;
        }
        if (!same)
        {
            Tracked = id;
            sequence = key;
            previousArrival = arrived;
            started = now;
        }
        last = now;
        return 0;
    }

    public static bool Blocked(string action, string owner, bool moving) =>
        action is "Start" or "Resume" && (owner.Length > 0 || moving);
}
