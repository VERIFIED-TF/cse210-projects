namespace ScriptureMemorizer
{
    /// <summary>
    /// Represents a single word in a scripture. Tracks whether the word is hidden
    /// and can render itself as either its text or underscores.
    /// </summary>
    public class Word
    {
        private string _text;
        private bool _isHidden;

        public Word(string text)
        {
            _text = text;
            _isHidden = false;
        }

        public bool IsHidden => _isHidden;

        public void Hide()
        {
            _isHidden = true;
        }

        /// <summary>
        /// Returns underscores matching the word's length if hidden, or the original text.
        /// Punctuation (.,!?;:) is stripped before counting letters.
        /// </summary>
        public override string ToString()
        {
            if (!_isHidden)
                return _text;

            // Strip trailing punctuation for underscore count, then re-attach
            string punctuation = "";
            string core = _text;

            if (core.Length > 0 && ".,!?;:\"'".Contains(core[^1]))
            {
                punctuation = core[^1].ToString();
                core = core[..^1];
            }

            return new string('_', core.Length) + punctuation;
        }
    }
}