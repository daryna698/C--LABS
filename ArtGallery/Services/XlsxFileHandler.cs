using System;
using System.Collections.Generic;
using System.IO;
using ArtGallery.Models;
using OfficeOpenXml;

namespace ArtGallery.Services
{
    public class XlsxFileHandler : IFileHandler
    {
        public string Filter => "Excel файл (*.xlsx)|*.xlsx";

        public XlsxFileHandler()
        {
            // Для EPPlus 4 — НІЧОГО не потрібно тут
        }

        public ArtGalleryData Load(string filePath)
        {
            var data = new ArtGalleryData();
            using (var package = new ExcelPackage(new FileInfo(filePath)))
            {
                var worksheet = package.Workbook.Worksheets[1]; // EPPlus використовує 1-based index
                if (worksheet?.Dimension == null) return data;

                int rowCount = worksheet.Dimension.End.Row;
                for (int row = 2; row <= rowCount; row++)
                {
                    DateTime creationDate;
                    DateTime.TryParse(worksheet.Cells[row, 3].Text, out creationDate);

                    data.Artworks.Add(new Artwork
                    {
                        Title = worksheet.Cells[row, 1].Text,
                        Artist = worksheet.Cells[row, 2].Text,
                        CreationDate = creationDate
                    });
                }
            }
            return data;
        }

        public void Save(ArtGalleryData data, string filePath)
        {
            using (var package = new ExcelPackage())
            {
                var worksheet = package.Workbook.Worksheets.Add("Artworks");
                worksheet.Cells[1, 1].Value = "Title";
                worksheet.Cells[1, 2].Value = "Artist";
                worksheet.Cells[1, 3].Value = "CreationDate";

                for (int i = 0; i < data.Artworks.Count; i++)
                {
                    var artwork = data.Artworks[i];
                    worksheet.Cells[i + 2, 1].Value = artwork.Title;
                    worksheet.Cells[i + 2, 2].Value = artwork.Artist;
                    worksheet.Cells[i + 2, 3].Value = artwork.CreationDate.ToString("yyyy-MM-dd");
                }

                package.SaveAs(new FileInfo(filePath));
            }
        }
    }
}
