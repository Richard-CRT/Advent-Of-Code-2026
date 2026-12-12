using AdventOfCodeUtilities;
using System.Text.RegularExpressions;

List<string> inputList = AoC.GetInputLines();
List<string> buttons = inputList[0].Split(' ').Select(s => s[1..^1]).ToList();

HashSet<int> resultsP1 = new();
HashSet<int> resultsP2 = new();
HashSet<int> beenHereP2 = new();
void recurse(int current = 0, int depth = 0)
{
    if (depth == 3)
    {
        resultsP1.Add(current);
    }
    else
    {
        for (int i = 0; i < buttons.Count; i++)
        {
            int newVal;
            string button = buttons[i];
            if (button[0] == '*')
                newVal = current * int.Parse(button[1..]);
            else if (button[0] == '/')
                newVal = current / int.Parse(button[1..]);
            else if (button[0] == 'o')
                newVal = int.Parse(Convert.ToString(current, 8));
            else if (button[0] == 'b')
            {
                string newStr = current.ToString()[..^1];
                if (newStr.Length > 0)
                    newVal = int.Parse(newStr);
                else
                    newVal = 0;
            }
            else if (button.Contains('-'))
            {
                string a = int.Parse(button[0..button.IndexOf('-')]).ToString();
                string b = int.Parse(button[(button.IndexOf('>') + 1)..]).ToString();
                newVal = int.Parse(current.ToString().Replace(a, b));
            }
            else
                newVal = int.Parse(current.ToString() + button);

            recurse(newVal, depth + 1);
        }
    }
}

void P1()
{
    recurse();
    Console.WriteLine(resultsP1.Sum());
    Console.ReadLine();
}

void P2()
{
    Stack<int> stack = new();
    stack.Push(0);
    while (stack.Count > 0)
    {
        int current = stack.Pop();
        if (beenHereP2.Contains(current))
            continue;
        beenHereP2.Add(current);

        if (current.ToString().Length > 4)
            continue;

        resultsP2.Add(current);

        for (int i = 0; i < buttons.Count; i++)
        {
            int newVal;
            string button = buttons[i];
            if (button[0] == '*')
                newVal = current * int.Parse(button[1..]);
            else if (button[0] == '/')
                newVal = current / int.Parse(button[1..]);
            else if (button[0] == 'o')
                newVal = int.Parse(Convert.ToString(current, 8));
            else if (button[0] == 'b')
            {
                string newStr = current.ToString()[..^1];
                if (newStr.Length > 0)
                    newVal = int.Parse(newStr);
                else
                    newVal = 0;
            }
            else if (button.Contains('-'))
            {
                string a = int.Parse(button[0..button.IndexOf('-')]).ToString();
                string b = int.Parse(button[(button.IndexOf('>') + 1)..]).ToString();
                newVal = int.Parse(current.ToString().Replace(a, b));
            }
            else
                newVal = int.Parse(current.ToString() + button);

            stack.Push(newVal);
        }
    }
    Console.WriteLine(resultsP2.Sum());
    Console.ReadLine();
}

P1();
P2();
