using System;

namespace Exercise5
{
    class Program
    {
        // The Main function orchestrates the flow of the program
        static void Main(string[] args)
        {
            DisplayWelcome();

            string userName = PromptUserName();
            int userNumber = PromptUserNumber();

            int squaredNumber = SquareNumber(userNumber);

            DisplayResult(userName, squaredNumber);
        }

        // 1. Displays the welcome message
        static void DisplayWelcome()
        {
            Console.WriteLine("Welcome to the Program!");
        }

        // 2. Asks for and returns the user's name
        static string PromptUserName()
        {
            Console.Write("Please enter your name: ");
            string name = Console.ReadLine();
            return name;
        }

        // 3. Asks for and returns the user's favorite number
        static int PromptUserNumber()
        {
            Console.Write("Please enter your favorite number: ");
            int number = int.Parse(Console.ReadLine());
            return number;
        }

        // 4. Accepts an integer and returns that number squared
        static int SquareNumber(int number)
        {
            int square = number * number;
            return square;
        }

        // 5. Accepts the name and squared number and displays them
        static void DisplayResult(string name, int square)
        {
            Console.WriteLine($"{name}, the square of your number is {square}");
        }
    }
}