class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Enter a string to check if it's a palindrome:");
        var userInput = Console.ReadLine();
        if(string.IsNullOrEmpty(userInput))
        {
            Console.WriteLine("Input cannot be empty.");
            return;
        }
        var result = IsPalindrome(userInput);
        Console.WriteLine(result ? "It's a palindrome!" : "It's not a palindrome.");
    }

    static bool IsPalindrome(string text)
    {
        if (text == null) return false;

        int i = 0;
        int j = text.Length - 1;

        while (i < j)
        {
            while (i < j && !char.IsLetterOrDigit(text[i])) i++;
            while (i < j && !char.IsLetterOrDigit(text[j])) j--;

            if (char.ToLowerInvariant(text[i]) != char.ToLowerInvariant(text[j]))
                return false;

            i++;
            j--;
        }

        return true;
    }
}