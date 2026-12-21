using System.Numerics;

namespace AdventOfCode;

public class Day07
{
    public static (int, int) Part1(string[] instructions)
    {
        // we need to find SHOVEL, but some points depend on other points first
        // keep the coordinates we have worked out so far
        var coordinates = new Dictionary<string, (int x, int y)>();

        // the instructions are not necessarily in order
        // so keep going through them until we know where SHOVEL is
        while (!coordinates.ContainsKey("SHOVEL"))
        {
            foreach (var instruction in instructions)
            {
                var parts = instruction.Split(' ');
                string name = parts[0];

                // already know where this point is, so skip it
                if (coordinates.ContainsKey(name))
                    continue;

                // "A is at 10,20" gives us the coordinates straight away
                if (parts[2] == "at")
                {
                    var xy = parts[3].Split(',');
                    coordinates[name] = (int.Parse(xy[0]), int.Parse(xy[1]));
                }
                // "B is +3,-2 from A" means add the offset to A
                // but we can only do that once we know where A is
                else if (parts[3] == "from")
                {
                    if (coordinates.TryGetValue(parts[4], out var reference))
                    {
                        var offset = parts[2].Split(',');

                        coordinates[name] = (
                            reference.x + int.Parse(offset[0]),
                            reference.y + int.Parse(offset[1]));
                    }
                }
                // "C is between A and B" means take the midpoint
                // need both endpoints before we can work this one out
                else if (parts[2] == "between")
                {
                    if (coordinates.TryGetValue(parts[3], out var a) &&
                        coordinates.TryGetValue(parts[5], out var b))
                    {
                        coordinates[name] = (
                            (a.x + b.x) / 2,
                            (a.y + b.y) / 2);
                    }
                }
            }
        }
        
        // now we have the coordinates of the shovel
        return coordinates["SHOVEL"];
    }

    [Test]
    public static void TestPart1WithExample()
    {
        string[] input =
        {
            "A is at 10606,13707",
            "B is +17,-161 from A",
            "C is -91,+60 from D",
            "E is at 10379,13888",
            "G is +0,-0 from H",
            "SHOVEL is between F and C",
            "F is at 9960,13817",
            "D is between E and B"
        };
        Assert.That(Part1(input), Is.EqualTo((10185,13797)));
    }

    [Test]
    public static void TestPart1WithInput()
    {
        var input = File.ReadAllLines("07/input.txt");
        var result = Part1(input);
        Console.WriteLine("Part 1 Result: " + result);
    }

    public static (int x, int y) Part2(string[] instructions)
    {
        // ok so now looking for X
        string target = "X";

        // X can be anywhere(!) in an instruction, not just the first name

        // some points depend on each other, so we cannot always work out one coordinate at a time
        // lets write the instructions as equations and cancel out the points they share
        // e.g. if M is between X and Y, and M is also between A and Y, then X must equal A

        // keep the points on the left and the coordinates on the right
        // so "A is +3,-2 from B" becomes A - B = (3,-2)
        // and "M is between A and B" becomes 2 * M - A - B = (0,0)

        // we need to multiply equations before subtracting them to keep everything as whole numbers
        var equations = new SortedDictionary<string,
            (SortedDictionary<string, BigInteger> terms, BigInteger x, BigInteger y)>(StringComparer.Ordinal);

        // add the number in front of this point to the equation
        void Add(SortedDictionary<string, BigInteger> terms, string name, BigInteger amount)
        {
            terms.TryGetValue(name, out var previous);
            BigInteger value = previous + amount;

            // if we get something like A - A, remove it since it is now zero
            if (value == 0)
                terms.Remove(name);
            else
                terms[name] = value;
        }

        // lets try to keep the numbers smaller by dividing out anything they all have in common
        void Simplify(SortedDictionary<string, BigInteger> terms,
            ref BigInteger x, ref BigInteger y, ref BigInteger multiplier)
        {
            // include both coordinates, the points, and the target multiplier
            BigInteger common = BigInteger.GreatestCommonDivisor(x, y);
            common = BigInteger.GreatestCommonDivisor(common, multiplier);

            foreach (var number in terms.Values)
                common = BigInteger.GreatestCommonDivisor(common, number);

            // no common factor greater than 1, so leave this equation alone
            if (common <= 1)
                return;

            foreach (string name in terms.Keys.ToList())
                terms[name] /= common;

            x /= common;
            y /= common;
            multiplier /= common;
        }

        // first go through each instruction and build its equation
        foreach (string instruction in instructions)
        {
            var parts = instruction.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            var terms = new SortedDictionary<string, BigInteger>(StringComparer.Ordinal);
            BigInteger x = 0, y = 0;

            // for "A is at 10,20", put 1 * A on the left and (10,20) on the right
            if (parts[2] == "at")
            {
                Add(terms, parts[0], 1);
                var values = parts[3].Split(',');
                x = BigInteger.Parse(values[0]);
                y = BigInteger.Parse(values[1]);
            }
            else if (parts[2] == "between")
            {
                // for "M is between A and B", put 2 * M - A - B on the left
                // the coordinates on the right stay at (0,0)
                Add(terms, parts[0], 2);
                Add(terms, parts[3], -1);
                Add(terms, parts[5], -1);
            }
            else if (parts[3] == "from")
            {
                // for "A is +3,-2 from B", put A - B on the left and the offset on the right
                Add(terms, parts[0], 1);
                Add(terms, parts[4], -1);
                var values = parts[2].Split(',');
                x = BigInteger.Parse(values[0]);
                y = BigInteger.Parse(values[1]);
            }

            // now lets cancel out as many points as we can using the other equations
            while (terms.Count > 0)
            {
                // start with the first name alphabetically so we always work in the same order
                string name = terms.First().Key;

                // no equation starting with this name yet, so simplify this one and keep it
                if (!equations.TryGetValue(name, out var existing))
                {
                    BigInteger multiplier = 0;
                    Simplify(terms, ref x, ref y, ref multiplier);
                    equations[name] = (terms, x, y);
                    break;
                }

                // both equations contain this point, so lets make its numbers match
                // e.g. if one has 2 * A and the other has 3 * A, multiply them by 3 and 2
                // then subtract one from the other to cancel A
                // divide by the common factor first so we use the smallest multipliers
                BigInteger common = BigInteger.GreatestCommonDivisor(terms[name], existing.terms[name]);
                BigInteger scale = existing.terms[name] / common;
                BigInteger factor = terms[name] / common;

                // multiply this whole equation, not just the point we want to cancel
                foreach (string key in terms.Keys.ToList())
                    terms[key] *= scale;

                // subtract the matching multiple of the other equation
                foreach (var term in existing.terms)
                    Add(terms, term.Key, -factor * term.Value);

                // whatever we do to the points, we also need to do to the coordinates
                x = x * scale - factor * existing.x;
                y = y * scale - factor * existing.y;

                BigInteger unused = 0;
                Simplify(terms, ref x, ref y, ref unused);
            }
        }

        // now lets use these equations to find the coordinates of X
        // start with X = X, then replace the point on the right with its equation
        // keep doing that until there are no points left on the right
        var remaining = new SortedDictionary<string, BigInteger>(StringComparer.Ordinal)
        {
            [target] = 1
        };
        BigInteger resultX = 0, resultY = 0;
        // track the number in front of X as well, since multiplying an equation changes both sides
        BigInteger targetMultiplier = 1;

        while (remaining.Count > 0)
        {
            // take the next point we still need to replace
            var term = remaining.First();
            remaining.Remove(term.Key);

            equations.TryGetValue(term.Key, out var equation);

            // multiply both sides so this point can be replaced without introducing fractions
            BigInteger common = BigInteger.GreatestCommonDivisor(term.Value, equation.terms[term.Key]);
            BigInteger scale = equation.terms[term.Key] / common;
            BigInteger factor = term.Value / common;

            // scale the target and coordinates, then add this point's coordinate part
            targetMultiplier *= scale;
            resultX = resultX * scale + factor * equation.x;
            resultY = resultY * scale + factor * equation.y;

            foreach (string name in remaining.Keys.ToList())
                remaining[name] *= scale;

            // the other points in this equation move to the right with their signs flipped
            // add them to the remaining points, cancelling any that become zero
            foreach (var other in equation.terms)
            {
                if (other.Key != term.Key)
                    Add(remaining, other.Key, -factor * other.Value);
            }

            Simplify(remaining, ref resultX, ref resultY, ref targetMultiplier);
        }

        // no points left on the right, so we just need to divide out the number in front of X
        return ((int)(resultX / targetMultiplier), (int)(resultY / targetMultiplier));
    }

    [Test]
    [Category("Day07Example")]
    public static void TestPart2WithInput()
    {
        var input = File.ReadAllLines("07/input.txt");
        var result = Part2(input);
        Console.WriteLine("Part 2 Result: " + result);
    }

}
