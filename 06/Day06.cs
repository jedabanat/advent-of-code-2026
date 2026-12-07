namespace AdventOfCode;

public class Day06
{
    private static (int id, int[] connections) ParseInstruction(string instruction)
    {
        var parts = instruction.Split('-');
        var id = int.Parse(parts[0]);
        var connections = parts[1].Split(',').Select(int.Parse).ToArray();

        return (id, connections);    
    }

    public static int Part1(string[] instructions)
    {
        // each line of text contains the id of a light, a dash, and then a comma separated list of other lights it is connected to

        // for example: 7-8 means light 7 is connected to light 8
        // and 6-9,8 means light 6 is connected to lights 9 and 8

        // we need to parse the instructions and build a grid of connections between lights
        // then find the light id that is in the centre of the grid (this may or may not be the one with the most connections??)

        // for this example: 
        // 7-8
        // 6-9,8
        // 1-4,6
        // 5-7,6,2
        // 9-2,4
        // 3-1
        // 8-3

        // the result is 6, because the resulting grid looks like this:
        // 4--9--2
        // |  |  |
        // 1--6--5
        // |  |  |
        // 3--8--7

        // lets begin!

        var connections = new Dictionary<int, List<int>>();
        foreach (var instruction in instructions)
        {
            var (id, connected) = ParseInstruction(instruction);
            if (!connections.ContainsKey(id))
                connections[id] = new List<int>();
            connections[id].AddRange(connected);
            foreach (var c in connected)
            {
                if (!connections.ContainsKey(c))
                    connections[c] = new List<int>();
                connections[c].Add(id);
            }
        }

        // lets figure out the dimensions of the grid? if we are looking for the centre, it means the grid is probably and odd x odd dimensions

        var gridSize = (int)Math.Sqrt(connections.Count);
        Console.WriteLine($"Estimated grid size: {gridSize}x{gridSize}");

        // that means the centre of the grid will be at (gridSize / 2, gridSize / 2)
        var centre = (gridSize / 2, gridSize / 2);

        Console.WriteLine($"Centre of the grid: {centre}");

        // work backwards? lets start removing the corners & edges from the connections list
        while (connections.Count > 1)
        {
            var toRemove = new List<int>();
            toRemove.Clear();

            // okay so corners would have exactly 2 connections
            var corners = connections.Where(kv => kv.Value.Count == 2).Select(kv => kv.Key).ToList();
            // Console.WriteLine($"Corner lights: {string.Join(", ", corners)}");

             // edges would have exactly 3 connections
            var edges = connections.Where(kv => kv.Value.Count == 3).Select(kv => kv.Key).ToList();
            // Console.WriteLine($"Edge lights: {string.Join(", ", edges)}");

            toRemove.AddRange(corners);
            toRemove.AddRange(edges);

            foreach (var id in toRemove)
                connections.Remove(id);

            foreach (var connection in connections.Values)
            {
                connection.RemoveAll(toRemove.Contains);
            }
            // Console.WriteLine($"Removed lights: {string.Join(", ", toRemove)}");
            // Console.WriteLine($"Remaining lights after this iteration: {string.Join(", ", connections.Keys)}");
        }

        Console.WriteLine("Finished removing corners and edges.");
        Console.WriteLine($"Remaining lights: {string.Join(", ", connections.Keys)}");

        return connections.Keys.First();
    }

    [Test]
    [Category("Day06Example")]
    public static void TestPart1WithExample()
    {
        string[] instructions =
        [
            "7-8",
            "6-9,8",
            "1-4,6",
            "5-7,6,2",
            "9-2,4",
            "3-1",
            "8-3"
        ];
        Assert.That(Part1(instructions), Is.EqualTo(6));
    }

    [Test]
    // [Category("Day06Example")]
    public static void TestPart1WithInput()
    {
        var input = File.ReadAllLines("06/input.txt");
        var result = Part1(input);
        Console.WriteLine("Part 1 Result: " + result);
    }

    public static (int, int) Part2(string[] instructions, Dictionary<int, (int row, int col)> anchors, int idToFind)
    {
        // ok so same thing as before, build up the connections between all the lights
        // but this time we need their actual positions, not just the centre
        var connections = new Dictionary<int, HashSet<int>>();

        foreach (var instruction in instructions)
        {
            var (id, neighbours) = ParseInstruction(instruction);

            if (!connections.ContainsKey(id))
                connections[id] = new();

            foreach (int neighbour in neighbours)
            {
                if (!connections.ContainsKey(neighbour))
                    connections[neighbour] = new();

                // connections go both ways, and the hash set takes care of duplicates
                connections[id].Add(neighbour);
                connections[neighbour].Add(id);
            }
        }

        // assuming the lights form a square, this gives us the number of rows and columns
        int gridSize = (int)Math.Sqrt(connections.Count);

        // anchors are id -> position, but the grid needs position -> id
        // copy them over so the known lights are already in place
        var grid = anchors.ToDictionary(anchor => anchor.Value, anchor => anchor.Key);

        // lets try filling in the missing lights around the ones we already know
        // if a position turns out to be wrong, we can undo it and try another one
        bool FillGrid()
        {
            // every light has a position, so we are done
            if (grid.Count == connections.Count)
                return true;

            // flip the grid around so we can look up a light's position by its id
            var placed = grid.ToDictionary(x => x.Value, x => x.Key);

            // start with the missing light that has the most neighbours already on the grid
            // the more neighbours we know, the fewer places it could go
            int next = connections.Keys
                .Where(id => !placed.ContainsKey(id))
                .OrderByDescending(id =>
                    connections[id].Count(placed.ContainsKey))
                .First();

            // get the neighbours of this light that already have positions
            var knownNeighbours = connections[next]
                .Where(placed.ContainsKey)
                .ToList();

            // nothing placed to work from, so we cannot continue with this attempt
            if (knownNeighbours.Count == 0)
                return false;

            // it has to sit next to this neighbour, so try the four spaces around it
            var (row, col) = placed[knownNeighbours[0]];

            var options = new[]
            {
                (row: row - 1, col: col),
                (row: row + 1, col: col),
                (row: row, col: col - 1),
                (row: row, col: col + 1)
            };

            foreach (var position in options)
            {
                // cannot put two lights in the same space!
                if (grid.ContainsKey(position))
                    continue;

                // now check this position against every light we have already placed
                // connected lights must be next to each other, and unconnected ones must not be
                bool fits = placed.All(light =>
                {
                    // one step horizontally or vertically means they are neighbours
                    int distance = Math.Abs(position.row - light.Value.row)
                                + Math.Abs(position.col - light.Value.col);

                    return (distance == 1) == connections[next].Contains(light.Key);
                });

                if (!fits)
                    continue;

                // now work out how tall and wide the grid would be with this position added
                // the anchors are not necessarily near (0, 0), so use the smallest and largest coordinates
                int height = Math.Max(grid.Keys.Max(p => p.row), position.row)
                        - Math.Min(grid.Keys.Min(p => p.row), position.row) + 1;

                int width = Math.Max(grid.Keys.Max(p => p.col), position.col)
                        - Math.Min(grid.Keys.Min(p => p.col), position.col) + 1;

                // this would make the grid too big, so try another position
                if (height > gridSize || width > gridSize)
                    continue;

                // place this light for now, then try filling in the rest
                grid[position] = next;

                if (FillGrid())
                    return true;

                // if that did not work, remove this guess and try the next space
                grid.Remove(position);
            }

            // none of the positions worked, so go back to the previous guess
            return false;
        }

        // and now actually fill the grid, keeping the anchors in their original positions
        FillGrid();
        
        // find the requested light and return its coordinates
        return grid.First(x => x.Value == idToFind).Key;
    }

    [Test]
    [Category("Day06Example")]
    public static void TestPart2WithExample()
    {
        string[] instructions =
        [
            "7-8",
            "6-9,8",
            "1-4,6",
            "5-7,6,2",
            "9-2,4",
            "3-1",
            "8-3"
        ];

        var anchors = new Dictionary<int, (int row, int col)>
        {
            [1] = (11,20),
            [2] = (10,22),
            [3] = (12,20)
        };

        Assert.That(Part2(instructions, anchors, 7), Is.EqualTo((12, 22)));
    }

    [Test]
    [Category("Day06Example")]
    public static void TestPart2WithInput()
    {
        var input = File.ReadAllLines("06/input.txt");
        var anchors = new Dictionary<int, (int row, int col)>
        {
            [1] = (47,30),
            [2] = (29,59),
            [3] = (56,35)
        };
        var result = Part2(input, anchors, 2026);
        Console.WriteLine("Part 2 Result: " + result);
    }
}
