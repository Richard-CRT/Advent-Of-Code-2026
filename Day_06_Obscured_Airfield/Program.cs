using AdventOfCodeUtilities;
using System.Diagnostics;
using System.Reflection.Metadata.Ecma335;
using System.Text.RegularExpressions;

List<string> inputList = AoC.GetInputLines();
Dictionary<int, List<int>> lightMap = new();
foreach (string line in inputList)
{
    var split = line.Split('-');
    int id = int.Parse(split[0]);
    List<int> others = split[1].Split(',').Select(s => int.Parse(s)).ToList();
    if (lightMap.ContainsKey(id))
        lightMap[id].AddRange(others);
    else
        lightMap[id] = others;
    foreach (int other in others)
    {
        if (lightMap.ContainsKey(other))
            lightMap[other].Add(id);
        else
            lightMap[other] = new List<int>() { id };
    }
}

Dictionary<int, (int dx, int dy)> deltaMap = new();
Dictionary<(int dx, int dy), int> deltaToLightMap = new();

List<int> cornerLights = lightMap.Where(kvp => kvp.Value.Count == 2).Select(kvp => kvp.Key).ToList();

int sideLength = (int)Math.Sqrt(lightMap.Count);

void P1()
{
    int middleLight = 0;
    int middleCoord = (sideLength - 1) / 2;

    List<HashSet<int>> coordsThatCouldBeMiddlePerCorner = new();

    foreach (int cornerLight in cornerLights)
    {
        HashSet<int> visitedNodes = new HashSet<int>();
        HashSet<int> tipNodes = new() { cornerLight };
        for (int i = 0; i < middleCoord * 2; i++)
        {
            HashSet<int> newTipNodes = new();
            foreach (int tipNode in tipNodes)
            {
                visitedNodes.Add(tipNode);
                foreach (int connectedNode in lightMap[tipNode])
                {
                    if (!visitedNodes.Contains(connectedNode) && !tipNodes.Contains(connectedNode))
                    {
                        newTipNodes.Add(connectedNode);
                    }
                }
            }
            tipNodes = newTipNodes;
        }
        coordsThatCouldBeMiddlePerCorner.Add(tipNodes);
    }
    var middleNodeHashSet = coordsThatCouldBeMiddlePerCorner[0].Intersect(coordsThatCouldBeMiddlePerCorner[1]).Intersect(coordsThatCouldBeMiddlePerCorner[2]).Intersect(coordsThatCouldBeMiddlePerCorner[3]).ToHashSet();
    Debug.Assert(middleNodeHashSet.Count() == 1);
    middleLight = middleNodeHashSet.First();
    Console.WriteLine(middleLight);
    Console.ReadLine();
}

void P2()
{
    // Horribly inefficient, logic is duplicated all over the place, but it works! :)

    // Would be way more efficient if I worked out the deltas relative to the middle light (which is why Pt 1 did that, I'm sure)
    // Because then you can simply just flip signs or flip dx and dy when you have figured out if mirrored in X, Y, and/or rotated

    // Pick a corner
    int origin = cornerLights[0];

    // Find a side
    List<int> side = new List<int>();

    int tipNode = origin;
    HashSet<int> visitedNodes = new();
    int step = 0;
    while (step < sideLength)
    {
        deltaMap[tipNode] = (step, 0);
        deltaToLightMap[(step, 0)] = tipNode;
        side.Add(tipNode);
        visitedNodes.Add(tipNode);
        tipNode = lightMap[tipNode].Last(l => lightMap[l].Count <= 3 && !visitedNodes.Contains(l));
        step++;
    }

    // Assign deltas to everything else
    for (int dy = 0; dy < sideLength - 1; dy++)
    {
        for (int dx = 0; dx < sideLength; dx++)
        {
            var foo = lightMap[deltaToLightMap[(dx, dy)]].Where(l => !visitedNodes.Contains(l));
            Debug.Assert(foo.Count() == 1);
            int lightBelow = foo.First();
            visitedNodes.Add(lightBelow);
            deltaToLightMap[(dx, dy + 1)] = lightBelow;
            deltaMap[lightBelow] = (dx, dy + 1);
        }
    }

    //////////////////////////////////////////////////////
    // Example
    //(int x, int y) knownL1 = (11, 20);
    //(int x, int y) knownL2 = (10, 22);
    //(int x, int y) knownL3 = (12, 20);
    //int targetL = 8;
    // Real Input
    (int x, int y) knownL1 = (47, 30);
    (int x, int y) knownL2 = (29, 59);
    (int x, int y) knownL3 = (56, 35);
    int targetL = 2026;
    //////////////////////////////////////////////////////

    (int dx, int dy) knownD_L1_L2 = (knownL2.x - knownL1.x, knownL2.y - knownL1.y);
    (int dx, int dy) knownD_L1_L3 = (knownL3.x - knownL1.x, knownL3.y - knownL1.y);
    (int dx, int dy) knownD_L2_L3 = (knownL3.x - knownL2.x, knownL3.y - knownL2.y);


    (int dx, int dy) measD_L1_L2 = (deltaMap[2].dx - deltaMap[1].dx, deltaMap[2].dy - deltaMap[1].dy);
    (int dx, int dy) measD_L1_L3 = (deltaMap[3].dx - deltaMap[1].dx, deltaMap[3].dy - deltaMap[1].dy);
    (int dx, int dy) measD_L2_L3 = (deltaMap[3].dx - deltaMap[2].dx, deltaMap[3].dy - deltaMap[2].dy);

    bool swap = true;
    if (
        Math.Abs(knownD_L1_L2.dx) == Math.Abs(measD_L1_L2.dx) &&
        Math.Abs(knownD_L1_L3.dx) == Math.Abs(measD_L1_L3.dx) &&
        Math.Abs(knownD_L2_L3.dx) == Math.Abs(measD_L2_L3.dx)
        )
    {
        swap = false;
    }

    bool mirrorX = true;
    bool mirrorY = true;
    if (swap)
    {
        if (knownD_L1_L2.dx == measD_L1_L2.dy &&
            knownD_L1_L3.dx == measD_L1_L3.dy &&
            knownD_L2_L3.dx == measD_L2_L3.dy
            )
        {
            mirrorX = false;
        }

        if (knownD_L1_L2.dy == measD_L1_L2.dx &&
            knownD_L1_L3.dy == measD_L1_L3.dx &&
            knownD_L2_L3.dy == measD_L2_L3.dx
            )
        {
            mirrorY = false;
        }
    }
    else
    {
        if (knownD_L1_L2.dx == measD_L1_L2.dx &&
            knownD_L1_L3.dx == measD_L1_L3.dx &&
            knownD_L2_L3.dx == measD_L2_L3.dx
            )
        {
            mirrorX = false;
        }

        if (knownD_L1_L2.dy == measD_L1_L2.dy &&
            knownD_L1_L3.dy == measD_L1_L3.dy &&
            knownD_L2_L3.dy == measD_L2_L3.dy
            )
        {
            mirrorY = false;
        }
    }

    (int x, int y) originCoord;
    if (!swap)
    {
        int newX;
        if (mirrorX)
            newX = knownL1.x + deltaMap[1].dx;
        else
            newX = knownL1.x - deltaMap[1].dx;

        int newY;
        if (mirrorY)
            newY = knownL1.y + deltaMap[1].dy;
        else
            newY = knownL1.y - deltaMap[1].dy;

        originCoord = (newX, newY);
    }
    else
    {
        int newX;
        if (mirrorX)
            newX = knownL1.x + deltaMap[1].dy;
        else
            newX = knownL1.x - deltaMap[1].dy;

        int newY;
        if (mirrorY)
            newY = knownL1.y + deltaMap[1].dx;
        else
            newY = knownL1.y - deltaMap[1].dx;

        originCoord = (newX, newY);
    }

    (int x, int y) targetCoord;
    if (!swap)
    {
        int newX;
        if (mirrorX)
            newX = originCoord.x - deltaMap[targetL].dx;
        else
            newX = originCoord.x + deltaMap[targetL].dx;

        int newY;
        if (mirrorY)
            newY = originCoord.y - deltaMap[targetL].dy;
        else
            newY = originCoord.y + deltaMap[targetL].dy;

        targetCoord = (newX, newY);
    }
    else
    {
        int newX;
        if (mirrorX)
            newX = originCoord.x - deltaMap[targetL].dy;
        else
            newX = originCoord.x + deltaMap[targetL].dy;

        int newY;
        if (mirrorY)
            newY = originCoord.y - deltaMap[targetL].dx;
        else
            newY = originCoord.y + deltaMap[targetL].dx;

        targetCoord = (newX, newY);
    }

    Console.WriteLine($"{targetCoord.x},{targetCoord.y}");
    Console.ReadLine();
}

P1();
P2();