using System;
using System.Collections.Generic; // Required for using Lists
using System.Linq;            // Required for easy Sum, Average, and Max

namespace Exercise4
{
    class Program
    {
        static void Main(string[] args)
        {
            List<int> numbers = new List<int>();
            int userNumber = -1;

            Console.WriteLine("Enter a list of numbers, type 0 when finished.");

            // 1. Collect numbers until user enters 0
            while (userNumber != 0)
            {
                Console.Write("Enter number: ");
                userNumber = int.Parse(Console.ReadLine());

                if (userNumber != 0)
                {
                    numbers.Add(userNumber);
                }
            }

            // --- Core Requirements ---

            // Compute the sum
            int sum = 0;
            foreach (int number in numbers)
            {
                sum += number;
            }
            Console.WriteLine($"The sum is: {sum}");

            // Compute the average
            // Note: We cast sum to double to ensure we get decimal precision
            double average = ((double)sum) / numbers.Count;
            Console.WriteLine($"The average is: {average}");

            // Find the maximum
            int max = numbers[0];
            foreach (int number in numbers)
            {
                if (number > max)
                {
                    max = number;
                }
            }
            Console.WriteLine($"The largest number is: {max}");

            // --- Stretch Challenges ---

            // 1. Find the smallest positive number (closest to zero)
            int minPositive = int.MaxValue; 
            foreach (int number in numbers)
            {
                if (number > 0 && number < minPositive)
                {
                    minPositive = number;
                }
            }
            Console.WriteLine($"The smallest positive number is: {minPositive}");

            // 2. Sort the list and display it
            numbers.Sort();
            Console.WriteLine("The sorted list is:");
            foreach (int number in numbers)
            {
                Console.WriteLine(number);
            }
        }
    }
}