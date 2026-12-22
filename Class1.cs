using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        int[] numbers = { 6, 4, 2, 3, 4, 5 };
        int target = 10;

        Array.Sort(numbers); // { 2, 3, 4, 4, 5, 6 }
        FindCombinations(numbers, target, 0, new List<int>());
    }

    static void FindCombinations(int[] numbers, int remaining, int start, List<int> current)
    {
        if (remaining == 0)
        {
            Console.WriteLine("[" + string.Join(", ", current) + "]");
            return;
        }

        for (int i = start; i < numbers.Length; i++)
        {
            // Skip duplicate values at the same level
            if (i > start && numbers[i] == numbers[i - 1]) continue;

            // Array is sorted, so later numbers are too big as well
            if (numbers[i] > remaining) break;

            current.Add(numbers[i]);
            FindCombinations(numbers, remaining - numbers[i], i + 1, current);
            current.RemoveAt(current.Count - 1); // backtrack
        }
    }
}