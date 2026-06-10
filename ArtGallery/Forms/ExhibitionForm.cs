using ArtGallery.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace ArtGallery.Forms
{
    public partial class ExhibitionForm : Form
    {
        private readonly List<Exhibition> exhibitions;
        private readonly List<Artwork> allArtworks;

        public ExhibitionForm(List<Exhibition> exhibitions, List<Artwork> allArtworks)
        {
            InitializeComponent();
            this.exhibitions = exhibitions;
            this.allArtworks = allArtworks;
            LoadArtworks();
            RefreshExhibitionGrid();
        }

        private void LoadArtworks()
        {
            lstArtworks.Items.Clear();
            lstArtworks.SelectionMode = SelectionMode.MultiSimple;
            foreach (var artwork in this.allArtworks)
            {
                if (!string.IsNullOrEmpty(artwork.Title))
                    lstArtworks.Items.Add(artwork.Title);
            }
        }

        private void RefreshExhibitionGrid() { dgvExhibitions.DataSource = null; dgvExhibitions.DataSource = this.exhibitions; }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text)) { MessageBox.Show("Введіть назву виставки."); return; }
            var selectedArtworks = new List<string>();
            foreach (var item in lstArtworks.SelectedItems) { selectedArtworks.Add(item.ToString()); }
            var exhibition = new Exhibition
            {
                Name = txtName.Text,
                Description = txtDescription.Text,
                StartDate = dtpStartDate.Value,
                EndDate = dtpEndDate.Value,
                Artworks = selectedArtworks
            };
            this.exhibitions.Add(exhibition);
            RefreshExhibitionGrid();
            ClearFields();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvExhibitions.CurrentRow?.DataBoundItem is Exhibition exhibition)
            {
                this.exhibitions.Remove(exhibition);
                RefreshExhibitionGrid();
            }
        }

        private void btnClear_Click(object sender, EventArgs e) => ClearFields();
        private void ClearFields() { txtName.Clear(); txtDescription.Clear(); dtpStartDate.Value = DateTime.Now; dtpEndDate.Value = DateTime.Now; lstArtworks.ClearSelected(); }
    }
}