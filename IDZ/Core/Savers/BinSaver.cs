using System.IO;
using System.Text;
using IDZ.Core.FileFormats;

namespace IDZ.Core.Savers;

public sealed class BinSaver : IFileSaver
{
    public void SaveText(string path, string text)
    {
        using var fs = new FileStream(path, FileMode.Create, FileAccess.Write);
        using var bw = new BinaryWriter(fs, Encoding.UTF8);
        bw.Write(text ?? "");
    }
}
