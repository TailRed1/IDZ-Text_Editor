namespace IDZ.Core.Observer
{
    public class TextChangeContext
    {
        public string OldText { get; private set; }
        public string NewText { get; private set; }

        public TextChangeContext(string oldText, string newText)
        {
            OldText = oldText ?? "";
            NewText = newText ?? "";
        }
    }
}
