using System;

namespace ArtGallery.Models
{
    public class Sale
    {
        public string ArtworkTitle { get; set; }
        public string BuyerName { get; set; }
        public decimal Price { get; set; }
        public DateTime SaleDate { get; set; }
    }
}