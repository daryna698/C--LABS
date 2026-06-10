using ArtGallery.Models;
using System.Collections.Generic;

namespace ArtGallery.Repositories
{
    public static class VisitorRepository
    {
        private static List<Visitor> _visitors = new List<Visitor>();

        public static void Add(Visitor visitor)
        {
            _visitors.Add(visitor);
        }

        public static List<Visitor> GetAll()
        {
            return _visitors;
        }

        public static void Clear()
        {
            _visitors.Clear();
        }

        public static void ReplaceAll(List<Visitor> newVisitors)
        {
            _visitors = newVisitors;
        }
    }
}