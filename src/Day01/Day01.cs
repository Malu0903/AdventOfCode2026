namespace AdventOfCode2026.Day01;

internal class Day01
{
    internal static void Solve()
    {
        var containers = new Dictionary<int, int>();

        foreach (var containerId in File.ReadLines("Day01/input.txt"))
        {
            if (!int.TryParse(containerId, out int id)) continue;
            containers.TryGetValue(id, out int value);
            containers[id] = value + 1;
        }

        var orderedValues = containers.OrderByDescending(x => x.Value);

        // Part 1
        Console.WriteLine(orderedValues.Take(3).Aggregate(1, (acc, container) => acc * container.Key));
        // containers = 2, 3, 4
        // acc * containers.Key
        // 1   * 2 = 2
        // 2   * 3 = 6
        // 6   * 4 = 24

        // Part 2
        Console.WriteLine(orderedValues.TakeLast(3).Aggregate(1, (acc, container) => acc * container.Key));
    }
}
