using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Zadatak_34
{
    class Program
    {
        class BankovniRacun
        {
            private double stanje;

            public double Vrednost
            {
                get { return stanje; }
                set
                {
                    if (value >= 0)
                    {
                        stanje = value;
                    }
                    else
                    {
                        Console.WriteLine("Greska vrednost ne moze biti negativna");
                    }
                }
            }
        }
        static void Main(string[] args)
        {
            BankovniRacun racun = new BankovniRacun();

            racun.Vrednost = 1000;
            Console.WriteLine("Stanje racuna je: " + racun.Vrednost);
            racun.Vrednost = -200;
            Console.WriteLine("Stanje racuna je: " + racun.Vrednost);
            Console.ReadKey();
        }
    }
}