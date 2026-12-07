namespace AdventOfCode;

public class Day02
{
    private static readonly string waypoints = "roygbv";

    public static int Part1(string program)
    {
        int programLength = program.Length;
        string repeatedWaypoints = string.Concat(Enumerable.Repeat(waypoints, programLength));
        Console.WriteLine($"Repeated waypoints: {repeatedWaypoints}");
        
        int distance = 0;
        int currentIndex = 0; // Start at the beginning of the repeated waypoints
        Console.WriteLine($"Starting at character: '{repeatedWaypoints[currentIndex]}', index: {currentIndex}");
        foreach (char c in program)
        {
            int index = repeatedWaypoints.IndexOf(c, currentIndex);
            if (index == 0)
            {
                distance += waypoints.Length;
                currentIndex += waypoints.Length;
                Console.WriteLine($"Index is 0, adding waypoints length: {waypoints.Length}");
                Console.WriteLine($"Current index set to: {currentIndex}");
                Console.WriteLine($"Moved to character: '{c}', index: {currentIndex}, total distance: {distance}");
                continue;
            }
            int hop = Math.Abs(index - currentIndex);
            if (hop == 0)
            {
                distance += waypoints.Length;
                currentIndex += waypoints.Length;
                Console.WriteLine($"Hop is 0, so we have to add waypoints length: {waypoints.Length}");
                Console.WriteLine($"Current index set to: {currentIndex}");
                Console.WriteLine($"Moved to character: '{c}', index: {currentIndex}, total distance: {distance}");
                continue;
            }
            distance += hop;
            currentIndex += hop;
            
            Console.WriteLine($"Moved to character: '{c}', index: {currentIndex}, total distance: {distance}");
        }

        return distance;
    }

    public static int Part2(string program)
    {
        // int distance = 0;
        Console.WriteLine($"Program for Part2: {program}");
        string[] programChars = [.. program.Select(c => c.ToString())];
        Console.WriteLine($"Program characters: {string.Join(", ", programChars)}");
        string[] newProgram = [];
        string newWaypoints = "rvbgyo";
        // Iterate through each waypoint character and check if it exists in the program characters.
        foreach (char c in newWaypoints)
        {
            Console.WriteLine($"Checking character '{c}' against program characters: {string.Join(", ", programChars)}");
            // If it does exist, let's remove that one instance of it from the program characters and add it to the new program.
            if (programChars.Contains(c.ToString()))
            {         
                // Check how many times this character appears in the program characters.
                int count = programChars.Count(x => x == c.ToString());
                Console.WriteLine($"Character '{c}' appears {count} time(s) in program characters.");
                

                // If it appears more than once, remove all instances and put in the new program that many times.
                if (count > 1)
                {
                    Console.WriteLine($"Character '{c}' appears more than once, removing all instances.");
                    programChars = programChars.Where(x => x != c.ToString()).ToArray();
                    for (int i = 0; i < count; i++)
                    {
                        newProgram = newProgram.Append(c.ToString()).ToArray();
                    }
                    Console.WriteLine($"New program after adding '{c}' {count} times: {string.Join(", ", newProgram)}");
                }

                // If it appears only once, remove that instance and add it to the new program.
                if (count == 1)
                {
                    Console.WriteLine($"Character '{c}' appears only once, removing it from program characters.");
                    programChars = programChars.Where(x => x != c.ToString()).ToArray();
                    newProgram = newProgram.Append(c.ToString()).ToArray();
                    Console.WriteLine($"New program after adding '{c}': {string.Join(", ", newProgram)}");
                }

                // If it doesn't appear in the program characters, skip it.
                if (count == 0)
                {
                    Console.WriteLine($"Character '{c}' does not appear in program characters, skipping it.");
                    continue;
                }
            }
        }

        Console.WriteLine($"New program after adding missing characters: {newProgram}");

        return Part1($"{string.Join("", newProgram)}");
    }

    [TestCase("roygbv", 11)]
    [TestCase("vbgyor", 30)]
    [TestCase("vvvvvv", 35)]
    public void TestPart1Examples(string program, int expected)
    {
        int result = Part1(program);
        Assert.That(result, Is.EqualTo(expected));
    }


    [Test]
    public static void TestPart1WithInput()
    {
        var input = File.ReadAllText("02/input.txt");
        Console.WriteLine($"Input: {input}");
        var result = Part1(input);
        Console.WriteLine("Part 1 Result: " + result);
    }

    [TestCase("vrvbvg", 33)]
    [TestCase("groovyyoyo", 55)]
    [TestCase("roygbvroygbvroygbv", 103)]
    public void TestPart2Examples(string program, int expected)
    {
        int result = Part2(program);
        Assert.That(result, Is.EqualTo(expected));
    }

    [Test]
    public static void TestPart2WithInput()
    {
        var input = File.ReadAllText("02/input.txt");
        var result = Part2(input);
        Console.WriteLine("Part 2 Result: " + result);
    }

}
