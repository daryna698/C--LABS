using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ArtGallery.Models
{
    class VirtualTour
    {
        public int Id { get; set; }
        public string TourName { get; set; }
        public List<Artwork> Artworks { get; set; } = new List<Artwork>();
        public string Description { get; set; }
        public DateTime TourDate { get; set; }
    }
}
