using System.Numerics;

namespace AdventOfCode;

public class Day11
{
    public static long Part1(string[] input)
    {
        long acc = 2026;

        foreach (string instruction in input)
        {
            if (string.IsNullOrWhiteSpace(instruction))
                continue;

            var parts = instruction.Split(' ', StringSplitOptions.RemoveEmptyEntries);

            // Check the condition BEFORE changing acc.
            if (parts.Length > 5)
            {
                string comparison = parts[7];
                long limit = long.Parse(parts[8]);

                if (comparison == "<" && acc >= limit)
                    continue;

                if (comparison == ">" && acc <= limit)
                    continue;
            }

            if (parts[2] == "acc")
            {
                // acc = acc + X
                long amount = long.Parse(parts[4]);
                acc += amount;
            }
            else
            {
                // acc = X - acc
                long amount = long.Parse(parts[2]);
                acc = amount - acc;
            }
        }

        return acc;
    }

    [Test]
    [Category("Day11Example")]
    public static void TestPart1WithExample()
    {
        var input = File.ReadAllLines("11/example.txt");
        var result = Part1(input);
        Assert.That(result, Is.EqualTo(3545));
    }

    [Test]
    [Category("Day11Example")]
    public static void TestPart1WithInput()
    {
        var input = File.ReadAllLines("11/input.txt");
        var result = Part1(input);
        Console.WriteLine("Part 1 Result: " + result);
    }
    public static BigInteger Part2(string[] input)
    {
        // ok so the starting value is actually a location, and we need every location that ends up at 2026
        // locations can be negative and there is no upper limit, so we cannot just try them all

        // lets start with the answer we want and work backwards through the instructions
        // acc = acc + X can be undone by subtracting X
        // acc = X - acc can be undone by doing X - acc again

        // an instruction with a condition has two possibilities:
        // it runs, so undo it and check the previous value satisfies the condition
        // or it does not run, so keep the value if the condition is false

        // keep ranges of possible values instead of storing every location separately
        // the endpoints are included, so (2026,2026) is just the one value to start with
        var ranges = new List<(BigInteger start, BigInteger end)>
        {
            (2026, 2026)
        };

        for (int index = input.Length - 1; index >= 0; index--)
        {
            if (string.IsNullOrWhiteSpace(input[index]))
                continue;

            var parts = input[index].Split(' ', StringSplitOptions.RemoveEmptyEntries);
            bool isAddition = parts[2] == "acc";
            BigInteger amount = BigInteger.Parse(isAddition ? parts[4] : parts[2]);
            var nextRanges = new List<(BigInteger start, BigInteger end)>();

            // only keep a range if it contains at least one integer
            void AddRange(BigInteger start, BigInteger end)
            {
                if (start <= end)
                    nextRanges.Add((start, end));
            }

            foreach (var (start, end) in ranges)
            {
                BigInteger previousStart;
                BigInteger previousEnd;

                if (isAddition)
                {
                    // subtract the amount from both ends to undo the addition
                    previousStart = start - amount;
                    previousEnd = end - amount;
                }
                else
                {
                    // subtracting from X reverses the range, so the old end becomes the new start
                    previousStart = amount - end;
                    previousEnd = amount - start;
                }

                if (parts.Length > 5)
                {
                    BigInteger limit = BigInteger.Parse(parts[8]);

                    if (parts[7] == "<")
                    {
                        // if acc >= limit, the instruction does nothing
                        AddRange(BigInteger.Max(start, limit), end);

                        // if it runs, the previous value must be strictly below the limit
                        previousEnd = BigInteger.Min(previousEnd, limit - 1);
                    }
                    else
                    {
                        // if acc <= limit, the instruction does nothing
                        AddRange(start, BigInteger.Min(end, limit));

                        // if it runs, the previous value must be strictly above the limit
                        previousStart = BigInteger.Max(previousStart, limit + 1);
                    }
                }

                AddRange(previousStart, previousEnd);
            }

            // sort the ranges, then join any that overlap or sit directly next to each other
            // e.g. (1,3) and (4,6) can just be stored as (1,6)
            // this also means we only count each starting location once
            var merged = new List<(BigInteger start, BigInteger end)>();

            foreach (var range in nextRanges.OrderBy(range => range.start))
            {
                if (merged.Count == 0 || range.start > merged[^1].end + 1)
                {
                    merged.Add(range);
                }
                else
                {
                    var (start, end) = merged[^1];
                    merged[^1] = (start, BigInteger.Max(end, range.end));
                }
            }

            ranges = merged;
        }

        // now these are the possible locations before any instructions run
        // add 1 because both ends of each range are included
        BigInteger result = 0;

        foreach (var (start, end) in ranges)
        {
            result += end - start + 1;
        }

        return result;
    }

    [Test]
    [Category("Day11Example")]
    public static void TestPart2WithExample()
    {
        var input = File.ReadAllLines("11/example.txt");
        var result = Part2(input);
        Assert.That(result, Is.EqualTo(new BigInteger(40)));
    }

    [Test]
    [Category("Day11Example")]
    public static void TestPart2WithInput()
    {
        var input = File.ReadAllLines("11/input.txt");
        var result = Part2(input);
        Console.WriteLine("Part 2 Result: " + result);
    }
}
