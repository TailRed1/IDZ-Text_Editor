using System;

namespace IDZ.Core.Observer
{
    public class NewParagraphObserver : ITextObserver
    {
        private readonly Action<string> _showMessage;

        public NewParagraphObserver(Action<string> showMessage)
        {
            _showMessage = showMessage;
        }

        public void OnTextChanged(TextChangeContext ctx)
        {
            int oldCount = CountParagraphs(ctx.OldText);
            int newCount = CountParagraphs(ctx.NewText);

            if (newCount > oldCount)
                _showMessage("Введено новий абзац.");
        }

        private static int CountParagraphs(string s)
        {
            s = s ?? "";
            return s.Split(new[] { "\r\n" }, StringSplitOptions.None).Length - 1;
        }
    }
}
