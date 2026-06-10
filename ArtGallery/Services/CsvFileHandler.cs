using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ArtGallery.Models;
using ArtGallery.Services;
using CsvHelper;
using System.Globalization;
using System.IO;
using System.Linq;


namespace ArtGallery.Services
{
    public class CsvFileHandler : IFileHandler
    {
        public string Filter => "CSV файл (*.csv)|*.csv";

        public ArtGalleryData Load(string filePath)
        {
            using (var reader = new StreamReader(filePath))
            using (var csv = new CsvReader(reader, CultureInfo.InvariantCulture))
            {
                var records = csv.GetRecords<Artwork>().ToList();
                return new ArtGalleryData { Artworks = records };
            }
        }

        public void Save(ArtGalleryData data, string filePath)
        {
            using (var writer = new StreamWriter(filePath))
            using (var csv = new CsvWriter(writer, CultureInfo.InvariantCulture))
            {
                csv.WriteRecords(data.Artworks);
            }
        }
    }
}
