using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace practic10_3
{
    internal class Device //инструкция
    {
        private string brand; // характерисика

        public string Brand // свойство
        { get { return brand; } set { brand = value; } }

        public Device(string brand) // конструктр
        {
            Brand = brand;
        }
        public void PowerOn() // метод PowerOn
        {
            Console.WriteLine($"{brand} включён ");
        }
    }
}
