using System.IO;
using IDZ.Core.FileFormats;

namespace IDZ.Core.Savers;

public sealed class TxtSaver : IFileSaver
{
    public void SaveText(string path, string text) => File.WriteAllText(path, text ?? "");
}
