#nullable enable

using System;
using System.Collections.Generic;
using System.IO;

namespace ScriptureMemorizer
{
    /// <summary>
    /// Loads and manages a library of scriptures from a file or built-in defaults.
    /// Exceed requirement: supports a library of scriptures loaded from a file.
    /// </summary>
    public class ScriptureLibrary
    {
        private List<Scripture> _scriptures = new();
        private static readonly Random _rng = new Random();

        public ScriptureLibrary(string? filePath = null)
        {
            if (filePath != null && File.Exists(filePath))
                LoadFromFile(filePath);
            else
                LoadDefaults();
        }

        /// <summary>
        /// File format (one scripture per line):
        ///   Book Chapter:Verse|Text
        ///   Book Chapter:StartVerse-EndVerse|Text
        /// </summary>
        private void LoadFromFile(string path)
        {
            foreach (var line in File.ReadAllLines(path))
            {
                var trimmed = line.Trim();
                if (string.IsNullOrWhiteSpace(trimmed) || trimmed.StartsWith("#"))
                    continue;

                var parts = trimmed.Split('|', 2);
                if (parts.Length != 2) continue;

                var scripture = ParseScripture(parts[0].Trim(), parts[1].Trim());
                if (scripture != null) _scriptures.Add(scripture);
            }

            if (_scriptures.Count == 0)
                LoadDefaults(); // fallback
        }

        private Scripture? ParseScripture(string refStr, string text)
        {
            try
            {
                // Split "Book Chapter:Verse" or "Book Chapter:Start-End"
                // Book name can have spaces (e.g., "1 Nephi")
                int lastSpace = refStr.LastIndexOf(' ');
                string book = refStr.Substring(0, lastSpace).Trim();
                string chapterVerse = refStr.Substring(lastSpace + 1).Trim();

                var cvParts = chapterVerse.Split(':');
                int chapter = int.Parse(cvParts[0]);
                string versePart = cvParts[1];

                if (versePart.Contains('-'))
                {
                    var vParts = versePart.Split('-');
                    int start = int.Parse(vParts[0]);
                    int end = int.Parse(vParts[1]);
                    return new Scripture(new Reference(book, chapter, start, end), text);
                }
                else
                {
                    int verse = int.Parse(versePart);
                    return new Scripture(new Reference(book, chapter, verse), text);
                }
            }
            catch
            {
                return null;
            }
        }

        private void LoadDefaults()
        {
            _scriptures.AddRange(new[]
            {
                new Scripture(new Reference("John", 3, 16),
                    "For God so loved the world that he gave his only begotten Son, " +
                    "that whosoever believeth in him should not perish, but have everlasting life."),

                new Scripture(new Reference("Proverbs", 3, 5, 6),
                    "Trust in the Lord with all thine heart; and lean not unto thine own understanding. " +
                    "In all thy ways acknowledge him, and he shall direct thy paths."),

                new Scripture(new Reference("Psalm", 23, 1, 3),
                    "The Lord is my shepherd; I shall not want. " +
                    "He maketh me to lie down in green pastures: he leadeth me beside the still waters. " +
                    "He restoreth my soul: he leadeth me in the paths of righteousness for his name's sake."),

                new Scripture(new Reference("Romans", 8, 28),
                    "And we know that all things work together for good to them that love God, " +
                    "to them who are the called according to his purpose."),

                new Scripture(new Reference("Philippians", 4, 13),
                    "I can do all things through Christ which strengtheneth me."),

                new Scripture(new Reference("Joshua", 1, 9),
                    "Have not I commanded thee? Be strong and of a good courage; be not afraid, " +
                    "neither be thou dismayed: for the Lord thy God is with thee whithersoever thou goest."),

                new Scripture(new Reference("Matthew", 5, 3, 5),
                    "Blessed are the poor in spirit: for theirs is the kingdom of heaven. " +
                    "Blessed are they that mourn: for they shall be comforted. " +
                    "Blessed are the meek: for they shall inherit the earth."),
            });
        }

        public Scripture GetRandom()
        {
            return _scriptures[_rng.Next(_scriptures.Count)];
        }

        public int Count => _scriptures.Count;
    }
}