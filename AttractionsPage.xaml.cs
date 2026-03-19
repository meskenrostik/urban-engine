using System.Collections.Generic;
using System.Windows.Controls;

namespace kursovay
{
    public partial class AttractionsPage : Page
    {
        public AttractionsPage()
        {
            InitializeComponent();
            LoadAttractions();
        }

        private void LoadAttractions()
        {
            var attractions = new List<Attraction>
            {
                new Attraction { Name = "Колесо обозрения", Description = "Высота 30 метров, панорамный вид", AgeRestriction = "0+", Price = "250 руб." },
                new Attraction { Name = "Американские горки", Description = "Экстремальные спуски", AgeRestriction = "10+", Price = "400 руб." },
                new Attraction { Name = "Автодром", Description = "Машинки для детей и взрослых", AgeRestriction = "3+", Price = "200 руб." },
                new Attraction { Name = "Комната страха", Description = "Для любителей острых ощущений", AgeRestriction = "14+", Price = "300 руб." },
                new Attraction { Name = "Батутный центр", Description = "Прыжки на батутах", AgeRestriction = "0+", Price = "350 руб." },
                new Attraction { Name = "Виртуальная реальность", Description = "VR аттракционы", AgeRestriction = "12+", Price = "500 руб." }
            };

            AttractionsGrid.ItemsSource = attractions;
        }
    }

    public class Attraction
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public string AgeRestriction { get; set; }
        public string Price { get; set; }
    }
}
