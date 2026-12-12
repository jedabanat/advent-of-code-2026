namespace AdventOfCode;

public class Day10
{
    public static long Part1(string[] input)
    {
        // the blank lines separate the robot groups, so we have to split those up first
        var regions = new List<List<string>>();
        var region = new List<string>();

        foreach (string line in input)
        {
            if (string.IsNullOrWhiteSpace(line))
            {
                if (region.Count > 0)
                {
                    regions.Add(region);
                    region = [];
                }
            }
            else
                region.Add(line);
        }

        // gah forgot the last region as the file does not end with a blank line
        if (region.Count > 0)
            regions.Add(region);

        var directions = new (int dr, int dc)[]
        {
            (-1, 0), (1, 0), (0, -1), (0, 1)
        };

        // add the robot distances within each region, then multiply the region totals
        long result = 1;

        foreach (var map in regions)
        {
            int rows = map.Count;
            int cols = map[0].Length;
            long total = 0;

            for (int r = 0; r < rows; r++)
            {
                for (int c = 0; c < cols; c++)
                {
                    // find each robot and work out its shortest route to a shelter
                    if (map[r][c] != '@')
                        continue;

                    // each robot has its own isolated area in this input
                    // so we can search them separately without any collisions
                    var pending = new Queue<(int row, int col, int distance)>();
                    var visited = new HashSet<(int row, int col)>();
                    pending.Enqueue((r, c, 0));
                    visited.Add((r, c));
                    int minimum = -1;

                    // the queue checks positions in increasing distance from the robot
                    while (pending.Count > 0)
                    {
                        var (row, col, distance) = pending.Dequeue();

                        // the first shelter reached is the shortest route
                        if (map[row][col] == 'S')
                        {
                            minimum = distance;
                            break;
                        }

                        foreach (var (dr, dc) in directions)
                        {
                            int nr = row + dr;
                            int nc = col + dc;

                            if (nr < 0 || nr >= rows || nc < 0 || nc >= cols)
                                continue;

                            // crystals are blocked, robots can only move along paths or shelters
                            if (map[nr][nc] == '#')
                                continue;

                            // only add a position the first time we reach it
                            if (visited.Add((nr, nc)))
                                pending.Enqueue((nr, nc, distance + 1));
                        }
                    }

                    // one instruction moves one robot, so add this robot's steps to the total
                    total += minimum;
                }
            }

            Console.WriteLine($"region minimum: {total}");
            result = checked(result * total);
        }

        return result;
    }

    [Test]
    [Category("Day10Example")]
    public static void TestPart1WithExample1()
    {
        string[] input =
        {
            "###################",
            "#@#...#@....#@....#",
            "#.#.#.#.###.#.#####",
            "#...#.#.#.#.#.#...#",
            "#.#####.#.#.#.#.#.#",
            "#....S#...#S#...#S#",
            "###################",
        };

        Assert.That(Part1(input), Is.EqualTo(28));
    }

    [Test]
    [Category("Day10Example")]
    public static void TestPart1WithExample2()
    {
        string[] input =
        {
            "#########################",
            "#@..#.#@....#@..#.#@....#",
            "#.###.#.#####.#.#.#####.#",
            "#.....#.#...#.#.#.#.#...#",
            "#####.#.#.###.###.#.#.###",
            "#....S#....S#....S#....S#",
            "#########################",
        };

        Assert.That(Part1(input), Is.EqualTo(36));
    }

    [Test]
    [Category("Day10Example")]
    public static void TestPart1WithExample3()
    {
        string[] input =
        {
            "#########################",
            "#@..#...#@....#.#@......#",
            "#.#.#.#.#.#####.#.#.#####",
            "#.#...#.#.#.....#.#.....#",
            "#.#######.#.###.#.#####.#",
            "#...#...#.#...#.#.#...#.#",
            "#.#.#.###.###.#.#.###.#.#",
            "#.#....S#.....#S#...#..S#",
            "#########################",
        };

        Assert.That(Part1(input), Is.EqualTo(48));
    }

    [Test]
    [Category("Day10Example")]
    public static void TestPart1WithExample()
    {
        var input = File.ReadAllLines("10/example.txt");
        var result = Part1(input);
        Assert.That(result, Is.EqualTo(48384));
    }

    [Test]
    [Category("Day10Example")]
    public static void TestPart1WithInput()
    {
        var input = File.ReadAllLines("10/input.txt");
        var result = Part1(input);
        Console.WriteLine("Part 1 Result: " + result);
    }

    public static long Part2(string[] input)
    {
        // same regions as before, but one broadcast now moves every robot in the group
        var regions = new List<List<string>>();
        var region = new List<string>();
        foreach (string line in input)
        {
            if (string.IsNullOrWhiteSpace(line))
            {
                if (region.Count > 0)
                {
                    regions.Add(region);
                    region = [];
                }
            }
            else
                region.Add(line);
        }

        // gah forgot the last region as the file does not end with a blank line
        if (region.Count > 0)
            regions.Add(region);

        var directions = new (int dr, int dc)[]
        {
            (-1, 0), (1, 0), (0, -1), (0, 1)
        };

        long result = 1;
        foreach (var map in regions)
        {
            // find the starting position of each robot in this region
            var starts = new List<(int r, int c)>();
            for (int r = 0; r < map.Count; r++)
                for (int c = 0; c < map[r].Length; c++)
                    if (map[r][c] == '@') starts.Add((r, c));

            // searching every combination with a normal queue ran out of memory
            // first work out each robot's moves, then use smaller groups to guide the full search
            // moves tells us where each direction leads
            // backwards tells us which positions could have led to the current one
            var moves = new List<int[,]>();
            var backwards = new List<int[][]>();
            var sizes = new List<int>();
            var goals = new List<int>();
            // give each robot part of a ulong so all their positions fit in one number
            // offsets say where each robot starts, masks let us read just its position
            var offsets = new List<int>();
            var masks = new List<ulong>();
            int bitsUsed = 0;
            foreach (var start in starts)
            {
                // number the reachable cells in this robot's area, starting with its position as 0
                var cells = new List<(int r, int c)> { start };
                var numbers = new Dictionary<(int r, int c), int> { [start] = 0 };
                // keep adding reachable cells until we have found the whole area
                for (int p = 0; p < cells.Count; p++)
                {
                    var (r, c) = cells[p];
                    foreach (var (dr, dc) in directions)
                    {
                        int nr = r + dr, nc = c + dc;
                        if (nr < 0 || nr >= map.Count || nc < 0 || nc >= map[nr].Length || map[nr][nc] == '#') continue;
                        if (numbers.TryAdd((nr, nc), cells.Count)) cells.Add((nr, nc));
                    }
                }
                int goal = cells.FindIndex(p => map[p.r][p.c] == 'S');
                // record all four moves from every cell, including staying put when blocked
                var move = new int[cells.Count, 4];
                var reverse = new List<int>[cells.Count * 4];
                for (int p = 0; p < reverse.Length; p++) reverse[p] = new();
                for (int p = 0; p < cells.Count; p++)
                {
                    var (r, c) = cells[p];
                    for (int d = 0; d < 4; d++)
                    {
                        var (dr, dc) = directions[d];
                        // if there is no cell in this direction, the robot stays where it is
                        int next = numbers.TryGetValue((r + dr, c + dc), out int n) ? n : p;
                        move[p, d] = next;
                        // also keep the reverse move so we can search backwards from the shelters
                        reverse[next * 4 + d].Add(p);
                    }
                }
                // only reserve as many bits as this robot needs to store its cell number
                int bits = 1;
                while ((1UL << bits) < (ulong)cells.Count) bits++;
                offsets.Add(bitsUsed);
                masks.Add((1UL << bits) - 1);
                bitsUsed += bits;
                moves.Add(move);
                backwards.Add(reverse.Select(p => p.ToArray()).ToArray());
                sizes.Add(cells.Count);
                goals.Add(goal);
            }
            int robots = starts.Count;
            // combine all the shelter positions into the state we want to reach
            ulong target = 0;
            for (int i = 0; i < robots; i++) target |= (ulong)goals[i] << offsets[i];

            // work out the exact broadcast distances for every group of up to three robots
            // the full group cannot finish sooner than any of these smaller groups
            var patterns = new List<(int a, int b, int c, int sizeB, int sizeC, int[] distances)>();
            var groups = new List<int[]>();
            if (robots >= 3)
            {
                for (int a = 0; a < robots; a++)
                    for (int b = a + 1; b < robots; b++)
                        for (int c = b + 1; c < robots; c++) groups.Add(new[] { a, b, c });
            }
            else if (robots == 2) groups.Add([0, 1]);
            else groups.Add([0]);

            foreach (var group in groups)
            {
                int a = group[0], b = group.Length > 1 ? group[1] : -1, c = group.Length > 2 ? group[2] : -1;
                // missing robots just get one dummy position, so the same loops still work
                int sizeB = b >= 0 ? sizes[b] : 1, sizeC = c >= 0 ? sizes[c] : 1;
                // store each combination of positions as an index in one array
                int count = checked(sizes[a] * sizeB * sizeC);
                var distances = new int[count];
                // -1 means we have not found a way from this combination to the shelters
                Array.Fill(distances, -1);
                // start at the shelters and work backwards through possible broadcasts
                int end = (goals[a] * sizeB + (b >= 0 ? goals[b] : 0)) * sizeC + (c >= 0 ? goals[c] : 0);
                var queue = new int[count];
                int head = 0, tail = 0;
                queue[tail++] = end;
                distances[end] = 0;
                int[] absent = { 0 };
                // use an array as the queue here, since each combination is only added once
                while (head < tail)
                {
                    int state = queue[head++];
                    // split the array index back into the three robot positions
                    int pc = state % sizeC, pb = state / sizeC % sizeB, pa = state / sizeC / sizeB;
                    for (int d = 0; d < 4; d++)
                    {
                        // all robots must have received the same direction
                        // find the previous positions that could produce this combination
                        var prevA = backwards[a][pa * 4 + d];
                        var prevB = b >= 0 ? backwards[b][pb * 4 + d] : absent;
                        var prevC = c >= 0 ? backwards[c][pc * 4 + d] : absent;
                        foreach (int aa in prevA)
                            foreach (int bb in prevB)
                                foreach (int cc in prevC)
                                {
                                    // combine those previous positions back into one array index
                                    int previous = (aa * sizeB + bb) * sizeC + cc;
                                    if (distances[previous] != -1) continue;
                                    distances[previous] = distances[state] + 1;
                                    queue[tail++] = previous;
                                }
                    }
                }
                patterns.Add((a, b, c, sizeB, sizeC, distances));
            }

            // get a lower bound on how many broadcasts this full state still needs
            int Remaining(ulong state)
            {
                int bound = 0;
                foreach (var p in patterns)
                {
                    // read the positions of this smaller group from the packed state
                    int a = (int)((state >> offsets[p.a]) & masks[p.a]);
                    int b = p.b >= 0 ? (int)((state >> offsets[p.b]) & masks[p.b]) : 0;
                    int c = p.c >= 0 ? (int)((state >> offsets[p.c]) & masks[p.c]) : 0;
                    int distance = p.distances[(a * p.sizeB + b) * p.sizeC + c];
                    if (distance < 0) return int.MaxValue;
                    // take the largest distance, not the sum, since one broadcast moves everyone
                    bound = Math.Max(bound, distance);
                }
                return bound;
            }

            // try the state with the fewest steps so far plus the smallest remaining estimate
            // if estimates tie, prefer the one that is closer to finishing
            var pending = new PriorityQueue<(ulong state, int distance), (int estimate, int remaining)>();
            // remember the fewest broadcasts used to reach each state
            // every robot started at its own cell 0, so the initial packed state is also 0
            var visited = new Dictionary<ulong, int> { [0] = 0 };
            int initial = Remaining(0);
            pending.Enqueue((0, 0), (initial, initial));
            int minimum = -1;
            while (pending.Count > 0)
            {
                var (state, distance) = pending.Dequeue();
                // a shorter route to this state may have been queued since this entry was added
                if (visited[state] != distance) continue;
                // all robots are in their shelters at the same time
                if (state == target) { minimum = distance; break; }
                // try each broadcast on the whole group, including robots already in shelters
                for (int d = 0; d < 4; d++)
                {
                    ulong next = 0;
                    for (int i = 0; i < robots; i++)
                    {
                        int position = (int)((state >> offsets[i]) & masks[i]);
                        // put this robot's new position back into its part of the number
                        next |= (ulong)moves[i][position, d] << offsets[i];
                    }
                    int nextDistance = distance + 1;
                    // skip this route if we have already reached the same state in fewer steps
                    if (visited.TryGetValue(next, out int old) && old <= nextDistance) continue;
                    // if even a smaller group cannot finish from here, discard this state
                    int remaining = Remaining(next);
                    if (remaining == int.MaxValue) continue;
                    visited[next] = nextDistance;
                    pending.Enqueue((next, nextDistance), (nextDistance + remaining, remaining));
                }
            }
            Console.WriteLine($"region {regions.IndexOf(map) + 1}: {minimum} broadcasts, {visited.Count:N0} states");
            result = checked(result * minimum);
        }
        return result;
    }

    [Test]
    [Category("Day10Example")]
    public static void TestPart2WithExample1()
    {
        string[] input =
        {
            "###################",
            "#@#...#@....#@....#",
            "#.#.#.#.###.#.#####",
            "#...#.#.#.#.#.#...#",
            "#.#####.#.#.#.#.#.#",
            "#....S#...#S#...#S#",
            "###################",
        };

        Assert.That(Part2(input), Is.EqualTo(21));
    }

    [Test]
    [Category("Day10Example")]
    public static void TestPart2WithExample2()
    {
        string[] input =
        {
            "#########################",
            "#@..#.#@....#@..#.#@....#",
            "#.###.#.#####.#.#.#####.#",
            "#.....#.#...#.#.#.#.#...#",
            "#####.#.#.###.###.#.#.###",
            "#....S#....S#....S#....S#",
            "#########################",
        };

        Assert.That(Part2(input), Is.EqualTo(16));
    }

    [Test]
    [Category("Day10Example")]
    public static void TestPart2WithExample3()
    {
        string[] input =
        {
            "#########################",
            "#@..#...#@....#.#@......#",
            "#.#.#.#.#.#####.#.#.#####",
            "#.#...#.#.#.....#.#.....#",
            "#.#######.#.###.#.#####.#",
            "#...#...#.#...#.#.#...#.#",
            "#.#.#.###.###.#.#.###.#.#",
            "#.#....S#.....#S#...#..S#",
            "#########################",
        };

        Assert.That(Part2(input), Is.EqualTo(34));
    }

    [Test]
    [Category("Day10Example")]
    public static void TestPart2WithInput()
    {
        var input = File.ReadAllLines("10/input.txt");
        var result = Part2(input);
        Console.WriteLine("Part 2 Result: " + result);
    }
}