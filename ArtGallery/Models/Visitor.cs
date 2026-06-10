using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ArtGallery.Models
{
    public class Visitor
    {
        public string Name { get; set; }
        public string Email { get; set; }
        public DateTime VisitDate { get; set; }
        public string Feedback { get; set; }
    }
}