using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using ArtGallery.Models;
using ArtGallery.Repositories;

namespace ArtGallery.Forms
{
    public partial class VirtualTourForm : Form
    {
        private List<Artwork> artworks;
        private int currentIndex = 0;

        public VirtualTourForm()
        {
            InitializeComponent();
            LoadArtworks();
            DisplayCurrentArtwork();
        }
    
        private void LoadArtworks()
        {
            artworks = ArtworkRepository.GetAll();

            if (artworks == null || artworks.Count == 0)
            {
                MessageBox.Show("Немає доступних творів мистецтва.");
                this.Close();
            }
        }

        private void DisplayCurrentArtwork()
        {
            var artwork = artworks[currentIndex];

            // Відображення назви та опису
            lblTitle.Text = artwork.Title ?? "Назва відсутня";
            lblDescription.Text = !string.IsNullOrEmpty(artwork.Description)
                ? artwork.Description
                : "Опис відсутній";

            // Завантаження зображення
            LoadArtworkImage(artwork.ImagePath);

            // Оновлення кнопок навігації
            btnPrev.Enabled = currentIndex > 0;
            btnNext.Enabled = currentIndex < artworks.Count - 1;

            Console.WriteLine($"Artwork: {artwork.Title}, {artwork.Description}, {artwork.ImagePath}");
        }

        private void LoadArtworkImage(string imageFileName)
        {
            try
            {
                if (!string.IsNullOrEmpty(imageFileName))
                {
                    string imagePath = Path.Combine(Application.StartupPath, "Images", imageFileName);
                    Console.WriteLine($"Image path: {imagePath}");

                    if (File.Exists(imagePath))
                    {
                        using (var image = Image.FromFile(imagePath))
                        {
                            pbArtwork.Image = new Bitmap(image);
                        }
                        pbArtwork.SizeMode = PictureBoxSizeMode.Zoom;
                        return;
                    }
                }

                SetPlaceholderImage(); // Якщо шлях порожній або файл не знайдено
            }
            catch (Exception ex)
            {
                SetPlaceholderImage();
                Console.WriteLine($"Помилка завантаження зображення: {ex.Message}");
            }
        }

        private void SetPlaceholderImage()
        {
            Bitmap placeholder = new Bitmap(pbArtwork.Width, pbArtwork.Height);
            using (Graphics g = Graphics.FromImage(placeholder))
            {
                g.Clear(Color.LightGray);
                g.DrawString("Зображення відсутнє",
                             new Font("Arial", 12),
                             Brushes.Black,
                             new PointF(10, 10));
            }
            pbArtwork.Image = placeholder;
        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            if (currentIndex < artworks.Count - 1)
            {
                currentIndex++;
                DisplayCurrentArtwork();
            }
        }

        private void btnPrev_Click(object sender, EventArgs e)
        {
            if (currentIndex > 0)
            {
                currentIndex--;
                DisplayCurrentArtwork();
            }
        }
    }
}
