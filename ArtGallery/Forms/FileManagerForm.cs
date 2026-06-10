using ArtGallery.Services; // <-- Цей рядок виправляє помилку CS0246
using System;
using System.Windows.Forms;

namespace ArtGallery.Forms
{
    public partial class FileManagerForm : Form
    {
        private readonly FileService _fileService = new FileService();
        private readonly ReportGenerator _reportService = new ReportGenerator();

        public FileManagerForm()
        {
            InitializeComponent();
        }

        private void HandleFileSave(string filter, Action<string> saveAction)
        {
            using (var sfd = new SaveFileDialog { Filter = filter, ValidateNames = true })
            {
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    try { saveAction(sfd.FileName); MessageBox.Show("Data saved successfully.", "Success"); }
                    catch (Exception ex) { MessageBox.Show($"Error saving file: {ex.Message}", "Error"); }
                }
            }
        }

        private void HandleFileLoad(string filter, Action<string> loadAction)
        {
            using (var ofd = new OpenFileDialog { Filter = filter, ValidateNames = true })
            {
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    try { loadAction(ofd.FileName); MessageBox.Show("Data loaded successfully.", "Success"); }
                    catch (Exception ex) { MessageBox.Show($"Error loading file: {ex.Message}", "Error"); }
                }
            }
        }

        // Назви методів тепер співпадають з дизайнером (PascalCase)
        private void BtnLoadJson_Click(object sender, EventArgs e) => HandleFileLoad("JSON files (*.json)|*.json", _fileService.LoadArtworksFromJson);
        private void BtnLoadCsv_Click(object sender, EventArgs e) => HandleFileLoad("CSV files (*.csv)|*.csv", _fileService.LoadArtworksFromCsv);
        private void BtnLoadXml_Click(object sender, EventArgs e) => HandleFileLoad("XML files (*.xml)|*.xml", _fileService.LoadArtworksFromXml);
        private void BtnLoadTxt_Click(object sender, EventArgs e) => HandleFileLoad("Text files (*.txt)|*.txt", _fileService.LoadArtworksFromTxt);
        private void BtnLoadXlsx_Click(object sender, EventArgs e) => HandleFileLoad("Excel files (*.xlsx)|*.xlsx", _fileService.LoadArtworksFromXlsx);

        private void BtnSaveJson_Click(object sender, EventArgs e) => HandleFileSave("JSON files (*.json)|*.json", _fileService.SaveArtworksToJson);
        private void BtnSaveCsv_Click(object sender, EventArgs e) => HandleFileSave("CSV files (*.csv)|*.csv", _fileService.SaveArtworksToCsv);
        private void BtnSaveXml_Click(object sender, EventArgs e) => HandleFileSave("XML files (*.xml)|*.xml", _fileService.SaveArtworksToXml);
        private void BtnSaveTxt_Click(object sender, EventArgs e) => HandleFileSave("Text files (*.txt)|*.txt", _fileService.SaveArtworksToTxt);
        private void BtnSaveXlsx_Click(object sender, EventArgs e) => HandleFileSave("Excel files (*.xlsx)|*.xlsx", _fileService.SaveArtworksToXlsx);

        private void BtnGeneratePdf_Click(object sender, EventArgs e) => HandleFileSave("PDF files (*.pdf)|*.pdf", _reportService.GenerateArtworkReport);
    }
}