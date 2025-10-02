using System;

class Program
{
    static void Main(string[] args)
    {
        string[] tests = {
            "(()())",
            "())()",
            "()",
            "((()))",
            "(",
            ")",
            ""
        };

        foreach (var test in tests)
        {
            Console.WriteLine($"\"{test}\" -> {IsProperly(test)}");
        }
    }

    public static bool IsProperly(string sequence)
    {
        int balance = 0;

        foreach (char c in sequence)
        {
            if (c == '(')
                balance++;
            else if (c == ')')
                balance--;

            if (balance < 0)
                return false;
        }

        return balance == 0;
    }
}
