using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace practic10_3
{
    internal class Laptop : Device // инструкция
    {

        private int ram; // характеристики
        private int battery;
        private bool er_ram;
        private bool er_battery;

        public int Ram // свойство
        {
            get { return ram; }
            set
            {
                if (value < 0 || value > 1000000)
                {
                    Console.WriteLine("Ошибка.");
                    er_ram = true;
                }
                else
                {
                    ram = value;
                    er_ram = false;
                }

            }

        }
        public int Battery // свойство
        {
            get { return battery; }
            set
            {
                if (value < 0 || value > 100) // проверка
                {
                    Console.WriteLine("Ошибка.");
                    er_battery = true;
                }
                else
                {
                    battery = value;
                    er_battery = false;
                }

            }
        }
        public Laptop(string Brand, int ram, int battery) : base(Brand) //конструктор
        {
            Ram = ram;
            Battery = battery;
        }
        public void Work() // метод Work
        {
            Console.WriteLine($"Ноутбук {Brand}, ОЗУ {ram} ГБ, заряд: {battery}.");
        }
    }
}
