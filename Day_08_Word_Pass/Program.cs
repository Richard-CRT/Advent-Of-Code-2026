using AdventOfCodeUtilities;
using System.Text.RegularExpressions;

List<string> inputList = AoC.GetInputLines();
string seed = inputList[0].Split(' ').Last();
Int64 passwordStart = int.Parse(inputList[1].Split(' ').Last());
int passwordLength = int.Parse(inputList[2].Split(' ').Last());

void P1()
{
    string input = seed;
    for (int n = 1; input.Length < passwordStart + passwordLength; n++)
        input = input + string.Join("", input[(n - 1)..(n - 1 + n)].Reverse());

    Console.WriteLine(input[((int)passwordStart - 1)..((int)passwordStart - 1 + passwordLength)]);
    Console.ReadLine();
}

double triangleNumberToRank(Int64 triangleNumber)
{
    return (Math.Sqrt(8 * triangleNumber + 1) - 1) / 2;
}

Int64 rankToTriangleNumber(Int64 rank)
{
    return ((Int64)rank * ((Int64)rank + (Int64)1)) / (Int64)2;
}

char getPasswordCharacter(Int64 nthChar)
{
    Int64 index = nthChar - 1;
    if (index < seed.Length)
        return seed[(int)index];
    else
    {
        double iterationsToGetToThisCharacter = triangleNumberToRank(nthChar - seed.Length);
        Int64 fullIterationsToGetToThisCharacter = (Int64)Math.Ceiling(iterationsToGetToThisCharacter);
        Int64 lastCharThOfAddition = seed.Length + rankToTriangleNumber(fullIterationsToGetToThisCharacter);
        Int64 diffTh = lastCharThOfAddition - nthChar;
        return getPasswordCharacter(fullIterationsToGetToThisCharacter + diffTh);
    }
}

void P2()
{
    passwordStart += 100000000000000;
    string password = "";
    for (Int64 i = passwordStart; i <= passwordStart + passwordLength - 1; i++)
        password += getPasswordCharacter(i);
    Console.WriteLine(password);

    Console.ReadLine();
}

P1();
P2();
