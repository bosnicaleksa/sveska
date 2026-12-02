using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Zadatak_42 
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Unesite prvi broj: ");
            int prviBroj = Convert.ToInt32(Console.ReadLine());
            Console.Write("Unesite drugi broj: ");
            int drugiBroj = Convert.ToInt32(Console.ReadLine());
            try
            {
                int kolicnik = prviBroj / drugiBroj;
                Console.WriteLine("Kolicnik je: " + kolicnik);
            }
            catch (DivideByZeroException)
            {
                Console.WriteLine("Doslo je do greske prilikom deljenja. ");
            }
            Console.WriteLine("Program nastavlja da radi normalno");
            Console.ReadKey();
        }
    }
}