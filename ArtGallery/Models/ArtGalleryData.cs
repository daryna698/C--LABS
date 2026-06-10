using ArtGallery.Models;
using System.Collections.Generic;

public class ArtGalleryData
{
    public List<Artwork> Artworks { get; set; } = new List<Artwork>();
    public List<Visitor> Visitors { get; set; } = new List<Visitor>();
    public List<Exhibition> Exhibitions { get; set; } = new List<Exhibition>();
    public List<Sale> Sales { get; set; } = new List<Sale>();
}