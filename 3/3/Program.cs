using System;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
        int[][] testCases = {
            new int[] {30, 15, 40, 1}
        };

        foreach (var test in testCases)
        {
            Console.WriteLine($"Array: [{string.Join(", ", test)}] -> Missing positive: {NotContains(test)}");
        }
    }

    public static int NotContains(int[] array)
    {
        var positives = new List<int>();

        foreach (int num in array)
        {
            if (num > 0)
                positives.Add(num);
        }

        int minPositive = positives[0];
        for (int i = 0; i <= positives.Count - 1; i++)
        {
            if (minPositive > positives[i])
            {
                minPositive = positives[i];
            }
        }
        while (true)
        {
            minPositive++;
            if (!positives.Contains(minPositive))
            {
                break;
            }
        }
        return minPositive;
    }
}
