using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ArtGallery.Models;
using ArtGallery.Services;
using Newtonsoft.Json;
using System.IO;


namespace ArtGallery.Services
{
    public class JsonFileHandler : IFileHandler
    {
        public string Filter => "JSON файл (*.json)|*.json";

        public ArtGalleryData Load(string filePath)
        {
            var json = File.ReadAllText(filePath);
            return JsonConvert.DeserializeObject<ArtGalleryData>(json) ?? new ArtGalleryData();
        }

        public void Save(ArtGalleryData data, string filePath)
        {
            var json = JsonConvert.SerializeObject(data, Formatting.Indented);
            File.WriteAllText(filePath, json);
        }
    }
}
