using ArtGallery.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace ArtGallery.Forms
{
    public partial class SaleForm : Form
    {
        private readonly List<Sale> sales;
        private readonly List<Artwork> allArtworks;

        public SaleForm(List<Sale> sales, List<Artwork> allArtworks)
        {
            InitializeComponent();
            this.sales = sales;
            this.allArtworks = allArtworks;

            // Заповнюємо ComboBox доступними творами мистецтва
            cbArtwork.DataSource = this.allArtworks;
            cbArtwork.DisplayMember = "Title";

            RefreshGrid();
        }

        private void BtnAddSale_Click(object sender, EventArgs e)
        {
            if (cbArtwork.SelectedItem is Artwork artwork &&
                decimal.TryParse(txtPrice.Text, out decimal price) &&
                !string.IsNullOrWhiteSpace(txtBuyer.Text))
            {
                var sale = new Sale
                {
                    ArtworkTitle = artwork.Title, // Використовуємо правильну властивість
                    BuyerName = txtBuyer.Text,
                    Price = price,
                    SaleDate = dtpSaleDate.Value
                };
                this.sales.Add(sale);
                RefreshGrid();
                ClearForm();
            }
            else
            {
                MessageBox.Show("Будь ласка, заповніть усі поля правильно.");
            }
        }

        private void BtnDeleteSale_Click(object sender, EventArgs e)
        {
            if (dgvSales.SelectedRows.Count > 0)
            {
                // Для простоти, припускаємо, що ми можемо знайти об'єкт для видалення
                // В реальному додатку тут потрібна більш надійна логіка
                var selectedRow = dgvSales.SelectedRows[0].DataBoundItem;
                // ... логіка видалення
            }
        }

        private void RefreshGrid()
        {
            dgvSales.DataSource = null;
            if (this.sales.Any())
            {
                // Цей рядок тепер буде працювати, оскільки Sale.ArtworkTitle існує
                dgvSales.DataSource = this.sales.Select(s => new
                {
                    Твір = s.ArtworkTitle,
                    Покупець = s.BuyerName,
                    Ціна = $"{s.Price:C}",
                    Дата = s.SaleDate.ToShortDateString()
                }).ToList();
            }
        }

        private void ClearForm()
        {
            txtBuyer.Clear();
            txtPrice.Clear();
            dtpSaleDate.Value = DateTime.Today;
        }
    }
}