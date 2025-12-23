using System;
using System.Text.RegularExpressions;

namespace IDZ.Core.Observer
{
    public class NewIntegerObserver : ITextObserver
    {
        private readonly Action<string> _showMessage;
        private static readonly Regex IntRegex = new Regex(@"(?<!\d)[+-]?\d+(?!\d)", RegexOptions.Compiled);

        public NewIntegerObserver(Action<string> showMessage)
        {
            _showMessage = showMessage;
        }

        public void OnTextChanged(TextChangeContext ctx)
        {
            int oldCount = IntRegex.Matches(ctx.OldText ?? "").Count;
            int newCount = IntRegex.Matches(ctx.NewText ?? "").Count;

            if (newCount > oldCount)
            {
                _showMessage("Введено нове ціле число, що виокремлено пробілами/пунктуацією/кінцем рядка.");
            }
        }
    }
}
