using System;
using System.IO;
using IDZ.Core.Factories;
using IDZ.Core.FileFormats;

namespace IDZ.Core.FileFormats
{
    public static class FileFactoryResolver
    {
        public static IEditorFileFactory ResolveByPath(string path)
        {
            string ext = Path.GetExtension(path).ToLowerInvariant();

            switch (ext)
            {
                case ".txt": return new TxtFactory();
                case ".html":
                case ".htm": return new HtmlFactory();
                case ".bin": return new BinFactory();
                default: throw new NotSupportedException("Невідомий формат: " + ext);
            }
        }
    }
}
