using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ArtGallery.Models
{
    public class Artwork
    {
        public string Title { get; set; }
        public string Artist { get; set; }
        public string Description { get; set; }
        public DateTime CreationDate { get; set; }
        public string ImagePath { get; set; }
    }
}