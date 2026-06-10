using ArtGallery.Repositories;
using ArtGallery.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace ArtGallery.Forms
{
    public partial class MainForm : Form
    {
        private ArtGalleryData _currentData = new ArtGalleryData();
        private readonly Dictionary<string, IFileHandler> _fileHandlers;
        private readonly ReportGenerator _reportGenerator;

        public MainForm()
        {
            InitializeComponent();
            _fileHandlers = new Dictionary<string, IFileHandler>
            {
                { "JSON file (*.json)|*.json", new JsonFileHandler() },
                { "XML file (*.xml)|*.xml", new XmlFileHandler() },
                { "CSV file (Artworks only)|*.csv", new CsvFileHandler() },
                { "Text file (Artworks only)|*.txt", new TxtFileHandler() },
                { "Excel file (Artworks only)|*.xlsx", new XlsxFileHandler() }
            };
            _reportGenerator = new ReportGenerator();
            UpdateDataSource();
            DisplayArtworks();
        }

        private void BtnOpen_Click(object sender, EventArgs e)
        {
            using (var openFileDialog = new OpenFileDialog())
            {
                openFileDialog.Filter = string.Join("|", _fileHandlers.Select(h => h.Value.Filter).ToArray());
                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        var handler = _fileHandlers.First(h => h.Value.Filter == openFileDialog.Filter).Value;
                        _currentData = handler.Load(openFileDialog.FileName);
                        UpdateDataSource();
                        MessageBox.Show("File loaded successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        DisplayArtworks();
                    }
                    catch (Exception ex) { MessageBox.Show($"Error loading file: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
                }
            }
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            using (var saveFileDialog = new SaveFileDialog())
            {
                saveFileDialog.Filter = string.Join("|", _fileHandlers.Select(h => h.Value.Filter).ToArray());
                if (saveFileDialog.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        var handler = _fileHandlers.First(h => h.Value.Filter == saveFileDialog.Filter).Value;
                        handler.Save(_currentData, saveFileDialog.FileName);
                        MessageBox.Show("File saved successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex) { MessageBox.Show($"Error saving file: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
                }
            }
        }

        private void BtnGenerateReport_Click(object sender, EventArgs e)
        {
            if (_currentData.Artworks.Count == 0) { MessageBox.Show("No data for report!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            using (var saveFileDialog = new SaveFileDialog())
            {
                saveFileDialog.Filter = "PDF file (*.pdf)|*.pdf|Word document (*.docx)|*.docx";
                if (saveFileDialog.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        if (saveFileDialog.FilterIndex == 1)
                            _reportGenerator.GeneratePdfReport(_currentData, saveFileDialog.FileName);
                        else
                            _reportGenerator.GenerateDocxReport(_currentData, saveFileDialog.FileName);
                        MessageBox.Show("Report generated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex) { MessageBox.Show($"Error generating report: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
                }
            }
        }

        private void BtnManageArtworks_Click(object sender, EventArgs e) { var form = new ArtworkForm(_currentData.Artworks); form.ShowDialog(); DisplayArtworks(); }
        private void BtnManageVisitors_Click(object sender, EventArgs e) { var form = new VisitorForm(_currentData.Visitors); form.ShowDialog(); DisplayVisitors(); }
        private void BtnManageExhibitions_Click(object sender, EventArgs e) { var form = new ExhibitionForm(_currentData.Exhibitions, _currentData.Artworks); form.ShowDialog(); DisplayExhibitions(); }
        private void BtnManageSales_Click(object sender, EventArgs e) { var form = new SaleForm(_currentData.Sales, _currentData.Artworks); form.ShowDialog(); DisplaySales(); }
        private void BtnVirtualTour_Click(object sender, EventArgs e) { new VirtualTourForm().Show(); }

        // Цей метод потрібен, щоб стара форма VirtualTourForm могла бачити твори мистецтва
        private void UpdateDataSource()
        {
            ArtworkRepository.ReplaceAll(_currentData.Artworks);
        }

        private void DisplayArtworks() { labelDisplaying.Text = "Displaying: Artworks"; dataGridView.DataSource = null; dataGridView.DataSource = _currentData.Artworks; }
        private void DisplayVisitors() { labelDisplaying.Text = "Displaying: Visitors"; dataGridView.DataSource = null; dataGridView.DataSource = _currentData.Visitors; }
        private void DisplayExhibitions() { labelDisplaying.Text = "Displaying: Exhibitions"; dataGridView.DataSource = null; dataGridView.DataSource = _currentData.Exhibitions; }
        private void DisplaySales() { labelDisplaying.Text = "Displaying: Sales"; dataGridView.DataSource = null; dataGridView.DataSource = _currentData.Sales; }
    }
}