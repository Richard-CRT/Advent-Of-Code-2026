using AdventOfCodeUtilities;
using System.Text.RegularExpressions;

List<string> inputList = AoC.GetInputLines();
List<char> possibleInstructions = new List<char>() { 'r', 'o', 'y', 'g', 'b', 'v' };
string longBarcode = string.Join("", inputList);

// Naive Pt 1 solution
//bool checkMatch(string barcode, int[] instructionList)
//{
//    for (int i = 0, j = 0; i < barcode.Length; i++, j = (j + 1) % instructionList.Length)
//    {
//        if (barcode[i] == '?' || barcode[i] == possibleInstructions[instructionList[j]])
//        {

//        }
//        else
//            return false;
//    }
//    Console.WriteLine(barcode + " - " + string.Join("", instructionList.Select(i => possibleInstructions[i])));
//    return true;
//}

int findMinNumInstructions(string barcode)
{
    for (int trialLen = 1; trialLen <= barcode.Length; trialLen++)
    {
        char[] instructionList = new char[trialLen];
        for (int i = 0; i < instructionList.Length; i++)
            instructionList[i] = '?';

        bool valid = true;
        // fill in what we can
        for (int i = 0; i < barcode.Length; i += trialLen)
        {
            for (int j = 0; j < trialLen && i + j < barcode.Length; j++)
            {
                if (barcode[i + j] != '?')
                {
                    if (instructionList[j] == '?')
                        instructionList[j] = barcode[i + j];
                    else
                    {
                        if (instructionList[j] != barcode[i + j])
                        {
                            // invalid
                            valid = false;
                            break;
                        }
                    }
                }
            }
            if (!valid)
                break;
        }
        if (valid)
            return trialLen;
    }
    return -1;
}

void P1()
{
    int result = 0;
    foreach (string barcode in inputList)
    {
        result += findMinNumInstructions(barcode);

        // Naive Pt 1 solution
        //bool match = false;
        //for (int trialLen = 1; trialLen <= barcode.Length; trialLen++)
        //{
        //    //Console.WriteLine(trialLen);
        //    int[] instructionList = new int[trialLen];
        //    int columnIndex = trialLen - 1;
        //    while (columnIndex >= 0)
        //    {
        //        if (checkMatch(barcode, instructionList))
        //        {
        //            result += trialLen;
        //            match = true;
        //            break;
        //        }
        //        if (instructionList[columnIndex] < possibleInstructions.Count - 1)
        //        {
        //            instructionList[columnIndex] = (instructionList[columnIndex] + 1) % possibleInstructions.Count;
        //            for (int i = columnIndex + 1; i < instructionList.Length; i++)
        //                instructionList[i] = 0;
        //            columnIndex = instructionList.Length - 1;
        //        }
        //        else
        //        {
        //            while (columnIndex >=0 && instructionList[columnIndex] == possibleInstructions.Count - 1) columnIndex--;
        //        }
        //    }
        //    if (match) break;
        //}
    }
    Console.WriteLine(result);
    Console.ReadLine();
}

void P2()
{
    Console.WriteLine(findMinNumInstructions(longBarcode));
    Console.ReadLine();
}

P1();
P2();
