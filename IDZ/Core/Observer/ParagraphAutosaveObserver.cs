using System;
using IDZ.Core.FileFormats;

namespace IDZ.Core.Observer
{
    public class ParagraphAutosaveObserver : ITextObserver
    {
        private readonly Func<string> _getPath;
        private readonly Func<IEditorFileFactory> _getFactory;
        private readonly Func<string> _getText;
        private readonly Action<string> _show;

        public ParagraphAutosaveObserver(
            Func<string> getPath,
            Func<IEditorFileFactory> getFactory,
            Func<string> getText,
            Action<string> show)
        {
            _getPath = getPath;
            _getFactory = getFactory;
            _getText = getText;
            _show = show;
        }

        public void OnTextChanged(TextChangeContext ctx)
        {
            int oldCount = CountParagraphs(ctx.OldText);
            int newCount = CountParagraphs(ctx.NewText);

            if (newCount > oldCount)
            {
                var saver = _getFactory().CreateSaver();
                saver.SaveText(_getPath(), _getText());
                _show("Дані у файлі оновлено.");
            }
        }

        private int CountParagraphs(string s)
        {
            return (s ?? "").Split(new[] { "\r\n" }, StringSplitOptions.None).Length - 1;
        }
    }
}
