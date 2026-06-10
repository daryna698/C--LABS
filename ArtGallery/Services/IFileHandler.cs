namespace ArtGallery.Services
{
    public interface IFileHandler
    {
        void Save(ArtGalleryData data, string filePath);
        ArtGalleryData Load(string filePath);
        string Filter { get; }
    }
}