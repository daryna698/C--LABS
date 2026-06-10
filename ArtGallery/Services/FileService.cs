using ArtGallery.Models;
using ArtGallery.Repositories;
using CsvHelper;
using Newtonsoft.Json;
using OfficeOpenXml;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Xml.Serialization;

namespace ArtGallery.Services
{
    public class FileService
    {
        public FileService()
        {
        }

        // --- JSON Operations ---
        public void SaveArtworksToJson(string filePath)
        {
            var data = ArtworkRepository.GetAll();
            var json = JsonConvert.SerializeObject(data, Formatting.Indented);
            File.WriteAllText(filePath, json);
        }
        public void LoadArtworksFromJson(string filePath)
        {
            var json = File.ReadAllText(filePath);
            var data = JsonConvert.DeserializeObject<List<Artwork>>(json);
            ArtworkRepository.ReplaceAll(data);
        }

        // --- CSV Operations ---
        public void SaveArtworksToCsv(string filePath)
        {
            using (var writer = new StreamWriter(filePath))
            using (var csv = new CsvWriter(writer, CultureInfo.InvariantCulture))
            {
                csv.WriteRecords(ArtworkRepository.GetAll());
            }
        }
        public void LoadArtworksFromCsv(string filePath)
        {
            using (var reader = new StreamReader(filePath))
            using (var csv = new CsvReader(reader, CultureInfo.InvariantCulture))
            {
                var data = new List<Artwork>(csv.GetRecords<Artwork>());
                ArtworkRepository.ReplaceAll(data);
            }
        }

        // --- XML Operations ---
        public void SaveArtworksToXml(string filePath)
        {
            var serializer = new XmlSerializer(typeof(List<Artwork>));
            using (var writer = new StreamWriter(filePath))
            {
                serializer.Serialize(writer, ArtworkRepository.GetAll());
            }
        }
        public void LoadArtworksFromXml(string filePath)
        {
            var serializer = new XmlSerializer(typeof(List<Artwork>));
            using (var reader = new StreamReader(filePath))
            {
                var data = (List<Artwork>)serializer.Deserialize(reader);
                ArtworkRepository.ReplaceAll(data);
            }
        }

        // --- TXT Operations ---
        public void SaveArtworksToTxt(string filePath)
        {
            var content = new StringBuilder();
            foreach (var art in ArtworkRepository.GetAll())
            {
                content.AppendLine("--- Artwork ---");
                content.AppendLine($"Title: {art.Title}");
                content.AppendLine($"Artist: {art.Artist}");
                content.AppendLine($"CreationDate: {art.CreationDate:yyyy-MM-dd}");
                content.AppendLine($"Description: {art.Description}");
                content.AppendLine($"ImagePath: {art.ImagePath}");
                content.AppendLine("-----------------");
            }
            File.WriteAllText(filePath, content.ToString());
        }
        public void LoadArtworksFromTxt(string filePath)
        {
            var artworks = new List<Artwork>();
            var fileContent = File.ReadAllText(filePath);
            var artworkBlocks = fileContent.Split(new[] { "--- Artwork ---" }, StringSplitOptions.RemoveEmptyEntries);

            foreach (var block in artworkBlocks)
            {
                var art = new Artwork();
                var lines = block.Trim().Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);
                foreach (var line in lines.Where(l => l != "-----------------"))
                {
                    var parts = line.Split(new[] { ':' }, 2);
                    if (parts.Length != 2) continue;
                    var key = parts[0].Trim();
                    var value = parts[1].Trim();
                    switch (key)
                    {
                        case "Title": art.Title = value; break;
                        case "Artist": art.Artist = value; break;
                        case "Description": art.Description = value; break;
                        case "ImagePath": art.ImagePath = value; break;
                        case "CreationDate": art.CreationDate = DateTime.ParseExact(value, "yyyy-MM-dd", CultureInfo.InvariantCulture); break;
                    }
                }
                artworks.Add(art);
            }
            ArtworkRepository.ReplaceAll(artworks);
        }

        // --- XLSX Operations ---
        public void SaveArtworksToXlsx(string filePath)
        {
            using (var package = new ExcelPackage(new FileInfo(filePath)))
            {
                var existingWorksheet = package.Workbook.Worksheets.FirstOrDefault(ws => ws.Name == "Artworks");
                if (existingWorksheet != null) package.Workbook.Worksheets.Delete(existingWorksheet);
                var worksheet = package.Workbook.Worksheets.Add("Artworks");
                worksheet.Cells.LoadFromCollection(ArtworkRepository.GetAll(), true);
                package.Save();
            }
        }
        public void LoadArtworksFromXlsx(string filePath)
        {
            var artworks = new List<Artwork>();
            using (var package = new ExcelPackage(new FileInfo(filePath)))
            {
                var worksheet = package.Workbook.Worksheets.FirstOrDefault();
                if (worksheet == null || worksheet.Dimension == null)
                {
                    ArtworkRepository.ReplaceAll(artworks);
                    return;
                }
                for (int row = 2; row <= worksheet.Dimension.End.Row; row++)
                {
                    try
                    {
                        artworks.Add(new Artwork
                        {
                            Title = worksheet.Cells[row, 1].Text,
                            Artist = worksheet.Cells[row, 2].Text,
                            Description = worksheet.Cells[row, 3].Text,
                            CreationDate = DateTime.FromOADate(double.Parse(worksheet.Cells[row, 4].Text)),
                            ImagePath = worksheet.Cells[row, 5].Text
                        });
                    }
                    catch { /* Ігноруємо пошкоджені рядки */ }
                }
            }
            ArtworkRepository.ReplaceAll(artworks);
        }
    }
}