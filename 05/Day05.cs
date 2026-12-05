namespace AdventOfCode;

public class Day05
{
    public static int Part1(string[] buttons)
    {
        // ok the screen initially displays the value 0

        // we need to know every number that can be reached with at most 3 button presses

        // the result will be the sum of all reachable numbers with at most 3 button presses

        // if [A] is pressed, [A] is appended to the current value on the screen
        // if [*A] is pressed, the current value on the screen is multiplied by A
        // if [/A] is pressed, the current value on the screen is divided by A
        // if [A->B] is pressed, every occurrence of A in the current value is replaced with B
        // if [oct] is pressed, the current value is converted to octal (Convert.ToString(value, 8)?)
        // if [bksp] is pressed, the last digit of the current value is removed

        // i guess some recursiveness? 

        HashSet<int> reachableNumbers = [];

        void PressButton(int currentValue, int presses)
        {
            if (presses > 3) return;
            reachableNumbers.Add(currentValue);

            foreach (var button in buttons)
            {
                // for a button "[A]"
                if (button.StartsWith("[") && button.EndsWith("]") && int.TryParse(button[1..^1], out int number))
                {
                    // append the number to the current value
                    var newValueStr = currentValue.ToString() + number;
                    var newValue = int.Parse(newValueStr);
                    PressButton(newValue, presses + 1);
                }

                // for a button "[*A]"
                if (button.StartsWith("[*") && button.EndsWith("]") && int.TryParse(button[2..^1], out int multiplier))
                {
                    PressButton(currentValue * multiplier, presses + 1);
                }

                // for a division button "[/A]"
                if (button.StartsWith("[/") && button.EndsWith("]") && int.TryParse(button[2..^1], out int divisor) && divisor != 0)
                {
                    PressButton(currentValue / divisor, presses + 1);
                }

                // for a replacement button "[A->B]"
                if (button.StartsWith("[") && button.Contains("->") && button.EndsWith("]"))
                {
                    var parts = button[1..^1].Split("->");
                    if (parts.Length == 2 && int.TryParse(parts[0], out int from) && int.TryParse(parts[1], out int to))
                    {
                        var newValue = int.Parse(currentValue.ToString().Replace(parts[0], parts[1]));
                        PressButton(newValue, presses + 1);
                    }
                }

                // for an octal conversion button "[oct]"
                if (button == "[oct]")
                {
                    var newValue = Convert.ToInt32(Convert.ToString(currentValue, 8));
                    PressButton(newValue, presses + 1);
                }

                // for a backspace button "[bksp]"
                if (button == "[bksp]")
                {
                    var newValueStr = currentValue.ToString();
                    if (newValueStr.Length > 0)
                    {
                        newValueStr = newValueStr[..^1];
                        var newValue = newValueStr.Length > 0 ? int.Parse(newValueStr) : 0;
                        PressButton(newValue, presses + 1);
                    }
                }
            }
        }

        // and we start with 0 at 0 presses
        PressButton(0, 0);
        return reachableNumbers.Sum();
    }

    [Test]
    public static void TestPart1WithExample()
    {
        string[] buttons = [
            "[9]", "[*9]", "[/2]", "[1->9]", "[oct]", "[bksp]"
        ];

        Assert.That(Part1(buttons), Is.EqualTo(4268));
    }

    [Test]
    public static void TestPart1WithInput()
    {
        string [] buttons = ["[6]", "[*8]", "[9]", "[oct]", "[bksp]", "[*9]", "[/3]", "[0->5]", "[1->9]"];
        var result = Part1(buttons);
        Console.WriteLine("Part 1 Result: " + result);
    }

    public static int Part2(string[] buttons)
    {
        HashSet<int> reachableNumbers = [];
        // need to use a queue so we don't overflow...
        Queue<int> queue = [];

        void AddValue(int value)
        {
            if (value > 9999)
                return;

            if (reachableNumbers.Add(value))    
                queue.Enqueue(value);
        }

        AddValue(0); // again starting with 0 

        while (queue.Count > 0)
        {
            var currentValue = queue.Dequeue();

            foreach (var button in buttons)
            {
                // for a button "[A]"
                if (button.StartsWith("[") && button.EndsWith("]") && int.TryParse(button[1..^1], out int number))
                {
                    // append the number to the current value
                    var newValueStr = currentValue.ToString() + number;
                    var newValue = int.Parse(newValueStr);
                    AddValue(newValue);
                }

                // for a button "[*A]"
                if (button.StartsWith("[*") && button.EndsWith("]") && int.TryParse(button[2..^1], out int multiplier))
                {
                    var newValueStr = (currentValue * multiplier).ToString();
                    AddValue(currentValue * multiplier);
                }

                // for a division button "[/A]"
                if (button.StartsWith("[/") && button.EndsWith("]") && int.TryParse(button[2..^1], out int divisor) && divisor != 0)
                {
                    AddValue(currentValue / divisor);
                }

                // for a replacement button "[A->B]"
                if (button.StartsWith("[") && button.Contains("->") && button.EndsWith("]"))
                {
                    var parts = button[1..^1].Split("->");
                    if (parts.Length == 2 && int.TryParse(parts[0], out int from) && int.TryParse(parts[1], out int to))
                    {
                        var newValue = int.Parse(currentValue.ToString().Replace(parts[0], parts[1]));
                        AddValue(newValue);
                    }
                }

                // for an octal conversion button "[oct]"
                if (button == "[oct]")
                {
                    var newValue = Convert.ToInt32(Convert.ToString(currentValue, 8));
                    AddValue(newValue);
                }

                // for a backspace button "[bksp]"
                if (button == "[bksp]")
                {
                    var newValueStr = currentValue.ToString();
                    if (newValueStr.Length > 0)
                    {
                        newValueStr = newValueStr[..^1];
                        var newValue = newValueStr.Length > 0 ? int.Parse(newValueStr) : 0;
                        AddValue(newValue);
                    }
                }
            }
        }

        return reachableNumbers.Sum();
    }


    [Test]
    public static void TestPart2WithExample()
    {
        string[] buttons = [
            "[9]", "[*9]", "[/2]", "[1->9]", "[oct]", "[bksp]"
        ];

        Assert.That(Part2(buttons), Is.EqualTo(35332647));
    }

    [Test]
    public static void TestPart2WithInput()
    {
        string [] buttons = ["[6]", "[*8]", "[9]", "[oct]", "[bksp]", "[*9]", "[/3]", "[0->5]", "[1->9]"];
        var result = Part2(buttons);
        Console.WriteLine("Part 2 Result: " + result);
    }

}
