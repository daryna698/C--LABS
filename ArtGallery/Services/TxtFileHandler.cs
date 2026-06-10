using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ArtGallery.Models;
using ArtGallery.Services;
using System.IO;


namespace ArtGallery.Services
{
    public class TxtFileHandler : IFileHandler
    {
        public string Filter => "Текстовий файл (*.txt)|*.txt";

        public ArtGalleryData Load(string filePath)
        {
            var data = new ArtGalleryData();
            var lines = File.ReadAllLines(filePath);
            foreach (var line in lines)
            {
                var parts = line.Split('|');
                if (parts.Length >= 3)
                {
                    data.Artworks.Add(new Artwork
                    {
                        Title = parts[0],
                        Artist = parts[1],
                        CreationDate = DateTime.Parse(parts[2])
                    });
                }
            }
            return data;
        }

        public void Save(ArtGalleryData data, string filePath)
        {
            var lines = data.Artworks.Select(r => $"{r.Title}|{r.Artist}|{r.CreationDate:yyyy-MM-dd}");
            File.WriteAllLines(filePath, lines);
        }
    }
}
