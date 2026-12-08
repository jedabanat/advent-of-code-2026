using System.Numerics;

namespace AdventOfCode;

public class Day08
{
    public static string Part1(string seed, int start, int length)
    {
        // we get a seed, the character start position, and the length of the password to generate.

        // for each step, starting from step n = 1, we find the n chars that start at Nth char of the string, and copy them
        // in reverse order to the end of the string

        // so step 1 would just use the first char of the string
        // step 2 would use 2 chars starting at the 2nd char of the string
        // step 3 would use 3 chars starting at the 3rd char of the string, and so on

        // we continue this process until we have generated enough characters to reach the desired length of the password.

        // initialize the password with the seed
        var password = seed;

        // start generating characters from step n = 1
        for (int n = 0; password.Length < start + length; n++)
        {
            // n starts at 0 here, so step n + 1 copies n + 1 characters starting at index n
            var segment = password.Substring(n, n + 1);
            Console.WriteLine($"step {n + 1}: segment = {segment}");
            // lets get the indexes of the characters we are copying
            var indexes = Enumerable.Range(n, segment.Length).ToArray();
            Console.WriteLine($"copying positions: {string.Join(", ", indexes)}");
            // reverse the segment and append to the password
            var reversedSegment = new string(segment.Reverse().ToArray());
            Console.WriteLine($"step {n + 1}: reversed segment = {reversedSegment}");
            // write the indexes of the reversed segment
            Console.WriteLine($"reversed segment indexes: {string.Join(", ", indexes)}");   
            password += reversedSegment;
        }
        Console.WriteLine("password: " + password);
        // start is a character position starting at 1, but Substring indexes start at 0
        return password.Substring(start - 1, length);
    }

    [Test]
    [Category("Day08Example")]
    public static void TestPart1WithExample()
    {
        Assert.That(Part1(seed: "abcde", start: 60, length: 8), Is.EqualTo("dceacbed"));
    }


    [Test]
    [Category("Day08Example")]
    public static void TestPart1WithInput()
    {
        var result = Part1(seed: "mrsnwqfb", start: 1631, length: 16);
        Console.WriteLine("Part 1 Result: " + result);
    }

    public static string Part2(string seed, BigInteger start, int length)
    {
        // okay so int is not going to cut it
        // loop is most likely going to OOM, password would be incredibly large

        // hmm can we work backwards?

        // based on the copying order from part 1 (these are indexes starting at 0):
        // Copy positions: 1, 2
        // Reversed segment indexes: 2, 1
        // Copy positions: 2, 3, 4
        // Reversed segment indexes: 4, 3, 2
        // Copy positions: 3, 4, 5, 6
        // Reversed segment indexes: 6, 5, 4, 3

        var password = string.Empty;

        // only work out the characters we need, one at a time
        for (int i = 0; i < length; i++)
        {
            // this is a position starting at 1, even though the variable is called charIndex
            BigInteger charIndex = start + i;
            
            // keep following the character backwards until it points somewhere inside the seed
            while(charIndex > seed.Length)
            {
                // how many characters beyond the original seed do we need to reach?
                BigInteger charsRemaining = charIndex - seed.Length;
                // step n adds n characters, so after n steps we have added n * (n + 1) / 2
                // rearrange that with sqrt to estimate which step first reached this position
                BigInteger step = (BigInteger)Math.Ceiling((Math.Sqrt(1 + 8 * (double)charsRemaining) - 1) / 2);
                Console.WriteLine("approx steps needed: " + step);

                // if rounding put us below the required step, move forward until it reaches the character
                while (step * (step + 1) / 2 < charsRemaining)
                {
                    step++;
                }

                // the string length before this step tells us where the newly copied block starts
                BigInteger lengthBefore = seed.Length + (step - 1) * step / 2;
                Console.WriteLine("length before current step: " + lengthBefore);
                // find where our character sits inside that block, starting at 1
                BigInteger positionInBlock = charIndex - lengthBefore;
                Console.WriteLine("position in current block: " + positionInBlock);

                // the copied block was reversed, so its first character came from position 2 * step - 1
                // follow this character back to its position before it was copied
                charIndex = 2 * step - positionInBlock;
            }
            // now it is inside the seed, convert the position to an index and add the character
            password += seed[(int)charIndex - 1];
        }
    
        return password;
    }

    [Test]
    [Category("Day08Example")]
    public static void TestPart2WithExample()
    {
        Assert.That(Part2(seed: "abcde", start: 60 + 100000000000000, length: 8), Is.EqualTo("edebcaac"));

    }

    [Test]
    [Category("Day08Example")]
    public static void TestPart2WithInput()
    {
        var result = Part2(seed: "mrsnwqfb", start: 1631 + 100000000000000, length: 16);
        Console.WriteLine("Part 2 Result: " + result);
    }

}
