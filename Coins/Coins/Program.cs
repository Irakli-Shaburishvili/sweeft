using System;

class Program
{
    static void Main(string[] args)
    {
        int[] coins = { 50, 20, 10, 5, 1 };

        while (true)
        {
            Console.WriteLine("Enter the number:");
            string input = Console.ReadLine();

            if (input.Trim().ToLower() == "exit") break;

            if (!int.TryParse(input, out int amount) || amount < 0)
            {
                Console.WriteLine("Invalid input! Please enter a non-negative integer.\n");
                continue;
            }

            int totalCoins = 0;
            int remaining = amount;

            foreach (int coin in coins)
            {
                int num = remaining / coin;
                if (num > 0)
                {
                    Console.WriteLine($"  {num}  {coin} tetri");
                    totalCoins += num;
                    remaining %= coin;
                }
            }

            Console.WriteLine($"Total coins needed: {totalCoins}\n");
        }

        Console.WriteLine("Program exited.");
    }
}
