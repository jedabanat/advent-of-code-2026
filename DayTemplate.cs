namespace AdventOfCode;

public class DayTemplate
{
    public static int Part1()
    {
        return 1;
    }

    public static int Part2()
    {
        return 2;
    }

    [Test]
    public static void TestPart1WithExample()
    {
        var example = File.ReadAllLines("01/example.txt");
        Assert.That(Part1(), Is.EqualTo(1));
    }

    [Test]
    public static void TestPart2WithExample()
    {
        var example = File.ReadAllLines("01/example.txt");
        Assert.That(Part2(), Is.EqualTo(2));
    }


    [Test]
    public static void TestPart1WithInput()
    {
        var input = File.ReadAllLines("01/input.txt");
        var result = Part1();
        Console.WriteLine("Part 1 Result: " + result);
    }

    [Test]
    public static void TestPart2WithInput()
    {
        var input = File.ReadAllLines("01/input.txt");
        var result = Part2();
        Console.WriteLine("Part 2 Result: " + result);
    }

}
