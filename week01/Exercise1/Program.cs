using System;

namespace Exercise1
{
    class Program
    {
        static void Main(string[] args)
        {
            // Prompt the user for their first name
            Console.Write("What is your first name? ");
            string first = Console.ReadLine();

            // Prompt the user for their last name
            Console.Write("What is your last name? ");
            string last = Console.ReadLine();

            // Display the formatted string precisely
            // We use an empty line first to match the spacing in the example
            Console.WriteLine(); 
            Console.WriteLine($"Your name is {last}, {first} {last}.");
        }
    }
}