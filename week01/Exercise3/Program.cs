using System;

namespace Exercise3
{
    class Program
    {
        static void Main(string[] args)
        {
            // Stretch Challenge: Loop to play the entire game again
            string playAgain = "yes";

            while (playAgain.ToLower() == "yes")
            {
                // Core Requirement: Generate a random magic number (1-100)
                Random randomGenerator = new Random();
                int magicNumber = randomGenerator.Next(1, 101);

                int userGuess = -1;
                int guessCount = 0;

                Console.WriteLine("I have picked a magic number between 1 and 100.");

                // Core Requirement: Loop as long as the guess doesn't match
                while (userGuess != magicNumber)
                {
                    Console.Write("What is your guess? ");
                    userGuess = int.Parse(Console.ReadLine());
                    guessCount++;

                    // Core Requirement: Higher/Lower/Success logic
                    if (userGuess < magicNumber)
                    {
                        Console.WriteLine("Higher");
                    }
                    else if (userGuess > magicNumber)
                    {
                        Console.WriteLine("Lower");
                    }
                    else
                    {
                        Console.WriteLine("You guessed it!");
                    }
                }

                // Stretch Challenge: Inform user of the number of guesses
                Console.WriteLine($"It took you {guessCount} guesses.");

                // Stretch Challenge: Ask to play again
                Console.Write("Do you want to play again (yes/no)? ");
                playAgain = Console.ReadLine();
                Console.WriteLine(); // Just for a clean visual break
            }

            Console.WriteLine("Thanks for playing! Goodbye.");
        }
    }
}