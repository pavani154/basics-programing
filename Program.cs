using System;

class Program
{
    static void Main()
    {
        int t;
        string input;

        Console.WriteLine("Enter number of test cases:");

        while (true)
        {
            input = Console.ReadLine();

            if (input == null)
            {
                Console.WriteLine("No input received. Exiting...");
                return;
            }

            if (int.TryParse(input.Trim(), out t) && t >= 0)
            {
                break;
            }

            Console.WriteLine("Invalid input. Please enter a valid non-negative integer:");
        }

        for (int i = 0; i < t; i++)
        {
            Console.WriteLine($"Enter string {i + 1}:");
            string s = Console.ReadLine() ?? "";

            Console.WriteLine(IsPalindrome(s) ? "true" : "false");
        }
    }

    static bool IsPalindrome(string str)
    {
        if (string.IsNullOrEmpty(str))
            return true;

        str = str.ToLower();

        int left = 0;
        int right = str.Length - 1;

        while (left < right)
        {
            if (str[left] != str[right])
                return false;

            left++;
            right--;
        }

        return true;
    }
}