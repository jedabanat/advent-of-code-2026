namespace AdventOfCode;

public class Day09
{
    public static long Part1(string[] input)
    {
        // first copy the mainboard into a grid so we can fill in the damaged traces
        int rows = input.Length;
        int cols = input[0].Length;

        char[,] grid = new char[rows, cols];

        for (int r = 0; r < rows; r++)
        {
            for (int c = 0; c < cols; c++)
            {
                grid[r, c] = input[r][c];
            }
        }

        // each trace connects in exactly two directions
        // check which sides of this shape are open
        bool Connects(char shape, string direction)
        {
            return direction switch
            {
                "top" => shape is '|' or 'L' or 'J',
                "bottom" => shape is '|' or 'F' or '7',
                "left" => shape is '-' or '7' or 'J',
                "right" => shape is '-' or 'F' or 'L',
                _ => false
            };
        }

        // a damaged neighbour might connect either way, so it cannot rule out a shape yet
        // but a known neighbour has to agree about whether the two cells connect
        bool Fits(bool connection, char neighbour, string opposite)
        {
            if (neighbour == '.')
                return true;

            return connection == Connects(neighbour, opposite);
        }

        bool changed = true;

        // fixing one trace might tell us what the next one should be
        // keep going until a full pass does not repair anything else
        while (changed)
        {
            changed = false;

            for (int r = 0; r < rows; r++)
            {
                for (int c = 0; c < cols; c++)
                {
                    // we leave obstructions and already known traces alone
                    if (grid[r, c] != '.')
                        continue;

                    // obvs nothing can connect outside the board, just like nothing can connect through #
                    char top = r > 0 ? grid[r - 1, c] : '#';
                    char bottom = r < rows - 1 ? grid[r + 1, c] : '#';
                    char left = c > 0 ? grid[r, c - 1] : '#';
                    char right = c < cols - 1 ? grid[r, c + 1] : '#';

                    var options = new List<char>();

                    // lets try all six shapes and keep the ones that agree with every known neighbour
                    foreach (char shape in "|-F7LJ")
                    {
                        bool fits =
                            Fits(Connects(shape, "top"), top, "bottom") &&
                            Fits(Connects(shape, "bottom"), bottom, "top") &&
                            Fits(Connects(shape, "left"), left, "right") &&
                            Fits(Connects(shape, "right"), right, "left");

                        if (fits)
                            options.Add(shape);
                    }

                    // only one possibility means we can safely fill this one in
                    // leave it damaged if there is still more than one option
                    if (options.Count == 1)
                    {
                        grid[r, c] = options[0];
                        changed = true;
                    }
                }
            }
        }

        Console.WriteLine("partially repaired grid:");

        for (int r = 0; r < rows; r++)
        {
            for (int c = 0; c < cols; c++)
            {
                Console.Write(grid[r, c]);
            }

            Console.WriteLine();
        }

        // add up the time for the known traces, including the ones we just repaired
        long result = 0;

        for (int r = 0; r < rows; r++)
        {
            for (int c = 0; c < cols; c++)
            {
                // obstructions and unresolved dots do not add any printing time
                int time = grid[r, c] switch
                {
                    '|' => 2,
                    '-' => 3,
                    'F' => 5,
                    '7' => 7,
                    'L' => 11,
                    'J' => 13,
                    _ => 0
                };

                // start at 1, then add the row and 1000 times the column
                long positionFactor = 1 + r + 1000 * c;
                result += time * positionFactor;
            }
        }

        return result;
    }

    [Test]
    [Category("Day09Example")]
    public static void TestPart1WithExample()
    {
        string[] input = 
        {
            "F-7",
            "|#|",
            "L-J"
        };
        Assert.That(Part1(input), Is.EqualTo(50104));
    }

    [Test]
    [Category("Day09Example")]
    public static void TestPart1WithExample2()
    {
        string[] input = 
        {
            "...#..",
            "......",
            "F...F.",
            "L..7..",
            "......",
            "...#.."
        };
        Assert.That(Part1(input), Is.EqualTo(290521));
    }

    [Test]
    [Category("Day09Example")]
    public static void TestPart1WithExample3()
    {
        string[] input = 
        {
            "..........",
            ".|.F..|...",
            "..|....-..",
            "...L.F-..J",
            "L...#...-.",
            ".....-...|",
            "..7#L..|..",
            "|.........",
            "..||..-.-.",
            ".........."
        };
        Assert.That(Part1(input), Is.EqualTo(1853455));
    }

    [Test]
    [Category("Day09Example")]
    public static void TestPart1WithInput()
    {
        var input = File.ReadAllLines("09/input.txt");
        var result = Part1(input);
        Console.WriteLine("Part 1 Result: " + result);
    }

    public static long Part2(string[] input)
    {
        // hmm ok so now every trace has to be part of one big closed loop
        // we can make guesses, but need to revert if they cannot lead to that loop
        int rows = input.Length;
        int cols = input[0].Length;
        var grid = new char[rows, cols];
        int totalTraces = 0;

        for (int r = 0; r < rows; r++)
        {
            for (int c = 0; c < cols; c++)
            {
                grid[r, c] = input[r][c];
                // damaged cells still count, since every dot must eventually become a trace
                if (grid[r, c] != '#')
                    totalTraces++;
            }
        }

        // directions are top, bottom, left, right
        // and the opposite tells us which side of the neighbour should connect back
        var directions = new (int dr, int dc, int opposite)[]
        {
            (-1, 0, 1), (1, 0, 0), (0, -1, 3), (0, 1, 2)
        };

        // same shape connections as part 1, but using the direction numbers this time
        bool Connects(char shape, int direction)
        {
            return direction switch
            {
                0 => shape is '|' or 'L' or 'J',
                1 => shape is '|' or 'F' or '7',
                2 => shape is '-' or '7' or 'J',
                3 => shape is '-' or 'F' or 'L',
                _ => false
            };
        }

        // work out which shapes could go here without disagreeing with the surrounding cells
        List<char> GetOptions(char[,] board, int row, int col)
        {
            var options = new List<char>();

            foreach (char shape in "|-F7LJ")
            {
                bool fits = true;

                for (int d = 0; d < directions.Length; d++)
                {
                    int nr = row + directions[d].dr;
                    int nc = col + directions[d].dc;
                    bool connects = Connects(shape, d);

                    // treat the edge of the board as an obstruction again
                    char neighbour = nr < 0 || nr >= rows || nc < 0 || nc >= cols
                        ? '#' : board[nr, nc];

                    // unknown neighbours cannot decide this yet, but known ones have to match
                    if (neighbour != '.' &&
                        connects != Connects(neighbour, directions[d].opposite))
                    {
                        fits = false;
                        break;
                    }
                }

                if (fits)
                    options.Add(shape);
            }

            return options;
        }

        // check the traces we have already placed before trying to fill in anything else
        bool HasInvalidCircuit(char[,] board)
        {
            var visited = new HashSet<(int r, int c)>();

            for (int r = 0; r < rows; r++)
            {
                for (int c = 0; c < cols; c++)
                {
                    // start from each group of connected known traces once
                    if (board[r, c] is '#' or '.' || !visited.Add((r, c)))
                        continue;

                    var pending = new Queue<(int r, int c)>();
                    pending.Enqueue((r, c));
                    int circuitSize = 0;
                    bool closed = true;

                    // follow all the connections in this group and count its tiles
                    while (pending.Count > 0)
                    {
                        var current = pending.Dequeue();
                        circuitSize++;

                        for (int d = 0; d < directions.Length; d++)
                        {
                            if (!Connects(board[current.r, current.c], d))
                                continue;

                            int nr = current.r + directions[d].dr;
                            int nc = current.c + directions[d].dc;

                            // a connection cannot run off the board
                            if (nr < 0 || nr >= rows || nc < 0 || nc >= cols)
                                return true;

                            // a damaged cell means this group is still open and might join other traces
                            if (board[nr, nc] == '.')
                            {
                                closed = false;
                                continue;
                            }

                            // the neighbour must have a connection pointing back to this tile
                            if (!Connects(board[nr, nc], directions[d].opposite))
                                return true;

                            if (visited.Add((nr, nc)))
                                pending.Enqueue((nr, nc));
                        }
                    }

                    // a small closed loop can never join the remaining traces
                    // so this guess is wrong even if all its neighbouring shapes fit
                    if (closed && circuitSize < totalTraces)
                        return true;
                }
            }

            return false;
        }

        // fill in everything we know for certain before trying any guesses
        bool Repair(char[,] board)
        {
            while (true)
            {
                bool changed = false;
                int guessRow = -1;
                int guessCol = -1;
                var guessOptions = new List<char>();

                for (int r = 0; r < rows; r++)
                {
                    for (int c = 0; c < cols; c++)
                    {
                        if (board[r, c] != '.')
                            continue;

                        var options = GetOptions(board, r, c);

                        // no shape fits here, so something in this attempt is wrong
                        if (options.Count == 0)
                            return false;

                        // only one shape works, so place it and keep looking
                        if (options.Count == 1)
                        {
                            board[r, c] = options[0];
                            changed = true;
                        }
                        // if we need to guess later, use the cell with the fewest options
                        else if (guessRow == -1 || options.Count < guessOptions.Count)
                        {
                            guessRow = r;
                            guessCol = c;
                            guessOptions = options;
                        }
                    }
                }

                if (HasInvalidCircuit(board))
                    return false;

                // the new traces might resolve more cells, so go through the board again
                if (changed)
                    continue;

                // no damaged cells left, and the circuit check passed, so keep this board
                if (guessRow == -1)
                {
                    grid = board;
                    return true;
                }

                foreach (char shape in guessOptions)
                {
                    // try this shape on a copy so a failed attempt does not change our current board
                    var attempt = (char[,])board.Clone();
                    attempt[guessRow, guessCol] = shape;

                    if (Repair(attempt))
                        return true;
                }

                // none of these guesses worked, so go back to the previous attempt
                return false;
            }
        }

        // now actually repair the board, starting with the known traces
        Repair(grid);

        // same printing times and position factor as part 1
        long result = 0;

        for (int r = 0; r < rows; r++)
        {
            for (int c = 0; c < cols; c++)
            {
                // obstructions and unresolved dots do not add any printing time
                int time = grid[r, c] switch
                {
                    '|' => 2,
                    '-' => 3,
                    'F' => 5,
                    '7' => 7,
                    'L' => 11,
                    'J' => 13,
                    _ => 0
                };

                // start at 1, then add the row and 1000 times the column
                long positionFactor = 1 + r + 1000 * c;
                result += time * positionFactor;
            }
        }

        return result;
    }

    [Test]
    [Category("Day09Example")]
    public static void TestPart2WithExample()
    {
        string[] input = 
        {
            "...#..",
            "......",
            "F...F.",
            "L..7..",
            "......",
            "...#.."
        };
        Assert.That(Part2(input), Is.EqualTo(662985));
    }


    [Test]
    [Category("Day09Example")]
    public static void TestPart2WithInput()
    {
        var input = File.ReadAllLines("09/input.txt");
        var result = Part2(input);
        Console.WriteLine("Part 2 Result: " + result);
    }
}
