using AdventOfCodeUtilities;
using System.Text.RegularExpressions;

List<string> inputList = AoC.GetInputLines();
List<int> inputNumbers = inputList.Select(s => int.Parse(s)).ToList();
Dictionary<int, int> freqByInt = new();

foreach (int i in inputNumbers)
{
    if (freqByInt.ContainsKey(i))
        freqByInt[i]++;
    else
        freqByInt[i] = 1;
}

void P1()
{
    var intsSortedByFreq = freqByInt.OrderByDescending(kVP => kVP.Value).ToList();
    Console.WriteLine(intsSortedByFreq[0].Key * intsSortedByFreq[1].Key * intsSortedByFreq[2].Key);
    Console.ReadLine();
}

void P2()
{
    var intsSortedByFreq = freqByInt.OrderBy(kVP => kVP.Value).ToList();
    Console.WriteLine(intsSortedByFreq[0].Key * intsSortedByFreq[1].Key * intsSortedByFreq[2].Key);
    Console.ReadLine();
}

P1();
P2();
