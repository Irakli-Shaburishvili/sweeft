using System;

class Program
{
    static void Main(string[] args)
    {
        int[] testCases = { 1, 2, 3, 4, 9, 20 };

        foreach (var n in testCases)
        {
            Console.WriteLine($"Stairs: {n} -> Ways to climb: {CountWays(n)}");
        }
    }

    public static int CountWays(int n)
    {
        if (n <= 0) return 0;
        if (n == 1) return 1;
        if (n == 2) return 2;

        int prev1 = 1; 
        int prev2 = 2; 
        int current = 0;

        for (int i = 3; i <= n; i++)
        {
            current = prev1 + prev2;
            prev1 = prev2;
            prev2 = current;
        }

        return current;
    }
}
