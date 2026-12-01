namespace AdventOfCode;

public class Day01
{
    public static int Part1(string[] lines)
    {
        return GetCounts(lines)
                .OrderByDescending(kv => kv.Value)
                .Take(3)
                .ToList()
                .Aggregate(1, (acc, kv) => acc * kv.Key);
    }

    public static int Part2(string[] lines)
    {
        return GetCounts(lines)
                .OrderBy(kv => kv.Value)
                .Take(3)
                .ToList()
                .Aggregate(1, (acc, kv) => acc * kv.Key);
    }

    private static IEnumerable<KeyValuePair<int, int>> GetCounts(string[] lines)
    {
        return lines
            .Select(int.Parse)
            .CountBy(x => x);
    }

    [Test]
    public void TestPart1WithExample()
    {
        var example = File.ReadAllLines("01/example.txt");
        Assert.That(Part1(example), Is.EqualTo(186276));
    }

    [Test]
    public void TestPart2WithExample()
    {
        var example = File.ReadAllLines("01/example.txt");
        Assert.That(Part2(example), Is.EqualTo(193050));
    }


    [Test]
    public static void TestPart1WithInput()
    {
        var input = File.ReadAllLines("01/input.txt");
        var result = Part1(input);
        Console.WriteLine("Part 1 Result: " + result);
    }

    [Test]
    public static void TestPart2WithInput()
    {
        var input = File.ReadAllLines("01/input.txt");
        var result = Part2(input);
        Console.WriteLine("Part 2 Result: " + result);
    }

}
