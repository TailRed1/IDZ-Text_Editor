using System.IO;
using System.Text;
using IDZ.Core.FileFormats;

namespace IDZ.Core.Loaders;

public sealed class BinLoader : IFileLoader
{
    public string LoadText(string path)
    {
        using var fs = new FileStream(path, FileMode.Open, FileAccess.Read);
        using var br = new BinaryReader(fs, Encoding.UTF8);
        return br.ReadString();
    }
}
