using IDZ.Core.FileFormats;
using IDZ.Core.Loaders;
using IDZ.Core.Savers;

namespace IDZ.Core.Factories
{

    public sealed class TxtFactory : IEditorFileFactory
    {
        public IFileLoader CreateLoader() => new TxtLoader();
        public IFileSaver CreateSaver() => new TxtSaver();
    }
}