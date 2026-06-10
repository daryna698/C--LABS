using ArtGallery.Models;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace ArtGallery.Forms
{
    public partial class ArtworkForm : Form
    {
        private readonly List<Artwork> artworks;

        public ArtworkForm(List<Artwork> artworks)
        {
            InitializeComponent();
            this.artworks = artworks;
            ConfigureDataGridView();
            RefreshDataGridView();
        }

        private void ConfigureDataGridView()
        {
            dgvArtworks.AllowUserToAddRows = false;
            dgvArtworks.RowTemplate.Height = 100;
            dgvArtworks.Columns.Clear();

            dgvArtworks.Columns.Add(new DataGridViewTextBoxColumn { Name = "Title", HeaderText = "Назва", Width = 120 });
            dgvArtworks.Columns.Add(new DataGridViewTextBoxColumn { Name = "Artist", HeaderText = "Автор", Width = 120 });
            dgvArtworks.Columns.Add(new DataGridViewTextBoxColumn { Name = "CreationDate", HeaderText = "Дата створення", Width = 120 });
            dgvArtworks.Columns.Add(new DataGridViewImageColumn { Name = "ImageColumn", HeaderText = "Зображення", ImageLayout = DataGridViewImageCellLayout.Zoom, Width = 100 });
        }

        private void RefreshDataGridView()
        {
            dgvArtworks.Rows.Clear();
            foreach (var art in artworks)
            {
                int rowIndex = dgvArtworks.Rows.Add();
                var row = dgvArtworks.Rows[rowIndex];
                row.Cells["Title"].Value = art.Title;
                row.Cells["Artist"].Value = art.Artist;
                row.Cells["CreationDate"].Value = art.CreationDate.ToShortDateString();
                string fullImagePath = Path.Combine(Application.StartupPath, art.ImagePath ?? "");
                if (!string.IsNullOrEmpty(art.ImagePath) && File.Exists(fullImagePath))
                {
                    row.Cells["ImageColumn"].Value = Image.FromFile(fullImagePath);
                }
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTitle.Text)) { MessageBox.Show("Введіть назву твору!"); return; }
            var newArtwork = new Artwork
            {
                Title = txtTitle.Text,
                Artist = txtArtist.Text,
                Description = txtDescription.Text,
                ImagePath = txtImagePath.Text,
                CreationDate = dtpCreationDate.Value
            };
            this.artworks.Add(newArtwork);
            RefreshDataGridView();
            ClearFields();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvArtworks.SelectedRows.Count > 0)
            {
                var selectedIndex = dgvArtworks.SelectedRows[0].Index;
                if (selectedIndex >= 0 && selectedIndex < artworks.Count)
                {
                    this.artworks.RemoveAt(selectedIndex);
                    RefreshDataGridView();
                }
            }
        }

        private void btnClear_Click(object sender, EventArgs e) => ClearFields();
        private void ClearFields() { txtTitle.Clear(); txtArtist.Clear(); txtDescription.Clear(); txtImagePath.Clear(); dtpCreationDate.Value = DateTime.Now; }

        private void btnBrowseImage_Click(object sender, EventArgs e)
        {
            string imagesFolder = Path.Combine(Application.StartupPath, "Images");
            if (!Directory.Exists(imagesFolder)) Directory.CreateDirectory(imagesFolder);
            openFileDialog1.InitialDirectory = imagesFolder;
            openFileDialog1.Filter = "Зображення (*.jpg; *.png)|*.jpg;*.png";

            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                string selectedPath = openFileDialog1.FileName;
                string fileName = Path.GetFileName(selectedPath);
                string destPath = Path.Combine("Images", fileName);
                string absoluteDest = Path.Combine(Application.StartupPath, destPath);
                if (!File.Exists(absoluteDest)) File.Copy(selectedPath, absoluteDest);
                txtImagePath.Text = destPath;
            }
        }
    }
}