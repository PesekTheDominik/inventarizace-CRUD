using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Inventarizace
{
    class Majetek
    {
        private int id;
        private string name;
        private string category;
        private string location;
        private string purchaseDate;
        private int price;
        public int Id { get => id; set => id = value; }
        public string Name { get => name; set => name = value; }
        public string Category { get => category; set => category = value; }
        public string Location { get => location; set => location = value; }
        public string PurchaseDate { get => purchaseDate; set => purchaseDate = value; }
        public int Price { get => price; set => price = value; }

        public Majetek(int id, string name, string category, string location, string purchaseDate, int price) 
        {
            this.id = id;
            this.name = name;
            this.category = category;
            this.location = location;
            this.purchaseDate = purchaseDate;
            this.price = price;
        }
        public override string ToString()
        {
            return $"id - {id}, name - {name}, category - {category}, location - {location}, purchase date - {purchaseDate}, price - {price}";
        }
    }   
}
