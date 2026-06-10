using ArtGallery.Models;
using System;
using System.IO;

// ПСЕВДОНІМИ для уникнення конфлікту імен.
using iTextSharp.text;
using iTextSharp.text.pdf;
using OpenXml = DocumentFormat.OpenXml;
using OpenXmlPackaging = DocumentFormat.OpenXml.Packaging;
using OpenXmlWord = DocumentFormat.OpenXml.Wordprocessing;
using PdfParagraph = iTextSharp.text.Paragraph;

namespace ArtGallery.Services
{
    public class ReportGenerator
    {
        public void GeneratePdfReport(ArtGalleryData data, string filePath)
        {
            using (var document = new Document())
            {
                PdfWriter.GetInstance(document, new FileStream(filePath, FileMode.Create));
                document.Open();
                var titleFont = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 18);
                document.Add(new PdfParagraph("Artworks Report", titleFont) { Alignment = Element.ALIGN_CENTER, SpacingAfter = 20 });
                var table = new PdfPTable(3);
                table.AddCell("Title");
                table.AddCell("Artist");
                table.AddCell("Creation Date");
                foreach (var artwork in data.Artworks)
                {
                    table.AddCell(artwork.Title ?? "");
                    table.AddCell(artwork.Artist ?? "");
                    table.AddCell(artwork.CreationDate.ToShortDateString());
                }
                document.Add(table);
            }
        }

        public void GenerateDocxReport(ArtGalleryData data, string filePath)
        {
            using (var document = OpenXmlPackaging.WordprocessingDocument.Create(filePath, OpenXml.WordprocessingDocumentType.Document))
            {
                OpenXmlPackaging.MainDocumentPart mainPart = document.AddMainDocumentPart();
                mainPart.Document = new OpenXmlWord.Document();
                OpenXmlWord.Body body = mainPart.Document.AppendChild(new OpenXmlWord.Body());
                body.Append(new OpenXmlWord.Paragraph(new OpenXmlWord.Run(new OpenXmlWord.Text("Artworks Report"))));
                OpenXmlWord.Table table = new OpenXmlWord.Table();
                OpenXmlWord.TableRow headerRow = new OpenXmlWord.TableRow();
                headerRow.Append(new OpenXmlWord.TableCell(new OpenXmlWord.Paragraph(new OpenXmlWord.Run(new OpenXmlWord.Text("Title")))));
                headerRow.Append(new OpenXmlWord.TableCell(new OpenXmlWord.Paragraph(new OpenXmlWord.Run(new OpenXmlWord.Text("Artist")))));
                headerRow.Append(new OpenXmlWord.TableCell(new OpenXmlWord.Paragraph(new OpenXmlWord.Run(new OpenXmlWord.Text("Creation Date")))));
                table.Append(headerRow);
                foreach (var artwork in data.Artworks)
                {
                    OpenXmlWord.TableRow row = new OpenXmlWord.TableRow();
                    row.Append(new OpenXmlWord.TableCell(new OpenXmlWord.Paragraph(new OpenXmlWord.Run(new OpenXmlWord.Text(artwork.Title ?? "")))));
                    row.Append(new OpenXmlWord.TableCell(new OpenXmlWord.Paragraph(new OpenXmlWord.Run(new OpenXmlWord.Text(artwork.Artist ?? "")))));
                    row.Append(new OpenXmlWord.TableCell(new OpenXmlWord.Paragraph(new OpenXmlWord.Run(new OpenXmlWord.Text(artwork.CreationDate.ToShortDateString())))));
                    table.Append(row);
                }
                body.Append(table);
            }
        }

        internal void GenerateArtworkReport(string obj)
        {
            throw new NotImplementedException();
        }
    }
}