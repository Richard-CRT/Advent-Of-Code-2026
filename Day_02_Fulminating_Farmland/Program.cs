using AdventOfCodeUtilities;
using System.Text.RegularExpressions;

List<string> inputList = AoC.GetInputLines();
string program = inputList[0];
string waypointOrder = "roygbv";

int go(string program)
{
    int distance = 0;
    int locationIndex = 0;
    for (int pc = 0; pc < program.Length; pc++)
    {
        char waypoint = program[pc];
        char currentLocation = waypointOrder[locationIndex];
        if (waypoint == currentLocation)
            distance += 6;
        else
        {
            int newLocationIndex = waypointOrder.IndexOf(waypoint);
            if (newLocationIndex > locationIndex)
                distance += newLocationIndex - locationIndex;
            else
                distance += (waypointOrder.Length - locationIndex) + newLocationIndex;
            locationIndex = newLocationIndex;
        }
    }
    return distance;
}

void P1()
{
    Console.WriteLine(go(program));
    Console.ReadLine();
}

void P2()
{
    // r v b g y o
    string newProgram = new string('r', program.Count(c => c == 'r')) +
        new string('v', program.Count(c => c == 'v')) +
        new string('b', program.Count(c => c == 'b')) +
        new string('g', program.Count(c => c == 'g')) +
        new string('y', program.Count(c => c == 'y')) +
        new string('o', program.Count(c => c == 'o'));
    Console.WriteLine(go(newProgram));
    Console.ReadLine();
}

P1();
P2();
