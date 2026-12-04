
namespace AdventOfCode;

public class Day04
{
    public static (string instructions, int numberOfInstructions) GetInstructions(string barcode)
    {
        int barcodeLength = barcode.Length;

        // lets try from the smallest possible instruction length all the way to the full length of the barcode (worse case scenario)
        for (int instructionLength = 1; instructionLength <= barcodeLength; instructionLength++)
        {
            char[] instructions = new char[instructionLength];
            Console.WriteLine($"Trying instruction length: {instructionLength}");

            // tracking if there is a conflict with the current instruction length
            bool hasConflict = false;

            for (int index = 0; index < barcodeLength; index++)
            {
                char colour = barcode[index];
                if (colour == '?')
                    continue; // just skip illegible colours for now

                int slot = index % instructionLength;
                
                // TI(re)L that null char is '\0' in C#
                if (instructions[slot] == '\0') 
                {
                    instructions[slot] = colour;
                }
                else if (instructions[slot] != colour)
                {
                    hasConflict = true;
                    break;
                }
            }
            if (!hasConflict)
            {
                // just going to replace any remaining '\0' with 'r' as a default (probably going to shoot myself in the foot for this...)
                for (int j = 0; j < instructions.Length; j++)
                {
                    if (instructions[j] == '\0')
                        instructions[j] = 'r';
                }
                return (new string(instructions), instructions.Length);
            }
        }
        return (string.Empty, 0);   
    }

    public static int Part1(string[] input)
    {
        int totalInstructions = 0;
        foreach (var barcode in input)
        {
            totalInstructions += GetInstructions(barcode).numberOfInstructions;
        }

        return totalInstructions;
    }

    [TestCase("rgbrgbrgbr", "rgb", 3)]
    [TestCase("?rv", "vr", 2)]
    [TestCase("o??v???y", "oryvr", 5)]
    [TestCase("??bg?v??", "rvbg", 4)]
    [TestCase("??b?????", "b", 1)]
    [TestCase("???", "r", 1)]
    [TestCase("rro???g?g?????r???????g???yy?v?o???vb?g???y??v?or????r?o????????r??v?r", "rrovbrgogryyrvro", 16)]
    [Category("Day04Examples")]
    public static void TestPart1WithExamples(string barcode, string expectedInstructions, int expectedNumberOfInstructions)
    {
        Console.WriteLine("Testing barcode: " + barcode);
        var (instructions, numberOfInstructions) = GetInstructions(barcode);
        Console.WriteLine("Expected instructions:  " + expectedInstructions);
        Console.WriteLine("Generated instructions: " + instructions);
        Assert.That(instructions, Is.EqualTo(expectedInstructions));
        Assert.That(numberOfInstructions, Is.EqualTo(expectedNumberOfInstructions));
    }

    [Test]
    public static void TestPart1WithInput()
    {
        var input = File.ReadAllLines("04/input.txt");
        var result = Part1(input);
        Console.WriteLine("Part 1 Result: " + result);
    }

    [Test]
    public static void TestPart2WithInput()
    {
        string input = File.ReadAllText("04/input.txt").ReplaceLineEndings("");
        var result = GetInstructions(input);
        Console.WriteLine("Part 2 Result: " + result);
    }

}
