namespace AdventOfCode;

public class Day12
{
    private static readonly (int row, int col)[] directions =
    [
        (-1, 0), (1, 0), (0, -1), (0, 1)
    ];

    public static long Part1(string[] input, int expansions = 8)
    {
        // first lets separate the recursive and mundane maps for each room
        var lines = input.Where(line => !string.IsNullOrWhiteSpace(line)).ToArray();
        var rooms = new Dictionary<char, (string[] recursive, string[] mundane)>();

        for (int index = 0; index < lines.Length;)
        {
            char name = lines[index].Split('"')[1][0];
            index++;

            int size = lines[index].Length;
            var recursive = new string[size];
            var mundane = new string[size];

            for (int row = 0; row < size; row++)
                recursive[row] = lines[index++];

            for (int row = 0; row < size; row++)
                mundane[row] = lines[index++];

            rooms[name] = (recursive, mundane);
        }

        // the full map is way!! too big to build
        // instead, keep the shortest distances between each room's four doorways
        // 0 = top, 1 = bottom, 2 = left, 3 = right
        var distances = new Dictionary<char, long[,]>();

        foreach (var (name, room) in rooms)
        {
            distances[name] = GetMundaneDistances(room.mundane);
        }

        // we already start with a recursive deployment of T
        // so even with 0 expansions, we need to combine its mundane rooms once
        for (int expansion = 0; expansion <= expansions; expansion++)
        {
            var nextDistances = new Dictionary<char, long[,]>();

            foreach (var (name, room) in rooms)
            {
                nextDistances[name] = GetRecursiveDistances(room.recursive, distances);
            }

            distances = nextDistances;
            Console.WriteLine($"after {expansion} recursive expansions: {distances['T'][2, 3]} steps");
        }

        // go from the left doorway to the right doorway of T
        long result = distances['T'][2, 3];

        return result;
    }

    private static long[,] GetMundaneDistances(string[] map)
    {
        int size = map.Length;
        int middle = size / 2;
        var connections = new List<(int next, long distance)>[size * size];

        for (int index = 0; index < connections.Length; index++)
            connections[index] = new();

        for (int row = 0; row < size; row++)
        {
            for (int col = 0; col < size; col++)
            {
                if (map[row][col] == '#')
                    continue;

                int current = row * size + col;

                foreach (var (down, right) in directions)
                {
                    int nextRow = row + down;
                    int nextCol = col + right;

                    if (nextRow < 0 || nextRow >= size || nextCol < 0 || nextCol >= size)
                        continue;

                    if (map[nextRow][nextCol] == '#')
                        continue;

                    connections[current].Add((nextRow * size + nextCol, 1));
                }
            }
        }

        int[] doors =
        [
            middle,                         // top
            (size - 1) * size + middle,     // bottom
            middle * size,                  // left
            middle * size + size - 1        // right
        ];

        return GetDistances(connections, doors);
    }

    private static long[,] GetRecursiveDistances(string[] map, Dictionary<char, long[,]> distances)
    {
        int size = map.Length;
        int middle = size / 2;

        // each cell is now a whole room, so give it four doorway positions
        var connections = new List<(int next, long distance)>[size * size * 4];

        for (int index = 0; index < connections.Length; index++)
            connections[index] = new();

        for (int row = 0; row < size; row++)
        {
            for (int col = 0; col < size; col++)
            {
                int current = (row * size + col) * 4;
                var roomDistances = distances[map[row][col]];

                // travelling inside this room costs the distance we worked out earlier
                for (int from = 0; from < 4; from++)
                {
                    for (int to = 0; to < 4; to++)
                    {
                        if (from == to || roomDistances[from, to] == long.MaxValue)
                            continue;

                        connections[current + from].Add((current + to, roomDistances[from, to]));
                    }
                }

                // stepping across a doorway into the next room costs 1 step
                if (row + 1 < size)
                {
                    int below = ((row + 1) * size + col) * 4;
                    connections[current + 1].Add((below, 1));
                    connections[below].Add((current + 1, 1));
                }

                if (col + 1 < size)
                {
                    int right = (row * size + col + 1) * 4;
                    connections[current + 3].Add((right + 2, 1));
                    connections[right + 2].Add((current + 3, 1));
                }
            }
        }

        int[] doors =
        [
            middle * 4,                             // top
            ((size - 1) * size + middle) * 4 + 1,   // bottom
            middle * size * 4 + 2,                  // left
            (middle * size + size - 1) * 4 + 3      // right
        ];

        // expanded rooms also have openings along their outer edges
        // in this schematic, the non-middle openings all lead to dead ends
        // check that before treating the whole room as just four doorways
        var outsideDoors = new HashSet<int>();

        for (int index = 0; index < size; index++)
        {
            outsideDoors.Add(index * 4);
            outsideDoors.Add(((size - 1) * size + index) * 4 + 1);
            outsideDoors.Add(index * size * 4 + 2);
            outsideDoors.Add((index * size + size - 1) * 4 + 3);
        }

        var visited = new HashSet<int>();

        foreach (int start in outsideDoors)
        {
            if (!visited.Add(start))
                continue;

            Queue<int> queue = [];
            queue.Enqueue(start);
            int outsideCount = 0;
            bool hasExtraDoor = false;

            while (queue.Count > 0)
            {
                int current = queue.Dequeue();

                if (outsideDoors.Contains(current))
                {
                    outsideCount++;
                    if (!doors.Contains(current))
                        hasExtraDoor = true;
                }

                foreach (var (next, distance) in connections[current])
                {
                    if (visited.Add(next))
                        queue.Enqueue(next);
                }
            }
        }

        return GetDistances(connections, doors);
    }

    private static long[,] GetDistances(List<(int next, long distance)>[] connections, int[] doors)
    {
        var result = new long[4, 4];

        for (int from = 0; from < 4; from++)
        {
            var distances = new long[connections.Length];
            Array.Fill(distances, long.MaxValue);

            // room crossings have different distances, so check the shortest route first
            var queue = new PriorityQueue<int, long>();
            distances[doors[from]] = 0;
            queue.Enqueue(doors[from], 0);

            while (queue.TryDequeue(out int current, out long distance))
            {
                if (distance != distances[current])
                    continue;

                foreach (var (next, steps) in connections[current])
                {
                    long nextDistance = checked(distance + steps);

                    if (nextDistance >= distances[next])
                        continue;

                    distances[next] = nextDistance;
                    queue.Enqueue(next, nextDistance);
                }
            }

            for (int to = 0; to < 4; to++)
                result[from, to] = distances[doors[to]];
        }

        return result;
    }

    [TestCase(0, 40L)]
    [TestCase(8, 19472200L)]
    [Category("Day12Example")]
    public static void TestPart1WithExample(int expansions, long expected)
    {
        var example = File.ReadAllLines("12/example.txt");
        var result = Part1(example, expansions);
        Assert.That(result, Is.EqualTo(expected));
    }

    [Test]
    // [Category("Day12Example")]
    public static void TestPart1WithInput()
    {
        var input = File.ReadAllLines("12/input.txt");
        var result = Part1(input);
        Console.WriteLine("Part 1 Result: " + result);
    }
}
