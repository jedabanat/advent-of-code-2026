namespace AdventOfCode;

public class Day01
{
    public static int Part1(string[] lines)
    {
        var counts = GetCounts(lines);
        var topThree = counts.OrderByDescending(kv => kv.Value).Take(3);

        Console.WriteLine("Top three most common values:");
        foreach (var kv in topThree)
        {
            Console.WriteLine($"{kv.Key}: {kv.Value}");
        }

        var productOfTopThree = topThree.Aggregate(1, (acc, kv) => acc * kv.Key);
        return productOfTopThree;
    }

    public static int Part2(string[] lines)
    {
        var counts = GetCounts(lines);
        var topThree = counts.OrderBy(kv => kv.Value).Take(3);

        Console.WriteLine("Top three least common values:");
        foreach (var kv in topThree)
        {
            Console.WriteLine($"{kv.Key}: {kv.Value}");
        }

        var productOfTopThree = topThree.Aggregate(1, (acc, kv) => acc * kv.Key);
        return productOfTopThree;
    }

    private static Dictionary<int, int> GetCounts(string[] lines)
    {
        var counts = new Dictionary<int, int>();
        foreach (var line in lines)
        {
            var value = int.Parse(line);
            if (!counts.ContainsKey(value))
                counts[value] = 0;
            counts[value]++;
        }
        return counts;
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
