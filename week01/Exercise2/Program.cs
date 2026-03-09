using System;

namespace Exercise2
{
    class Program
    {
        static void Main(string[] args)
        {
            // Core Requirement 1: Ask for the grade percentage
            Console.Write("What is your grade percentage? ");
            string input = Console.ReadLine();
            int percent = int.Parse(input);

            string letter = "";

            // Core Requirement 3: Determine the letter grade
            if (percent >= 90)
            {
                letter = "A";
            }
            else if (percent >= 80)
            {
                letter = "B";
            }
            else if (percent >= 70)
            {
                letter = "C";
            }
            else if (percent >= 60)
            {
                letter = "D";
            }
            else
            {
                letter = "F";
            }

            // --- Stretch Challenge Logic ---
            string sign = "";
            int lastDigit = percent % 10;

            if (lastDigit >= 7)
            {
                sign = "+";
            }
            else if (lastDigit < 3)
            {
                sign = "-";
            }
            else
            {
                sign = "";
            }

            // Stretch Challenge: Handle exceptional cases (A+, F+, F-)
            if (letter == "A" && sign == "+")
            {
                sign = "";
            }
            
            if (letter == "F")
            {
                sign = "";
            }

            // Final print for the grade (Core Requirement 3 + Stretch)
            Console.WriteLine($"Your grade is: {letter}{sign}");

            // Core Requirement 2: Check if they passed
            if (percent >= 70)
            {
                Console.WriteLine("Congratulations! You passed the course.");
            }
            else
            {
                Console.WriteLine("Don't give up! You'll get it next time.");
            }
        }
    }
}