namespace SentinelScheduler.Core;

// Conditions and weather thresholds from the FFX|V Fish Tracker (see LICENSE-FishTracker.txt).
public sealed record FishRule(uint Id, string Name, string Zone, int Start, int End,
    int PreviousLow, int PreviousHigh, int CurrentLow, int CurrentHigh, string Prep);

public static class FishForecast
{
    public static readonly IReadOnlyList<FishRule> Targets = [
        new(33244, "Lancetfish", "The Tempest", 0, 2, 20, 80, 0, 20, "Squid Strip • 2 Mora Tecta"),
        new(52000, "Iron Oxydoras", "Kozama'uka", 13, 15, 60, 75, 75, 85, "Golden Stonefly Nymph • mooch Dumplingfish"),
        new(41408, "Gharlichthys", "Thavnair", 14, 16, 20, 25, 40, 80, "Mackerel Strip • 12 Basilosaurus"),
        new(33241, "Cinder Surprise", "Amh Araeng", 0, 2, 60, 70, 70, 80, "Desert Dessert Frog • 10 Sand Egg"),
        new(49794, "Purse of Riches", "Tuliyollal", 16, 18, 80, 85, 95, 100, "Ghost Nipper"),
        new(41412, "Sidereal Whale", "Ultima Thule", 0, 8, 85, 100, 0, 15, "Stardust • 1 Phallaina, 2 Unbegotten, 3 E.B.E.-9318"),
        new(52009, "Skyfrond", "Yak T'el", 16, 21, 0, 15, 85, 100, "Red Maggots • 1 Moonmarking Saucer, 3 Flawless Saucer"),
        new(52011, "Triple Threat", "Living Memory", 8, 13, 20, 40, 10, 20, "Ghost Nipper • 1 Shined Copper Shark, 2 Copper Shark")
    ];

    private static int Weather(long period)
    {
        // Three 1,400-second weather periods per Eorzean day.
        uint seed = (uint)(period / 3 * 100 + (period + 1) % 3 * 8);
        uint folded = seed ^ (seed << 11);
        return (int)((folded ^ (folded >> 8)) % 100);
    }

    public static IEnumerable<ActivityWindow> Windows(FishRule fish, DateTimeOffset now)
    {
        long firstDay = now.ToUnixTimeSeconds() / 4200 - 1;
        int future = 0;
        for (long day = firstDay; day <= firstDay + 7500; day++)
        {
            var period = day * 3 + fish.Start / 8;
            var current = Weather(period);
            if (current < fish.CurrentLow || current >= fish.CurrentHigh) continue;
            var previous = Weather(period - 1);
            if (previous < fish.PreviousLow || previous >= fish.PreviousHigh) continue;
            var start = DateTimeOffset.FromUnixTimeSeconds(day * 4200 + fish.Start * 175);
            var end = start.AddSeconds((fish.End - fish.Start) * 175);
            if (end < now.AddMinutes(-5)) continue;
            yield return new(ActivityKind.BigFish, fish.Name, start, end, $"{fish.Zone} • {fish.Prep}");
            if (start > now && ++future >= 4 && start > now.AddHours(24)) yield break;
        }
    }
}
