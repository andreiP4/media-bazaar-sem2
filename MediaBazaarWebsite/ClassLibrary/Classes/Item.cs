using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClassLibrary.Classes
{
    internal class Item
    {
        private int _id;
        private string _name;
        private int _quantity;
        private string _brand;
        private decimal _price;
        private ItemType _type;


        public Item() { }
        public Item(int id, string name, int quantity, string brand, decimal price, ItemType type)
        {
            _id = id;
            _name = name;
            _quantity = quantity;
            _brand = brand;
            _price = price;
            _type = type;
        }
    }
}
