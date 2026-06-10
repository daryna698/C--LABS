using System;
using System.Collections.Generic;
using System.Linq;
using ArtGallery.Models;

namespace ArtGallery.Repositories
{
    public static class ArtworkRepository
    {
        private static List<Artwork> artworks;

        static ArtworkRepository()
        {
            InitializeSampleData();
        }

        private static void InitializeSampleData()
        {
            artworks = new List<Artwork>
            {
                new Artwork
                {
                    Title = "Мона Ліза",
                    Artist = "Леонардо да Вінчі",
                    CreationDate = new DateTime(1796, 1, 1),
                    ImagePath = @"C:\...\Mona-Lisa.jpg",
                    Description = "Знаменитий портрет жінки з загадковою усмішкою",
                },
                        new Artwork
        {
            Title = "Чорний квадрат",
            Artist = "Казимир Малевич",
            CreationDate = new DateTime(1915, 1, 1),
            ImagePath = @"C:\Users\ilcuk\source\repos\ArtGallery\ArtGallery\Images\Чорний_квадрат.PNG",
            Description = "Ікона супрематизму, проста геометрична форма",
        },
        new Artwork
        {
            Title = "Катерина",
            Artist = "Тарас Шевченко",
            CreationDate = new DateTime(1903, 1, 1),
            ImagePath = @"C:\Users\ilcuk\source\repos\ArtGallery\ArtGallery\Images\Kateryna.jpg",
            Description = "Відомий портрет української жінки",
        },
        new Artwork
        {
            Title = "Дівчина в червоному капелюсі",
            Artist = "Олександр Мурашко",
            CreationDate = new DateTime(1838, 1, 1),
            ImagePath = @"C:\Users\ilcuk\source\repos\ArtGallery\ArtGallery\Images\Divchyna_v_chervonim_kapeliusi.jpg",
            Description = "Яскравий портрет української селянки",
        },
        new Artwork
        {
            Title = "Тайна вечеря",
            Artist = "Леонардо да Вінчі",
            CreationDate = new DateTime(1796, 1, 1),
            ImagePath = @"C:\Users\ilcuk\source\repos\ArtGallery\ArtGallery\Images\Last_Supper.jpg",
            Description = "Фреска із зображенням останньої вечері Христа",
        },
        new Artwork
        {
            Title = "Зоряна ніч",
            Artist = "Вінсент Ван Гог",
            CreationDate = new DateTime(1889, 1, 1),
            ImagePath = @"C:\Users\ilcuk\source\repos\ArtGallery\ArtGallery\Images\night.jpg",
            Description = "Виразне нічне небо з вихровими зірками",
        },
        new Artwork
        {
            Title = "Крик",
            Artist = "Едвард Мунк",
            CreationDate = new DateTime(1893, 1, 1),
            ImagePath = @"C:\Users\ilcuk\source\repos\ArtGallery\ArtGallery\Images\Крик.jpg",
            Description = "Іконічний образ екзистенційної тривоги",
        },
        new Artwork
        {
            Title = "Бюст Нефертіті",
            Artist = "Тутмос",
            ImagePath = @"C:\Users\ilcuk\source\repos\ArtGallery\ArtGallery\Images\Бюст Нефертіті.jpg",
            Description = "Знаменитий скульптурний портрет єгипетської цариці",
        },
        new Artwork
        {
            Title = "Дискобол",
            Artist = "Мирон",
            ImagePath = @"C:\Users\ilcuk\source\repos\ArtGallery\ArtGallery\Images\Дискобол.jpg",
            Description = "Класична грецька скульптура атлета",
        },
        new Artwork
        {
            Title = "Святочне ворожіння",
            Artist = "Микола Пимоненко",
            ImagePath = @"C:\Users\ilcuk\source\repos\ArtGallery\ArtGallery\Images\Святочне ворожіння.jpg",
            Description = "Жанрова сцена українського побуту",
        },
        new Artwork
        {
            Title = "Цар-Колос",
            Artist = "Катерина Білокур",
            CreationDate = new DateTime(1949, 1, 1),
            ImagePath = @"C:\Users\ilcuk\source\repos\ArtGallery\ArtGallery\Images\Цар-Колос.jpg",
            Description = "Вражаюче зображення української пшениці",
        }
    };
        }

        public static List<Artwork> GetAll()
        {
            return new List<Artwork>(artworks);
        }

        public static void Add(Artwork artwork)
        {
            if (artwork == null)
                throw new ArgumentNullException(nameof(artwork));
            artworks.Add(artwork);
        }

        public static void Clear()
        {
            artworks.Clear();
        }

        public static Artwork FindByTitle(string title)
        {
            return artworks.FirstOrDefault(a => a.Title != null &&
                                                a.Title.Equals(title, StringComparison.OrdinalIgnoreCase));
        }

        public static void ReplaceAll(List<Artwork> newArtworks)
        {
            if (newArtworks == null)
                throw new ArgumentNullException(nameof(newArtworks));
            artworks = new List<Artwork>(newArtworks);
        }
    }
}
