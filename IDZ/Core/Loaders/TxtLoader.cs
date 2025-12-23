using System.IO;
using IDZ.Core.FileFormats;

namespace IDZ.Core.Loaders;

public sealed class TxtLoader : IFileLoader
{
    public string LoadText(string path) => File.ReadAllText(path);
}
