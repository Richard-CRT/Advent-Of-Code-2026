using AdventOfCodeUtilities;
using System.Security.Cryptography;
using System.Text.RegularExpressions;
using static Node;

List<string> inputList = AoC.GetInputLines();

foreach (string instruction in inputList)
{
    var split = instruction.Split(' ');

    if (split[2] == "at")
    {
        Node.GetNode(split[0]).SetAbsoluteLocation(Node.StringToCoord(split[3]));
    }
    else if (split[2] == "between")
    {
        Node.GetNode(split[0]).SetBetweenNodes(Node.GetNode(split[3]), Node.GetNode(split[5]));
    }
    else
    {
        Node.GetNode(split[0]).SetRelativeLocation(Node.GetNode(split[4]), Node.StringToCoord(split[2]));
    }
}

foreach (Node node in Node.AllNodesDictionary.Values)
{
    if (node.AbsLocation is not null)
        Console.WriteLine($"Already know: {node.Name}");
}
bool changesMade = true;
while (changesMade)
{
    changesMade = false;
    foreach (Node node in Node.AllNodesDictionary.Values)
    {
        if (node.AbsLocation is null)
        {
            if (node.DeduceAbsoluteLocation())
                changesMade = true;
        }
    }
}

// KBH is between NB and CTNSRS
// NB and CTNSRS do not have any rules

// Only other clue involving NB and CTNSRS
// VMWV is between NB and CTNSRS

// We have to equate KBH with VMWV

// After that we have
// BVNJCT is between VMWV and B
// We're also missing this because we only look for things between A & C, we don't figure out that VMWV is at the end of B & C or A & B

void P1()
{
    Node.GetNode("SHOVEL").GetAbsoluteLocation(out var shovelLoc);
    Console.WriteLine($"{shovelLoc.x},{shovelLoc.y}");
    Console.ReadLine();
}

void P2()
{
    bool success = Node.GetNode("VMWV").GetAbsoluteLocation(out var xLoc);
    Console.WriteLine($"{xLoc.x},{xLoc.y}");
    Console.ReadLine();
}

P1();
P2();

public class Node
{
    public static Dictionary<string, Node> AllNodesDictionary = new();
    public static Node GetNode(string name)
    {
        if (AllNodesDictionary.TryGetValue(name, out Node? node))
            return node;
        else
        {
            Node newNode = new(name);
            AllNodesDictionary[name] = newNode;
            return newNode;
        }
    }

    public static (int x, int y) StringToCoord(string s)
    {
        var split = s.Split(',');
        return (int.Parse(split[0]), int.Parse(split[1]));
    }

    public string Name { get; set; }

    public enum LocTypes
    {
        Absolute,
        Relative,
        Between
    }

    public (int x, int y)? AbsLocation = null;

    List<(Node relNode, (int x, int y) relLocation)> RelativeRules = new();

    List<(Node betweenNode1, Node betweenNode2)> BetweenRules = new();

    public Node(string name)
    {
        Name = name;
    }

    public void SetAbsoluteLocation((int x, int y) location)
    {
        AbsLocation = location;
    }

    public void SetRelativeLocation(Node node, (int x, int y) location, bool mirror = true)
    {
        RelativeRules.Add((node, location));
        if (mirror)
            node.SetRelativeLocation(this, (-location.x, -location.y), false);
    }

    public void SetBetweenNodes(Node node1, Node node3)
    {
        BetweenRules.Add((node1, node3));
    }

    public bool DeduceAbsoluteLocation()
    {
        foreach (var relRule in RelativeRules)
        {
            (Node relNode, (int x, int y) relLocation) = relRule;
            if (relNode.AbsLocation is not null)
            {
                SetAbsoluteLocation((relNode.AbsLocation.Value.x + relLocation.x, relNode.AbsLocation.Value.y + relLocation.y));
                Console.WriteLine($"Figured out: {Name}");
                return true;
            }
        }

        foreach (var betweenRule in BetweenRules)
        {
            (Node betweenNode1, Node betweenNode3) = betweenRule;
            if (betweenNode1.AbsLocation is not null && betweenNode3.AbsLocation is not null)
            {
                SetAbsoluteLocation((betweenNode1.AbsLocation.Value.x + (betweenNode3.AbsLocation.Value.x - betweenNode1.AbsLocation.Value.x) / 2,
                    betweenNode1.AbsLocation.Value.y + (betweenNode3.AbsLocation.Value.y - betweenNode1.AbsLocation.Value.y) / 2));
                Console.WriteLine($"Figured out: {Name}");
                return true;
            }
        }

        return false;
    }

    public bool GetAbsoluteLocation(out (int x, int y) location, HashSet<Node>? trail = null)
    {
        if (trail is null)
            trail = new() { this };
        else
        {
            trail = new(trail);
            trail.Add(this);
        }

        if (AbsLocation is not null)
        {
            location = AbsLocation.Value;
            SetAbsoluteLocation(location);
            return true;
        }

        foreach (var relRule in RelativeRules)
        {
            (Node relNode, (int x, int y) relLocation) = relRule;
            if (!trail.Contains(relNode) && relNode.GetAbsoluteLocation(out var relNodeLoc, trail))
            {
                location = (relNodeLoc.x + relLocation.x, relNodeLoc.y + relLocation.y);
                Console.WriteLine($"Figured out: {Name}");
                SetAbsoluteLocation(location);
                return true;
            }
        }

        if (BetweenRules.Count > 0)
        {
            (Node BetweenNode1, Node BetweenNode2) = BetweenRules[0];
            if (BetweenNode1 is not null && BetweenNode2 is not null)
            {
                BetweenNode1.GetAbsoluteLocation(out var betweenNode1Loc);
                BetweenNode2.GetAbsoluteLocation(out var betweenNode2Loc);
                location = (betweenNode1Loc.x + (betweenNode2Loc.x - betweenNode1Loc.x) / 2, betweenNode1Loc.y + (betweenNode2Loc.y - betweenNode1Loc.y) / 2);
                SetAbsoluteLocation(location);
                return true;
            }
        }

        location = (0, 0);
        return false;
    }

    public override string ToString()
    {
        return $"NODE `{Name}`";
    }
}
