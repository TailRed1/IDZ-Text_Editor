namespace IDZ.Core.FileFormats;

public interface IEditorFileFactory
{
    IFileLoader CreateLoader();
    IFileSaver CreateSaver();
}
