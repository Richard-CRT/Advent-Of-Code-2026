using AdventOfCodeUtilities;
using System.Diagnostics;
using System.Reflection.PortableExecutable;
using System.Security.Cryptography;
using System.Text.RegularExpressions;
using System.Xml.Linq;

List<string> inputList = AoC.GetInputLines();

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

(int x, int y) StringToCoord(string s)
{
    var split = s.Split(',');
    return (int.Parse(split[0]), int.Parse(split[1]));
}

void P1and2()
{
#pragma warning disable 8321
    void printMatrix(Int64[,] A, Int64[] b, string[] c)
    {
        int rows = A.GetLength(0);
        int columns = A.GetLength(1);

        int maxNumDigits = Enumerable.Range(0, rows).Select(i => Enumerable.Range(0, columns).Select(j => A[i, j].ToString().Length).Max()).Max();
        maxNumDigits = Math.Max(maxNumDigits, b.Select(val => val.ToString().Length).Max());
        maxNumDigits = Math.Max(maxNumDigits, c.Select(val => val.ToString().Length).Max());

        for (int j = 0; j < columns; j++)
            Console.Write($"{c[j].ToString().PadLeft(maxNumDigits)} ");
        Console.WriteLine();
        Console.WriteLine(string.Concat(Enumerable.Repeat(new String('-', maxNumDigits + 1), columns)));
        for (int i = 0; i < rows; i++)
        {
            for (int j = 0; j < columns; j++)
            {
                Console.Write($"{A[i, j].ToString().PadLeft(maxNumDigits)} ");
            }
            Console.Write($" | {b[i].ToString().PadLeft(maxNumDigits)}");
            Console.WriteLine();
        }
        Console.WriteLine();
    }
#pragma warning restore 8321

    void swapRow(Int64[,] A, Int64[] b1, Int64[] b2, int i, int j)
    {
        if (i != j)
        {
            int columns = A.GetLength(1);
            for (int col = 0; col < columns; col++)
            {
                (A[i, col], A[j, col]) = (A[j, col], A[i, col]);
            }
            (b1[i], b1[j]) = (b1[j], b1[i]);
            (b2[i], b2[j]) = (b2[j], b2[i]);
        }
    }
    void swapColumn(Int64[,] A, string[] c, int i, int j)
    {
        if (i != j)
        {
            int rows = A.GetLength(0);
            for (int row = 0; row < rows; row++)
            {
                (A[row, i], A[row, j]) = (A[row, j], A[row, i]);
            }
            (c[i], c[j]) = (c[j], c[i]);
        }
    }
    void reduceRow(Int64[,] A, Int64[] b1, Int64[] b2, int j, int i)
    {
        // Subtract multiples from rows to end up with everything to the left of the diagonal = 0
        if (A[i, i] != 0)
        {
            int columns = A.GetLength(1);

            Int64 x = A[i, i];
            Int64 y = -A[j, i];
            Int64 d = (Int64)AoC.GCF(x, y);
            for (int n = 0; n < columns; n++)
                A[j, n] = ((y * A[i, n]) + (x * A[j, n])) / d; // Integer division
            b1[j] = ((y * b1[i]) + (x * b1[j])) / d; // Integer division
            b2[j] = ((y * b2[i]) + (x * b2[j])) / d; // Integer division
        }
    }

    (Int64[,] A, Int64[] b1, Int64[] b2, string[] c) reduce(Int64[,] A, Int64[] b1, Int64[] b2, string[] c)
    {
        int Arows = A.GetLength(0);
        int Acolumns = A.GetLength(1);
        for (int col = 0; col < Acolumns; col++)
        {
            // Swap columns around until there's definitely a non-0 in column col
            //Console.WriteLine($"Swapping columns to ensure there is a non-0 value in column {col}");
            int k = col + 1;
            List<int> rowsWithNon0 = Enumerable.Range(col, Arows - col).Where(i => A[i, col] != 0).ToList();
            while (rowsWithNon0.Count == 0 && k < Acolumns)
            {
                //Console.WriteLine($"Swap... {col} {k}");
                swapColumn(A, c, col, k);
                k++;
                rowsWithNon0 = Enumerable.Range(col, Arows - col).Where(i => A[i, col] != 0).ToList();
            }

            // If there's no column with non-0 values, we're done
            if (rowsWithNon0.Count == 0)
            {
                //Console.WriteLine("No suitable column with non-0 values");
                break;
            }

            // Swap rows so A[col][col] is non-0
            //Console.WriteLine($"Swap rows to put non-0 in A[{col}][{col}]");
            if (col != rowsWithNon0[0])
            {
                //Console.WriteLine($"Swap... {col} {rowsWithNon0[0]}");
                swapRow(A, b1, b2, col, rowsWithNon0[0]);
            }

            Debug.Assert(A[col, col] != 0);

            // Reduce other rows
            for (int row = col + 1; row < Arows; row++)
                reduceRow(A, b1, b2, row, col);
        }

        List<int> rowsWithNotAll0 = Enumerable.Range(0, Arows).Where(row => Enumerable.Range(0, Acolumns).Select(column => A[row, column]).Any(e => e != 0)).ToList();

        // Remove the empty rows
        Int64[,] newA = new Int64[rowsWithNotAll0.Count, Acolumns];
        for (int row = 0; row < rowsWithNotAll0.Count; row++)
            for (int col = 0; col < Acolumns; col++)
                newA[row, col] = A[rowsWithNotAll0[row], col];
        A = newA;
        Arows = A.GetLength(0);
        b1 = rowsWithNotAll0.Select(row => b1[row]).ToArray();
        b2 = rowsWithNotAll0.Select(row => b2[row]).ToArray();

        // Now in Echelon form

        // Back substitution
        for (int row = Arows - 1; row >= 0; row--)
        {
            for (int col = 0; col < row; col++)
            {
                reduceRow(A, b1, b2, col, row);
            }
        }

        return (A, b1, b2, c);
    }

    List<string> AllVariablesList = AllVariables.ToList();

    Dictionary<string, int> VariableToMatrixColumn = new();
    for (int i = 0; i < AllVariablesList.Count; i++)
    {
        VariableToMatrixColumn[AllVariablesList[i]] = i;
    }

    // Ax = b
    // A is the coefficient matrix for the linear equations
    // x is the input vector i.e. variables
    // b is the constants

    // Each line of the input is an equation for the matrix

    // We'll could do this process twice, once for the X values, and once for the Y values, but the same exact swaps will occur
    // Hence bX and bY, to parallelise it

    Int64[,] A = new Int64[inputList.Count, AllVariables.Count];
    Int64[] bX = new Int64[inputList.Count];
    Int64[] bY = new Int64[inputList.Count];
    string[] c = AllVariablesList.ToArray();

    // We'll solve for X coordinates, which gives us the Y equation coefficients too
    for (int row = 0; row < inputList.Count; row++)
    {
        var split = inputList[row].Split(' ');
        if (split[2] == "at")
        {
            (int x, int y) = StringToCoord(split[3]);
            A[row, VariableToMatrixColumn[split[0]]] = 1;
            bX[row] = x;
            bY[row] = y;
        }
        else if (split[2] == "between")
        {
            A[row, VariableToMatrixColumn[split[0]]] = 2;
            A[row, VariableToMatrixColumn[split[3]]] = -1;
            A[row, VariableToMatrixColumn[split[5]]] = -1;
        }
        else
        {
            (int x, int y) = StringToCoord(split[2]);
            A[row, VariableToMatrixColumn[split[0]]] = 1;
            A[row, VariableToMatrixColumn[split[4]]] = -1;
            bX[row] = x;
            bY[row] = y;
        }
    }

    //printMatrix(AX, bX, cX);
    //printMatrix(AY, bY, cY);

    (A, bX, bY, c) = reduce(A, bX, bY, c);

    //printMatrix(AX, bX, cX);
    //printMatrix(AY, bY, cY);

    // Column of the matrix defining multiples of SHOVEL is Array.IndexOf(c, "SHOVEL");
    // In reduced echelon form, this is also the index of the leading/pivot value of SHOVEL on the row
    int indexOfShovel = Array.IndexOf(c, "SHOVEL");
    Console.WriteLine($"{bX[indexOfShovel] / A[indexOfShovel, indexOfShovel]},{bY[indexOfShovel] / A[indexOfShovel, indexOfShovel]}");
    Console.ReadLine();

    int indexOfX = Array.IndexOf(c, "X");
    Console.WriteLine($"{bX[indexOfX] / A[indexOfX, indexOfX]},{bY[indexOfX] / A[indexOfX, indexOfX]}");
    Console.ReadLine();

}

P1and2();

#region Z3
/*
void P1and2()
{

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
*/
#endregion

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
