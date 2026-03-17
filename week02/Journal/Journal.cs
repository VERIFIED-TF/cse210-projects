using System;
using System.Collections.Generic;
using System.IO; 

public class Journal
{
    // This is the "Drawer" that holds all the papers (Entries)
    public List<Entry> _entries = new List<Entry>();

    // This adds a new paper to the drawer
    public void AddEntry(Entry newEntry)
    {
        _entries.Add(newEntry);
    }

    // This takes out every paper and asks it to "Display" itself
    public void DisplayAll()
    {
        foreach (Entry entry in _entries)
        {
            entry.Display();
        }
    }

    // This writes the list to a physical file on your computer
    public void SaveToFile(string file)
    {
        using (StreamWriter outputFile = new StreamWriter(file))
        {
            foreach (Entry entry in _entries)
            {
                outputFile.WriteLine($"{entry._date}|{entry._promptText}|{entry._entryText}");
            }
        }
    }

    // This reads a file and turns each line back into a "paper" (Entry)
    public void LoadFromFile(string file)
    {
        _entries.Clear(); // Clear current entries before loading new ones
        string[] lines = System.IO.File.ReadAllLines(file);

        foreach (string line in lines)
        {
            string[] parts = line.Split("|");

            Entry newEntry = new Entry();
            newEntry._date = parts[0];
            newEntry._promptText = parts[1];
            newEntry._entryText = parts[2];

            _entries.Add(newEntry);
        }
    }
}