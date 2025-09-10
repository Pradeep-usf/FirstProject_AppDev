using System;
using System.Linq;

namespace Master
{
    internal static class Program
    {
        static void Main(string[] args)
        {
            // Use command-line args if provided; otherwise prompt.
            string input = args.Length > 0 ? string.Join(" ", args) : Prompt("Enter a sentence: ");

            int letterCount = input.Count(char.IsLetter);

            Console.WriteLine($"Sentence: {input}");
            Console.WriteLine($"Letter count: {letterCount}");
        }

        private static string Prompt(string message)
        {
            Console.Write(message);
            return Console.ReadLine() ?? string.Empty;
        }
    }
}
