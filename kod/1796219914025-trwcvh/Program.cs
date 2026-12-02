using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Zadatak_31
{
    class Artikal
    {
        public string naziv;
        public int kolicina;
        public Artikal(string naziv, int kolicina)
        {
            this.naziv = naziv;
            this.kolicina = kolicina;
        }
        public Artikal(string naziv) : this(naziv, 1)
        {

        }

    }
    class Program
    {
        static void Main(string[] args)
        {
            Artikal a1 = new Artikal("Sveska", 5);
            Artikal a2 = new Artikal("Olovka");
            Console.WriteLine("Prvi artikal :" + a1.naziv + " " + a1.kolicina);
            Console.WriteLine("Drugi artikal :" + a2.naziv + " " + a2.kolicina);
            Console.ReadKey();

        }
    }
}