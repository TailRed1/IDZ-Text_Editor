using IDZ.Core.FileFormats;
using IDZ.Core.Loaders;
using IDZ.Core.Savers;

namespace IDZ.Core.Factories
{

    public sealed class HtmlFactory : IEditorFileFactory
    {
        public IFileLoader CreateLoader() => new HtmlLoader();
        public IFileSaver CreateSaver() => new HtmlSaver();
    }
}