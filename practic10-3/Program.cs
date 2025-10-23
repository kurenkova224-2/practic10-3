using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace practic10_3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Laptop laptop = new Laptop("f+", 3, 45);
            laptop.PowerOn();
            laptop.Work();
        }
    }
}
