using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Zadatak_39
{
    class Kalkulator
    {
        public int Saberi(int br1, int br2)
        {
            return br1 + br2;
        }

        public double Saberi(double br1, double br2)
        {
            return br1 + br2;
        }
        public int Saberi(int br1, int br2, int br3)
        {
            return br1 + br2 + br3;
        }
    }
    class Program
    {
        static void Main(string[] args)
        {
            Kalkulator k = new Kalkulator();
            Console.WriteLine("Zbir dva cela broja: " + k.Saberi(3, 4));
            Console.WriteLine("Zbir dva decimalna broja: " + k.Saberi(2.5, 1.7));
            Console.WriteLine("Zbir tri cela broja: " + k.Saberi(1, 2, 3));
            Console.ReadKey();
        }
    }
}