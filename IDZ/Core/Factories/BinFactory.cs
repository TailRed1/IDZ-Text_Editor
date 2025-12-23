using IDZ.Core.FileFormats;
using IDZ.Core.Loaders;
using IDZ.Core.Savers;

namespace IDZ.Core.Factories
{

    public sealed class BinFactory : IEditorFileFactory
    {
        public IFileLoader CreateLoader() => new BinLoader();
        public IFileSaver CreateSaver() => new BinSaver();
    }
}