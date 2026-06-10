using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ArtGallery.Models;
using ArtGallery.Services;
using System.IO;
using System.Xml.Serialization;


namespace ArtGallery.Services
{
    public class XmlFileHandler : IFileHandler
    {
        public string Filter => "XML файл (*.xml)|*.xml";

        public ArtGalleryData Load(string filePath)
        {
            var serializer = new XmlSerializer(typeof(ArtGalleryData));
            using (var reader = new StreamReader(filePath))
            {
                return (ArtGalleryData)serializer.Deserialize(reader) ?? new ArtGalleryData();
            }
        }

        public void Save(ArtGalleryData data, string filePath)
        {
            var serializer = new XmlSerializer(typeof(ArtGalleryData));
            using (var writer = new StreamWriter(filePath))
            {
                serializer.Serialize(writer, data);
            }
        }
    }
}
