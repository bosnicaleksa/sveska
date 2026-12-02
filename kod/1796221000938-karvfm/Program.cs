using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Zadatak_35
{
    class Program
    {
        class Ucenik
        {
            private int ocena;
            public int TrenutnaOcena
            {
                get { return ocena; }
                set
                {
                    if (value >= 1 && value <= 5)
                    {
                        ocena = value;
                    }
                    else
                    {
                        Console.WriteLine("Greska mora biti u opsegu");
                    }
                }
            }
        }
        static void Main(string[] args)
        {
            Ucenik ucenik = new Ucenik();
            ucenik.TrenutnaOcena = 4;
            Console.WriteLine("Ocena: " + ucenik.TrenutnaOcena);
            ucenik.TrenutnaOcena = 8;
            Console.WriteLine("Ocena: " + ucenik.TrenutnaOcena);
            Console.ReadKey();
        }
    }
}