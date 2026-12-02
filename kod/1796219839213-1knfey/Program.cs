using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Zadatak_28
{
    class Pravougaonik
    {
        public double sirina;
        public double visina;
        public Pravougaonik(double s, double v)
        {
            sirina = s;
            visina = v;
        }
        public double IzracunajPovrsinu()
        {
            return sirina * visina;
        }
    }
    class Program
    {
        static void Main(string[] args)
        {
            Pravougaonik p1 = new Pravougaonik(4, 5);
            Pravougaonik p2 = new Pravougaonik(2.5, 3);
            Console.WriteLine("Povrsina p1:" + p1.IzracunajPovrsinu());
            Console.WriteLine("Povrsina p2:" + p2.IzracunajPovrsinu());
            Console.ReadKey();
        }
    }
}