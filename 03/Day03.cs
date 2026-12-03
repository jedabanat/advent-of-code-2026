namespace AdventOfCode;

public class Day03
{
    public static int Part1(char[][] map)
    {
        int rows = map.Length;
        int cols = map[0].Length;
        int squareCount = 0;

        for (int row = 0; row < rows; row++)
        {
            for (int col = 0; col < cols; col++)
            {
                // ignore cells that are not trees
                if (map[row][col] != '#')
                    continue;

                // check for squares of increasing size starting from this tree
                for (int size = 1; row + size < rows && col + size < cols; size++)
                {
                    if (map[row + size][col] == '#' &&
                        map[row][col + size] == '#' &&
                        map[row + size][col + size] == '#')
                    {
                        squareCount++;
                    }
                }
            }
        }
        return squareCount;
    }

    [Test]
    public void TestPart1Example1()
    {
        char[][] map = [
        ['#', '.', '.', '.', '#'],
        ['.', '.', '.', '.', '.'],
        ['.', '.', '.', '.', '.'],
        ['.', '.', '.', '.', '.'],
        ['#', '.', '.', '.', '#']
        ];
        int expected = 1;
        int result = Part1(map);
        Assert.That(result, Is.EqualTo(expected));
    }

    [Test]
    public void TestPart1Example2()
    {
        char[][] map = [
        ['.', '#', '.', '.', '#'],
        ['.', '.', '.', '.', '.'],
        ['.', '.', '.', '.', '.'],
        ['.', '#', '.', '.', '#'],
        ['.', '.', '.', '.', '.']
        ];
        int expected = 1;
        int result = Part1(map);
        Assert.That(result, Is.EqualTo(expected));
    }

    [Test]
    public void TestPart1Example3()
    {
        char[][] map = [
        ['#', '.', '#', '#', '#'],
        ['.', '#', '#', '.', '#'],
        ['#', '#', '.', '#', '#'],
        ['.', '#', '.', '#', '.'],
        ['.', '#', '#', '.', '#']
        ];
        int expected = 1;
        int result = Part1(map);
        Assert.That(result, Is.EqualTo(expected));
    }

    [Test]
    public void TestPart1Example4()
    {
        char[][] map = [
        ['#', '.', '.', '#'],
        ['.', '#', '#', '.'],
        ['.', '#', '#', '.'],
        ['#', '.', '.', '#']
        ];
        int expected = 2;
        int result = Part1(map);
        Assert.That(result, Is.EqualTo(expected));
    }

    [Test]
    public void TestPart1Example5()
    {
        char[][] map = [
        ['#', '.', '.', '#', '#'],
        ['.', '.', '.', '.', '.'],
        ['.', '.', '#', '.', '#'],
        ['.', '.', '.', '.', '.'],
        ['#', '.', '#', '.', '#']
        ];
        int expected = 2;
        int result = Part1(map);
        Assert.That(result, Is.EqualTo(expected));
    }

    [Test]
    public void TestPart1Example6()
    {
        char[][] map = [
        ['#', '#', '#', '#', '#'],
        ['#', '#', '#', '#', '#'],
        ['#', '#', '#', '#', '#'],
        ['#', '#', '#', '#', '#'],
        ['#', '#', '#', '#', '#']
        ];
        int expected = 30;
        int result = Part1(map);
        Assert.That(result, Is.EqualTo(expected));
    }

    [Test]
    public static void TestPart1WithInput()
    {
        var input = File.ReadAllLines("03/input.txt");

        // convert input to char[][]
        char[][] map = input.Select(line => line.ToCharArray()).ToArray();

        var result = Part1(map);
        Console.WriteLine("Part 1 Result: " + result);
    }

    public static int Part2(char[][] map)
    {
        int rows = map.Length;
        int cols = map[0].Length;
        int squareCount = 0;

        for (int row = 0; row < rows; row++)
        {
            for (int col = 0; col < cols; col++)
            {
                // ignore cells that are not trees
                if (map[row][col] != '#')
                    continue;

                // now go through every combination of rotations to see if a square can be formed
                for (int down = 0; down < rows - row; down++)
                {
                    for (int right = 1; right < cols - col; right++)
                    {
                        // all the other possibilities
                        int aRow = row + down;
                        int aCol = col + right;

                        int bRow = row + right;
                        int bCol = col - down;

                        int cRow = row + down + right;
                        int cCol = col + right - down;

                        // check within bounds
                        if (cRow >= rows || bCol < 0)
                            continue;

                        if (map[aRow][aCol] == '#' &&
                            map[bRow][bCol] == '#' &&
                            map[cRow][cCol] == '#')
                        {
                            squareCount++;
                        }
                    }
                }

            }
        }
        return squareCount;
    }

    [Test]
    public static void TestPart2Example1()
    {
        char[][] map = [
        ['#', '.', '#', '#', '#'],
        ['.', '#', '#', '.', '#'],
        ['#', '#', '.', '#', '#'],
        ['.', '#', '.', '#', '.'],
        ['.', '#', '#', '.', '#']
        ];
        int expected = 5;
        int result = Part2(map);
        Assert.That(result, Is.EqualTo(expected));
    }

    [Test]
    public static void TestPart2Example2()
    {
        char[][] map = [
        ['.', '.', '#', '.', '.', '.', '.'],
        ['.', '.', '.', '.', '#', '.', '.'],
        ['.', '#', '.', '.', '.', '.', '#'],
        ['.', '.', '.', '#', '.', '.', '.'],
        ['#', '.', '.', '.', '.', '#', '.'],
        ['.', '.', '#', '.', '.', '.', '.'],
        ['.', '.', '.', '.', '#', '.', '.']
        ];
        int expected = 6;
        int result = Part2(map);
        Assert.That(result, Is.EqualTo(expected));
    }

    [Test]
    public static void TestPart2Example3()
    {
        char[][] map = [
        ['#', '#', '#', '#', '#', '#', '#'],
        ['#', '#', '#', '#', '#', '#', '#'],
        ['#', '#', '#', '#', '#', '#', '#'],
        ['#', '#', '#', '#', '#', '#', '#'],
        ['#', '#', '#', '#', '#', '#', '#'],
        ['#', '#', '#', '#', '#', '#', '#'],
        ['#', '#', '#', '#', '#', '#', '#']
        ];
        int expected = 196;
        int result = Part2(map);
        Assert.That(result, Is.EqualTo(expected));
    }

    [Test]
    public static void TestPart2WithInput()
    {
        var input = File.ReadAllLines("03/input.txt");
        char[][] map = input.Select(line => line.ToCharArray()).ToArray();
        var result = Part2(map);
        Console.WriteLine("Part 2 Result: " + result);
    }
}
