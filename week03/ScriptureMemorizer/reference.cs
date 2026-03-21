namespace ScriptureMemorizer
{
    /// <summary>
    /// Represents a scripture reference (e.g., "John 3:16" or "Proverbs 3:5-6")
    /// </summary>
    public class Reference
    {
        private string _book;
        private int _chapter;
        private int _startVerse;
        private int _endVerse;

        // Single verse constructor: "John 3:16"
        public Reference(string book, int chapter, int verse)
        {
            _book = book;
            _chapter = chapter;
            _startVerse = verse;
            _endVerse = verse;
        }

        // Verse range constructor: "Proverbs 3:5-6"
        public Reference(string book, int chapter, int startVerse, int endVerse)
        {
            _book = book;
            _chapter = chapter;
            _startVerse = startVerse;
            _endVerse = endVerse;
        }

        public override string ToString()
        {
            if (_startVerse == _endVerse)
                return $"{_book} {_chapter}:{_startVerse}";
            else
                return $"{_book} {_chapter}:{_startVerse}-{_endVerse}";
        }
    }
}