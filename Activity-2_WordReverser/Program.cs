// See https://aka.ms/new-console-template for more information
using System;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("==========================");
        Console.WriteLine("      WORD REVERSER       ");
        Console.WriteLine("==========================\n");

        string answer = "yes";

        while (answer == "yes" || answer == "y")
        {
            Console.Write("Enter a word or sentence: ");
            string input = Console.ReadLine();

            // Convert the string to a character array and reverse it
            char[] letters = input.ToCharArray();
            Array.Reverse(letters);
            string reversed = new string(letters);

            // Count the number of words
            int wordCount = input.Split(' ').Length; // added word count

            Console.WriteLine("Reversed: " + reversed);
            Console.WriteLine("Reversed (UPPERCASE): " + reversed.ToUpper()); // added uppercase
            Console.WriteLine("Character count: " + input.Length); //added character count
            Console.WriteLine("Word count: " + wordCount); // added word count display
            Console.WriteLine();

            Console.Write("Try another one? (yes/no): ");
            answer = Console.ReadLine().ToLower();
            Console.WriteLine();
        }

        Console.WriteLine("Thanks, Goodbye! :)");
    }
}
