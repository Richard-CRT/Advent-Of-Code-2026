using AdventOfCodeUtilities;
using System.Text.RegularExpressions;

List<string> inputList = AoC.GetInputLines();

List<List<char>> map = inputList.Select(s => s.ToList()).ToList();

void P1()
{
    int result = 0;

    for (int y = 0; y < map.Count; y++)
    {
        for (int x = 0; x < map[y].Count; x++)
        {
            if (map[y][x] == '#')
            {
                // this could be TL
                // project right to find all the trees, and check if matching down and BR corner
                for (int ox = x + 1; ox < map[y].Count; ox++)
                {
                    if (map[y][ox] == '#')
                    {
                        // this could be TR
                        int dist = ox - x;
                        int oy = y + dist;
                        if (oy < map.Count)
                        {
                            if (map[oy][x] == '#' && map[oy][ox] == '#')
                            {
                                // found BL and BR
                                result++;
                            }
                        }
                    }
                }
            }
        }
    }

    Console.WriteLine(result);
    Console.ReadLine();
}

void P2()
{
    int result = 0;

    for (int y = 0; y < map.Count; y++)
    {
        for (int x = 0; x < map[y].Count; x++)
        {
            if (map[y][x] == '#')
            {
                // this could be a corner (tl)
                // need to compare to every tree >x >=y of this one
                for (int oy = y; oy < map.Count; oy++)
                {
                    for (int ox = x + 1; ox < map[oy].Count; ox++)
                    {
                        if (map[oy][ox] == '#')
                        {
                            // this could be another corner (tr)
                            int dx_tr = ox - x;
                            int dy_tr = oy - y;
                            int dx_bl = -dy_tr;
                            int dy_bl = dx_tr;
                            int dx_br = dx_tr + dx_bl;
                            int dy_br = dy_tr + dy_bl;

                            int x_bl = x + dx_bl;
                            int y_bl = y + dy_bl;
                            int x_br = x + dx_br;
                            int y_br = y + dy_br;

                            if (y_bl >= 0 && y_bl < map.Count && x_bl >= 0 && x_bl < map[y_bl].Count &&
                                y_br >= 0 && y_br < map.Count && x_br >= 0 && x_br < map[y_br].Count)
                            {
                                if (map[y_bl][x_bl] == '#' && map[y_br][x_br] == '#')
                                    result++;
                            }
                        }
                    }
                }
            }
        }
    }

    Console.WriteLine(result);
    Console.ReadLine();
}

P1();
P2();
