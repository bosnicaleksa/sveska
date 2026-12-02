using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Zadatak_32
{
    class Zaposleni
    {
        public double plata;
        public void Provera()
        {
            if (plata < 0)
            {
                Console.WriteLine("necemoze");
                plata = 0;
            }
        }
    }
    class Program
    {
        static void Main(string[] args)
        {
            Zaposleni zaposleni = new Zaposleni();
            zaposleni.plata = -500;
            Console.WriteLine("plata je: " + zaposleni.plata);
            zaposleni.Provera();
            Console.WriteLine("plata je: " + zaposleni.plata);

            Console.ReadKey();
        }
    }
}