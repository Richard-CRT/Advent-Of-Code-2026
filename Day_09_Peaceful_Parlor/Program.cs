using AdventOfCodeUtilities;
using System.Diagnostics.Tracing;
using System.Reflection.Metadata.Ecma335;
using System.Text.RegularExpressions;

List<string> inputList = AoC.GetInputLines();

List<List<CellType>> map = inputList.Select(s => s.Select(c => (CellType)c).ToList()).ToList();
int Height = map.Count;
int Width = map[0].Count;

HashSet<(int x, int y)> getTraceFragment(List<List<CellType>> map, (int x, int y) coord)
{
    HashSet<(int x, int y)> traceFragment = new();
    Queue<(int x, int y)> queue = new();
    queue.Enqueue(coord);
    while (queue.Count > 0)
    {
        var head = queue.Dequeue();
        (int x, int y) = head;
        if (map[y][x] != CellType.DamagedTrace && map[y][x] != CellType.Obstruction)
        {
            traceFragment.Add(head);
            List<(int x, int y)> connectedCoords = new();
            switch (map[y][x])
            {
                case CellType.HorizontalTrace:
                    connectedCoords.Add((x - 1, y));
                    connectedCoords.Add((x + 1, y));
                    break;
                case CellType.VerticalTrace:
                    connectedCoords.Add((x, y - 1));
                    connectedCoords.Add((x, y + 1));
                    break;
                case CellType.CornerTraceTL:
                    connectedCoords.Add((x - 1, y));
                    connectedCoords.Add((x, y - 1));
                    break;
                case CellType.CornerTraceTR:
                    connectedCoords.Add((x + 1, y));
                    connectedCoords.Add((x, y - 1));
                    break;
                case CellType.CornerTraceBL:
                    connectedCoords.Add((x - 1, y));
                    connectedCoords.Add((x, y + 1));
                    break;
                case CellType.CornerTraceBR:
                    connectedCoords.Add((x + 1, y));
                    connectedCoords.Add((x, y + 1));
                    break;
            }
            foreach (var connectedCoord in connectedCoords)
            {
                if (!traceFragment.Contains(connectedCoord))
                    queue.Enqueue(connectedCoord);
            }
        }
    }

    return traceFragment;
}

List<HashSet<(int x, int y)>> traceFragments = new();
for (int y = 0; y < Height; y++)
{
    for (int x = 0; x < Width; x++)
    {
        if (map[y][x] != CellType.Obstruction && map[y][x] != CellType.DamagedTrace)
        {
            bool alreadyContains = false;
            foreach (var traceFragment in traceFragments)
            {
                if (traceFragment.Contains((x, y)))
                {
                    alreadyContains = true;
                    break;
                }
            }
            if (!alreadyContains)
            {
                var traceFragment = getTraceFragment(map, (x, y));
                traceFragments.Add(traceFragment);
            }
        }
    }
}

Dictionary<CellType, int> printTimes = new()
{
    { CellType.VerticalTrace, 2 },
    { CellType.HorizontalTrace, 3 },
    { CellType.CornerTraceBR, 5 },
    { CellType.CornerTraceBL, 7 },
    { CellType.CornerTraceTR, 11 },
    { CellType.CornerTraceTL, 13 },
};

Dictionary<CellType, char> CellTypeToReadable = new()
{
    { CellType.DamagedTrace, '?' },
    { CellType.Obstruction, '█' },
    { CellType.VerticalTrace, '│' },
    { CellType.HorizontalTrace, '─' },
    { CellType.CornerTraceBR, '┌' },
    { CellType.CornerTraceBL, '┐' },
    { CellType.CornerTraceTR, '└' },
    { CellType.CornerTraceTL, '┘' },
};

Int64 scoreMap(List<List<CellType>> map)
{
    Int64 result = 0;
    for (int y = 0; y < Height; y++)
    {
        for (int x = 0; x < Width; x++)
        {
            switch (map[y][x])
            {
                case CellType.HorizontalTrace:
                case CellType.VerticalTrace:
                case CellType.CornerTraceTL:
                case CellType.CornerTraceTR:
                case CellType.CornerTraceBR:
                case CellType.CornerTraceBL:
                    result += printTimes[map[y][x]] * (1 + y + (x * 1000));
                    break;
                default: break;
            }
        }
    }
    return result;
}

List<(CellType cellType, HashSet<(int x, int y)>? traceFragment1, HashSet<(int x, int y)>? traceFragment2)> whatCouldThisCellBe(List<List<CellType>> map, int x, int y, List<HashSet<(int x, int y)>> traceFragments)
{
    List<(CellType, HashSet<(int x, int y)>? traceFragment1, HashSet<(int x, int y)>? traceFragment2)> possibleCellTypes = new();

    CellType cellAbove = y - 1 >= 0 ? map[y - 1][x] : CellType.Obstruction;
    CellType cellBelow = y + 1 < Height ? map[y + 1][x] : CellType.Obstruction;
    CellType cellLeft = x - 1 >= 0 ? map[y][x - 1] : CellType.Obstruction;
    CellType cellRight = x + 1 < Width ? map[y][x + 1] : CellType.Obstruction;

    bool leftDamaged = cellLeft == CellType.DamagedTrace;
    bool rightDamaged = cellRight == CellType.DamagedTrace;
    bool aboveDamaged = cellAbove == CellType.DamagedTrace;
    bool belowDamaged = cellBelow == CellType.DamagedTrace;

    bool leftConnection = cellLeft == CellType.HorizontalTrace || cellLeft == CellType.CornerTraceBR || cellLeft == CellType.CornerTraceTR;
    bool rightConnection = cellRight == CellType.HorizontalTrace || cellRight == CellType.CornerTraceBL || cellRight == CellType.CornerTraceTL;
    bool aboveConnection = cellAbove == CellType.VerticalTrace || cellAbove == CellType.CornerTraceBR || cellAbove == CellType.CornerTraceBL;
    bool belowConnection = cellBelow == CellType.VerticalTrace || cellBelow == CellType.CornerTraceTL || cellBelow == CellType.CornerTraceTR;

    HashSet<(int x, int y)>? leftTraceFragment = leftConnection ? traceFragments.First(tF => tF.Contains((x - 1, y))) : null;
    HashSet<(int x, int y)>? rightTraceFragment = rightConnection ? traceFragments.First(tF => tF.Contains((x + 1, y))) : null;
    HashSet<(int x, int y)>? aboveTraceFragment = aboveConnection ? traceFragments.First(tF => tF.Contains((x, y - 1))) : null;
    HashSet<(int x, int y)>? belowTraceFragment = belowConnection ? traceFragments.First(tF => tF.Contains((x, y + 1))) : null;

    int connectionCount = (leftConnection ? 1 : 0) + (rightConnection ? 1 : 0) + (aboveConnection ? 1 : 0) + (belowConnection ? 1 : 0);
    int damagedCount = (leftDamaged ? 1 : 0) + (rightDamaged ? 1 : 0) + (aboveDamaged ? 1 : 0) + (belowDamaged ? 1 : 0);

    if (connectionCount == 2)
    {
        if (leftConnection && rightConnection) possibleCellTypes.Add((CellType.HorizontalTrace, leftTraceFragment, rightTraceFragment));
        else if (aboveConnection && belowConnection) possibleCellTypes.Add((CellType.VerticalTrace, aboveTraceFragment, belowTraceFragment));
        else if (leftConnection & aboveConnection) possibleCellTypes.Add((CellType.CornerTraceTL, leftTraceFragment, aboveTraceFragment));
        else if (aboveConnection & rightConnection) possibleCellTypes.Add((CellType.CornerTraceTR, aboveTraceFragment, rightTraceFragment));
        else if (rightConnection & belowConnection) possibleCellTypes.Add((CellType.CornerTraceBR, rightTraceFragment, belowTraceFragment));
        else if (belowConnection & leftConnection) possibleCellTypes.Add((CellType.CornerTraceBL, belowTraceFragment, leftTraceFragment));
        else throw new InvalidOperationException();
    }
    else if (connectionCount == 1)
    {
        //if (damagedCount == 0)
        //    throw new InvalidOperationException();

        if (leftConnection)
        {
            if (rightDamaged) possibleCellTypes.Add((CellType.HorizontalTrace, leftTraceFragment, null));
            if (aboveDamaged) possibleCellTypes.Add((CellType.CornerTraceTL, leftTraceFragment, null));
            if (belowDamaged) possibleCellTypes.Add((CellType.CornerTraceBL, leftTraceFragment, null));
        }
        else if (rightConnection)
        {
            if (leftDamaged) possibleCellTypes.Add((CellType.HorizontalTrace, rightTraceFragment, null));
            if (aboveDamaged) possibleCellTypes.Add((CellType.CornerTraceTR, rightTraceFragment, null));
            if (belowDamaged) possibleCellTypes.Add((CellType.CornerTraceBR, rightTraceFragment, null));
        }
        else if (aboveConnection)
        {
            if (rightDamaged) possibleCellTypes.Add((CellType.CornerTraceTR, aboveTraceFragment, null));
            if (leftDamaged) possibleCellTypes.Add((CellType.CornerTraceTL, aboveTraceFragment, null));
            if (belowDamaged) possibleCellTypes.Add((CellType.VerticalTrace, aboveTraceFragment, null));
        }
        else if (belowConnection)
        {
            if (rightDamaged) possibleCellTypes.Add((CellType.CornerTraceBR, belowTraceFragment, null));
            if (leftDamaged) possibleCellTypes.Add((CellType.CornerTraceBL, belowTraceFragment, null));
            if (aboveDamaged) possibleCellTypes.Add((CellType.VerticalTrace, belowTraceFragment, null));
        }
        else throw new InvalidOperationException();
    }
    else if (connectionCount == 0)
    {
        // Need 2 look for 2 damaged traces adjacent
        if (leftDamaged && rightDamaged) possibleCellTypes.Add((CellType.HorizontalTrace, null, null));
        if (aboveDamaged && belowDamaged) possibleCellTypes.Add((CellType.VerticalTrace, null, null));
        if (leftDamaged && aboveDamaged) possibleCellTypes.Add((CellType.CornerTraceTL, null, null));
        if (aboveDamaged && rightDamaged) possibleCellTypes.Add((CellType.CornerTraceTR, null, null));
        if (rightDamaged && belowDamaged) possibleCellTypes.Add((CellType.CornerTraceBR, null, null));
        if (belowDamaged && leftDamaged) possibleCellTypes.Add((CellType.CornerTraceBL, null, null));
    }
    else if (connectionCount == 3)
    {
        //throw new InvalidOperationException();
    }
    else if (connectionCount == 4)
    {
        //throw new InvalidOperationException();
    }
    else
    {
        throw new InvalidOperationException();
    }

    return possibleCellTypes;
}

int countDamagedTracesInMap(List<List<CellType>> map)
{
    int traces = 0;
    for (int y = 0; y < Height; y++)
    {
        for (int x = 0; x < Width; x++)
        {
            if (map[y][x] == CellType.DamagedTrace)
                traces++;
        }
    }
    return traces;
}

void printMap(List<List<CellType>> map, int depth = 0, (int x, int y)? head = null)
{
    for (int y = 0; y < Height; y++)
    {
        Console.Write(new string(' ', depth));
        for (int x = 0; x < Width; x++)
        {
            if (head is not null && head.Value.x == x && head.Value.y == y)
                Console.Write("■");
            else
                Console.Write(CellTypeToReadable[map[y][x]]);
        }
        Console.WriteLine();
    }
    Console.WriteLine();
}

(List<List<CellType>> newMap, List<HashSet<(int x, int y)>> newTraceFragments) copyMap(List<List<CellType>> map, List<HashSet<(int x, int y)>> traceFragments)
{
    return (map.Select(l => l.Select(ct => ct).ToList()).ToList(), traceFragments.Select(f => new HashSet<(int x, int y)>(f)).ToList());
}

void addToMap(List<List<CellType>> map, List<HashSet<(int x, int y)>> traceFragments, int x, int y, (CellType cellType, HashSet<(int x, int y)>? traceFragment1, HashSet<(int x, int y)>? traceFragment2) cellType)
{
    // traceFragments might be a copy of the traceFragments that cellType objects used
    // We can't use the cellType objects

    HashSet<(int x, int y)>? newCellTypeTraceFragment1 = cellType.traceFragment1 is null ? null : traceFragments.First(f => f.Contains(cellType.traceFragment1.First()));
    HashSet<(int x, int y)>? newCellTypeTraceFragment2 = cellType.traceFragment2 is null ? null : traceFragments.First(f => f.Contains(cellType.traceFragment2.First()));

    if (newCellTypeTraceFragment1 is null)
    {
        traceFragments.Add(new() { (x, y) });
    }
    else
    {
        newCellTypeTraceFragment1!.Add((x, y));

        if (newCellTypeTraceFragment2 is not null)
        {
            traceFragments.Remove(newCellTypeTraceFragment1!);
            traceFragments.Remove(newCellTypeTraceFragment2!);
            traceFragments.Add(newCellTypeTraceFragment1!.Concat(newCellTypeTraceFragment2!).ToHashSet());
        }
    }
    map[y][x] = cellType.cellType;
}

bool simplifyMap(List<List<CellType>> map, List<HashSet<(int x, int y)>> traceFragments, bool allowLoops)
{
    bool changeMade = true;
    while (changeMade)
    {
        changeMade = false;
        for (int y = 0; y < Height; y++)
        {
            for (int x = 0; x < Width; x++)
            {
                if (map[y][x] == CellType.DamagedTrace)
                {
                    var possibleCellTypes = whatCouldThisCellBe(map, x, y, traceFragments);
                    if (possibleCellTypes.Count == 0)
                    {
                        return false;
                    }

                    if (allowLoops)
                    {
                        if (possibleCellTypes.Count == 1)
                            addToMap(map, traceFragments, x, y, possibleCellTypes[0]);
                    }
                    else
                    {
                        var possibleCellTypesThatDontLoop = possibleCellTypes.Where(t => t.traceFragment1 is null || t.traceFragment1 != t.traceFragment2).ToList();

                        if (possibleCellTypesThatDontLoop.Count == 1)
                            addToMap(map, traceFragments, x, y, possibleCellTypesThatDontLoop[0]);
                        else if (possibleCellTypesThatDontLoop.Count == 0)
                            return false;
                    }

                    if (map[y][x] != CellType.DamagedTrace)
                    {
                        changeMade = true;
                    }
                }
            }
        }
    }
    return true;
}

bool simplifyMap2(List<List<CellType>> map, List<HashSet<(int x, int y)>> traceFragments)
{
    bool changeMade = true;
    while (changeMade)
    {
        changeMade = false;
        for (int y = 0; y < Height; y++)
        {
            for (int x = 0; x < Width; x++)
            {
                if (map[y][x] == CellType.DamagedTrace)
                {
                    var possibleCellTypes = whatCouldThisCellBe(map, x, y, traceFragments);
                    // For each possible cell type, check if choosing that allows us to simplify(1) a loop

                    var resultOfSimplifyingEachPossibleCellType = possibleCellTypes.Select(pCT =>
                    {
                        (List<List<CellType>> newMap, List<HashSet<(int x, int y)>> newTraceFragments) = copyMap(map, traceFragments);
                        addToMap(newMap, newTraceFragments, x, y, pCT);
                        return simplifyMap(newMap, newTraceFragments, false);
                    }).ToList();

                    if (resultOfSimplifyingEachPossibleCellType.Count(r => r) == 1)
                    {
                        Console.WriteLine($"Deduced a damaged trace @ ({x},{y})");
                        addToMap(map, traceFragments, x, y, possibleCellTypes[resultOfSimplifyingEachPossibleCellType.IndexOf(true)]);
                        changeMade = true;
                    }
                }
            }
        }
    }
    return true;
}

void P1()
{
    //printMap(map);
    simplifyMap(map, traceFragments, true);
    //printMap(map);
    Console.WriteLine(scoreMap(map));
    Console.ReadLine();
}

(bool success, List<List<CellType>> map) recurse(List<List<CellType>> map, List<HashSet<(int x, int y)>> traceFragments, int depth = 0)
{
    simplifyMap(map, traceFragments, false);

    // Find the first damaged coord, get the options, try each
    (int x, int y)? coord = null;
    for (int y = 0; coord is null && y < Height; y++)
    {
        for (int x = 0; coord is null && x < Width; x++)
        {
            if (map[y][x] == CellType.DamagedTrace)
            {
                coord = (x, y);
            }
        }
    }
    if (coord is null)
        return (true, map);

    var possibleCellTypes = whatCouldThisCellBe(map, coord.Value.x, coord.Value.y, traceFragments);
    if (possibleCellTypes.Count == 0)
    {
        return (false, map);
    }
    var possibleCellTypesThatDontLoop = possibleCellTypes.Where(t => t.traceFragment1 is null || t.traceFragment1 != t.traceFragment2).ToList();
    if (possibleCellTypesThatDontLoop.Count == 0)
    {
        if (countDamagedTracesInMap(map) == 1)
        {
            addToMap(map, traceFragments, coord.Value.x, coord.Value.y, possibleCellTypes[0]);
            return (true, map);
        }
        else
            return (false, map);
    }
    else
    {
        foreach (var possibleCellType in possibleCellTypesThatDontLoop)
        {
            (var newMap, var newTraceFragments) = copyMap(map, traceFragments);
            addToMap(newMap, newTraceFragments, coord.Value.x, coord.Value.y, possibleCellType);
            (bool success, List<List<CellType>> resultMap) = recurse(newMap, newTraceFragments, depth + 1);
            if (success) return (true, resultMap);
        }
        return (false, map);
    }
}

void P2()
{
    simplifyMap2(map, traceFragments);

    (bool success, List<List<CellType>> resultMap) = recurse(map, traceFragments);
    if (!success)
        throw new InvalidOperationException();
    //printMap(resultMap);
    Console.WriteLine(scoreMap(resultMap));
    Console.ReadLine();

    Console.ReadLine();
}

P1();
P2();

enum CellType
{
    Obstruction = '#',
    DamagedTrace = '.',
    VerticalTrace = '|',
    HorizontalTrace = '-',
    CornerTraceBR = 'F',
    CornerTraceBL = '7',
    CornerTraceTL = 'J',
    CornerTraceTR = 'L'
}
