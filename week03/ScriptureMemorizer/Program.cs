/*
 * Scripture Memorizer Program
 * ===========================
 * Meets all core requirements:
 *   - Stores scripture with Reference (book, chapter, verse/range) and text
 *   - Supports single verse and verse range references via overloaded constructors
 *   - Clears the console and displays scripture, prompts Enter/quit
 *   - Hides a few random VISIBLE words each round (stretch: only unhidden words)
 *   - Ends when all words hidden or user types "quit"
 *
 * Exceeds requirements with creativity:
 *   1. Scripture Library  – holds 7+ built-in scriptures and picks one at random
 *                           each session, so repeated use is varied and engaging.
 *   2. File loading       – if a "scriptures.txt" file is present beside the exe,
 *                           the library loads its entries (format: "Ref|Text" per line).
 *   3. Progress display   – a live progress bar + word-count shows how many words
 *                           remain, giving the user a concrete goal to beat.
 *   4. Smart word hiding  – only visible (not-yet-hidden) words are selected,
 *                           ensuring every press hides genuinely new words.
 *   5. Adaptive hiding    – hides 3 words normally, but only 1 at a time for the
 *                           last few words so the challenge ramps up gently.
 *   6. Nice UI            – coloured header/footer, centred reference, clear layout.
 */

#nullable enable

using System;
using ScriptureMemorizer;

class Program
{
    static void Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.Title = "Scripture Memorizer";

        // Load library (from file if available, otherwise built-in defaults)
        string filePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "scriptures.txt");
        var library = new ScriptureLibrary(File.Exists(filePath) ? filePath : null);

        bool keepPlaying = true;

        while (keepPlaying)
        {
            Scripture scripture = library.GetRandom();
            RunSession(scripture);

            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.Write("  Play again with a new scripture? (Enter / quit): ");
            Console.ResetColor();
            string? again = Console.ReadLine()?.Trim().ToLower();
            keepPlaying = again != "quit";
        }

        Console.Clear();
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine("\n  Well done! Keep up the memorization practice.\n");
        Console.ResetColor();
    }

    static void RunSession(Scripture scripture)
    {
        while (true)
        {
            DisplayScripture(scripture);

            if (scripture.IsCompletelyHidden)
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("\n  ✓ All words hidden — great memorization work!");
                Console.ResetColor();
                break;
            }

            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.Write("\n  Press Enter to hide more words, or type 'quit' to stop: ");
            Console.ResetColor();

            string? input = Console.ReadLine()?.Trim().ToLower();

            if (input == "quit")
                break;

            // Adaptive hiding: slow down near the end
            int wordsToHide = scripture.VisibleWordCount <= 5 ? 1 : 3;
            scripture.HideRandomWords(wordsToHide);
        }
    }

    static void DisplayScripture(Scripture scripture)
    {
        Console.Clear();
        PrintHeader();
        Console.WriteLine();

        // Word count / progress bar
        int total = scripture.TotalWordCount;
        int visible = scripture.VisibleWordCount;
        int hidden = total - visible;
        PrintProgress(hidden, total);

        Console.WriteLine();
        Console.WriteLine();

        // Scripture text (word-wrapped at ~70 chars)
        string display = scripture.ToString();
        var lines = display.Split('\n');

        // First line = reference — centre it
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine("  " + lines[0]);
        Console.ResetColor();
        Console.WriteLine();

        // Remaining lines = text
        string text = string.Join(" ", lines[1..]);
        foreach (var wrapped in WordWrap(text, 72))
        {
            Console.WriteLine("  " + wrapped);
        }

        Console.WriteLine();
        PrintDivider();
    }

    static void PrintHeader()
    {
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine("╔══════════════════════════════════════╗");
        Console.WriteLine("║       S C R I P T U R E             ║");
        Console.WriteLine("║         M E M O R I Z E R           ║");
        Console.WriteLine("╚══════════════════════════════════════╝");
        Console.ResetColor();
    }

    static void PrintDivider()
    {
        Console.ForegroundColor = ConsoleColor.DarkGray;
        Console.WriteLine("  " + new string('─', 68));
        Console.ResetColor();
    }

    static void PrintProgress(int hidden, int total)
    {
        int barWidth = 40;
        int filled = total > 0 ? (int)((double)hidden / total * barWidth) : 0;
        string bar = new string('█', filled) + new string('░', barWidth - filled);
        int pct = total > 0 ? (int)((double)hidden / total * 100) : 0;

        Console.ForegroundColor = ConsoleColor.DarkGray;
        Console.Write("  Progress: [");
        Console.ForegroundColor = pct < 50 ? ConsoleColor.Green
                                : pct < 85 ? ConsoleColor.Yellow
                                           : ConsoleColor.Red;
        Console.Write(bar);
        Console.ForegroundColor = ConsoleColor.DarkGray;
        Console.Write($"] {pct,3}%  ({hidden}/{total} words hidden)");
        Console.ResetColor();
    }

    /// <summary>Simple word-wrap helper.</summary>
    static IEnumerable<string> WordWrap(string text, int maxWidth)
    {
        var words = text.Split(' ');
        var line = new System.Text.StringBuilder();

        foreach (var word in words)
        {
            if (line.Length + word.Length + 1 > maxWidth && line.Length > 0)
            {
                yield return line.ToString();
                line.Clear();
            }
            if (line.Length > 0) line.Append(' ');
            line.Append(word);
        }

        if (line.Length > 0)
            yield return line.ToString();
    }
}