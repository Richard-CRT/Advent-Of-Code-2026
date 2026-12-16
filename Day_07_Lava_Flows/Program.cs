using AdventOfCodeUtilities;
using Microsoft.Z3;
using System.Reflection.PortableExecutable;
using System.Security.Cryptography;
using System.Text.RegularExpressions;
using System.Xml.Linq;

List<string> inputList = AoC.GetInputLines();

(int x, int y) StringToCoord(string s)
{
    var split = s.Split(',');
    return (int.Parse(split[0]), int.Parse(split[1]));
}

void P1and2()
{
    HashSet<string> AllVariables = new();

    foreach (string instruction in inputList)
    {
        var split = instruction.Split(' ');

        if (split[2] == "at")
        {
            AllVariables.Add(split[0]);
        }
        else if (split[2] == "between")
        {
            AllVariables.Add(split[0]);
            AllVariables.Add(split[3]);
            AllVariables.Add(split[5]);
        }
        else
        {
            AllVariables.Add(split[0]);
            AllVariables.Add(split[4]);
        }
    }

    using (var z3Context = new Microsoft.Z3.Context())
    {
        var z3AllXVariables = AllVariables.ToDictionary(s => s, s => z3Context.MkRealConst(s + "_x"));
        var z3AllYVariables = AllVariables.ToDictionary(s => s, s => z3Context.MkRealConst(s + "_y"));
        var z3Solver = z3Context.MkSolver();

        foreach (string instruction in inputList)
        {
            var split = instruction.Split(' ');

            Expr z3XExpr;
            Expr z3XTarget;

            Expr z3YExpr;
            Expr z3YTarget;

            if (split[2] == "at")
            {
                (int x, int y) = StringToCoord(split[3]);
                z3XExpr = z3AllXVariables[split[0]];
                z3XTarget = z3Context.MkInt(x);
                z3YExpr = z3AllYVariables[split[0]];
                z3YTarget = z3Context.MkInt(y);
                //Console.WriteLine($"{split[0]} = {split[3]}");
            }
            else if (split[2] == "between")
            {
                z3XExpr = z3Context.MkMul(new List<ArithExpr>() { z3Context.MkInt(2), z3AllXVariables[split[0]] });
                z3XTarget = z3Context.MkAdd(new List<ArithExpr>() { z3AllXVariables[split[3]], z3AllXVariables[split[5]] });
                z3YExpr = z3Context.MkMul(new List<ArithExpr>() { z3Context.MkInt(2), z3AllYVariables[split[0]] });
                z3YTarget = z3Context.MkAdd(new List<ArithExpr>() { z3AllYVariables[split[3]], z3AllYVariables[split[5]] });
                //Console.WriteLine($"2{split[0]} = {split[3]} + {split[5]}");
            }
            else
            {
                (int x, int y) = StringToCoord(split[2]);
                z3XExpr = z3AllXVariables[split[0]];
                z3XTarget = z3Context.MkAdd(new List<ArithExpr>() { z3AllXVariables[split[4]], z3Context.MkInt(x) });
                z3YExpr = z3AllYVariables[split[0]];
                z3YTarget = z3Context.MkAdd(new List<ArithExpr>() { z3AllYVariables[split[4]], z3Context.MkInt(y) });
                //Console.WriteLine($"{split[0]} = {split[4]} + {split[2]}");
            }
            z3Solver.Add(z3Context.MkEq(z3XExpr, z3XTarget));
            z3Solver.Add(z3Context.MkEq(z3YExpr, z3YTarget));
        }

        var success = z3Solver.Check();

        Console.WriteLine((RatNum)z3Solver.Model.Eval(z3AllXVariables["SHOVEL"])+","+ (RatNum)z3Solver.Model.Eval(z3AllYVariables["SHOVEL"]));
        Console.ReadLine();
        Console.WriteLine((RatNum)z3Solver.Model.Eval(z3AllXVariables["X"])+","+ (RatNum)z3Solver.Model.Eval(z3AllYVariables["X"]));
        Console.ReadLine();
        // Extract the values from the check call
        //result = z3AllVariables.Sum(z3Var => ((IntNum)z3Solver.Model.Eval(z3Var)).Int);
    }
}
P1and2();

#region Naive P1
/*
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

P1();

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
*/
#endregion Naive P1
