using System;
using System.Collections.Generic;


class program1
{
    static void Main(string[] args)
    {
        int[] numbers = { 6, 4, 2, 3, 4, 5,3,2 };
        Array.Sort(numbers);
        int Target = 10;
        FindCombinations(numbers, Target,0,new List<int>());
    }

    static void FindCombinations(int[] numbers,int remaining, int start , List<int> Current)
    {
        if (remaining == 0)
        {
            Console.WriteLine("["+string.Join(",", Current)+"]");
            return ;
        }
        
        for(int i = start; i < numbers.Length; i++)
        {
            if (i > start && numbers[i] == numbers[i - 1]) continue;
            
            if (remaining < numbers[i]) break;
            Current.Add(numbers[i]);
            FindCombinations(numbers, remaining - numbers[i], i + 1, Current);
           // Current.RemoveAt(Current.Count - 1);

        }


    }
}