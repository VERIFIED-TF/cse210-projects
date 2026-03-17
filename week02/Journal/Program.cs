using System;

class Program
{
    static void Main(string[] args)
    {
        // 1. We "create" our tools so we can use them
        Journal theJournal = new Journal();
        PromptGenerator promptGenerator = new PromptGenerator();
        
        string choice = "";

        Console.WriteLine("Welcome to the Journal Program!");

        // 2. This loop keeps the program running until you press '5'
        while (choice != "5")
        {
            Console.WriteLine("\nPlease select one of the following choices:");
            Console.WriteLine("1. Write");
            Console.WriteLine("2. Display");
            Console.WriteLine("3. Load");
            Console.WriteLine("4. Save");
            Console.WriteLine("5. Quit");
            Console.Write("What would you like to do? ");
            
            choice = Console.ReadLine();

            if (choice == "1")
            {
                // WRITE: Get a prompt, get a response, and save it to the journal
                string prompt = promptGenerator.GetRandomPrompt();
                Console.WriteLine($"\n{prompt}");
                Console.Write("> ");
                string response = Console.ReadLine();
                
                Entry newEntry = new Entry();
                newEntry._date = DateTime.Now.ToShortDateString();
                newEntry._promptText = prompt;
                newEntry._entryText = response;

                theJournal.AddEntry(newEntry);
            }
            else if (choice == "2")
            {
                // DISPLAY: Show everything in the cabinet
                theJournal.DisplayAll();
            }
            else if (choice == "3")
            {
                // LOAD: Ask for a filename and read it
                Console.Write("What is the filename? ");
                string fileName = Console.ReadLine();
                theJournal.LoadFromFile(fileName);
            }
            else if (choice == "4")
            {
                // SAVE: Ask for a filename and write to it
                Console.Write("What is the filename? ");
                string fileName = Console.ReadLine();
                theJournal.SaveToFile(fileName);
            }
        }

        Console.WriteLine("Goodbye!");
    }
}