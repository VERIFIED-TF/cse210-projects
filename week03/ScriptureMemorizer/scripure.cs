using System;
using System.Collections.Generic;
using System.Linq;

namespace ScriptureMemorizer
{
    /// <summary>
    /// Represents a scripture with its reference and text, managing word-hiding logic.
    /// </summary>
    public class Scripture
    {
        private Reference _reference;
        private List<Word> _words;
        private static readonly Random _rng = new Random();

        public Scripture(Reference reference, string text)
        {
            _reference = reference;
            _words = text.Split(' ', StringSplitOptions.RemoveEmptyEntries)
                         .Select(w => new Word(w))
                         .ToList();
        }

        /// <summary>
        /// True when every word is hidden.
        /// </summary>
        public bool IsCompletelyHidden => _words.All(w => w.IsHidden);

        /// <summary>
        /// Hides <paramref name="count"/> randomly chosen words that are not yet hidden.
        /// Returns the number actually hidden (may be less if few remain).
        /// </summary>
        public int HideRandomWords(int count = 3)
        {
            var visible = _words.Where(w => !w.IsHidden).ToList();
            int toHide = Math.Min(count, visible.Count);

            // Shuffle visible list and take first `toHide`
            for (int i = visible.Count - 1; i > 0; i--)
            {
                int j = _rng.Next(i + 1);
                (visible[i], visible[j]) = (visible[j], visible[i]);
            }

            for (int i = 0; i < toHide; i++)
                visible[i].Hide();

            return toHide;
        }

        /// <summary>
        /// Returns the number of words not yet hidden.
        /// </summary>
        public int VisibleWordCount => _words.Count(w => !w.IsHidden);

        /// <summary>
        /// Total word count in this scripture.
        /// </summary>
        public int TotalWordCount => _words.Count;

        public override string ToString()
        {
            return $"{_reference}\n{string.Join(" ", _words)}";
        }
    }
}