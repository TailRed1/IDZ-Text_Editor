using System;
using System.Windows.Forms;
using IDZ.Core.FileFormats;
using IDZ.Core.Observer;

namespace IDZ
{
    public partial class Form1 : Form
    {
        private string _currentPath = "";                 // без nullable
        private IEditorFileFactory? _currentFactory = null; // C# 8.0: допускает значение null
        private string _lastText = "";
        private readonly TextSubject _subject = new TextSubject();

        public Form1()
        {
            InitializeComponent();

            // Підписка на події тексту (Observer)
            _subject.Subscribe(new ParagraphAutosaveObserver(
                getPath: () => _currentPath,
                getFactory: () => _currentFactory ?? throw new InvalidOperationException("Фабрика не инициализирована"),
                getText: () => txtEditor.Text,
                show: msg => MessageBox.Show(msg)
            ));

            // Якщо хочеш повідомлення про абзац - залишай, якщо ні - прибери
            _subject.Subscribe(new NewParagraphObserver(msg => MessageBox.Show(msg)));

            // Твоя умова варіанту: нове ціле число
            _subject.Subscribe(new NewIntegerObserver(msg => MessageBox.Show(msg)));

            // щоб _lastText був стартовим
            _lastText = txtEditor.Text;
            txtEditor.TextChanged += txtEditor_TextChanged;
        }

        private void btnOpen_Click(object sender, EventArgs e)
        {
            using (var ofd = new OpenFileDialog())
            {
                ofd.Filter = "Supported|*.txt;*.html;*.htm;*.bin|TXT|*.txt|HTML|*.html;*.htm|BIN|*.bin";

                if (ofd.ShowDialog() != DialogResult.OK)
                    return;

                _currentPath = ofd.FileName;
                _currentFactory = FileFactoryResolver.ResolveByPath(_currentPath);

                var loader = _currentFactory.CreateLoader();
                txtEditor.Text = loader.LoadText(_currentPath);

                _lastText = txtEditor.Text;
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(_currentPath))
            {
                using (var sfd = new SaveFileDialog())
                {
                    sfd.Filter = "TXT|*.txt|HTML|*.html|BIN|*.bin";
                    if (sfd.ShowDialog() != DialogResult.OK)
                        return;

                    _currentPath = sfd.FileName;
                    _currentFactory = FileFactoryResolver.ResolveByPath(_currentPath);
                }
            }

            var saver = _currentFactory.CreateSaver();
            saver.SaveText(_currentPath, txtEditor.Text);

            MessageBox.Show("Дані у файлі оновлено.");
        }

        // Добавьте этот метод в класс Form1
        private void btnSaveAs_Click(object sender, EventArgs e)
        {
            // Реалізація збереження файлу "Зберегти як"
            using (var saveFileDialog = new SaveFileDialog())
            {
                saveFileDialog.Filter = "Текстові файли (*.txt)|*.txt|Усі файли (*.*)|*.*";
                if (saveFileDialog.ShowDialog() == DialogResult.OK)
                {
                    System.IO.File.WriteAllText(saveFileDialog.FileName, txtEditor.Text);
                    _currentPath = saveFileDialog.FileName;
                    lblStatus.Text = $"Файл збережено: {_currentPath}";
                }
            }
        }

#nullable enable
        private void txtEditor_TextChanged(object? sender, EventArgs e)
        {
            // ВАЖНО: создаєм контекст через конструктор (2 аргумента)
            var ctx = new TextChangeContext(_lastText, txtEditor.Text);

            _subject.Notify(ctx);

            _lastText = txtEditor.Text;
        }
    }
}
