using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Zadatak_44 
{
    class Program
    {
        static void ProveriOcenu(int ocena)
        {
            if (ocena < 1 || ocena > 5)
            {
                throw new ArgumentException("Ocena mora biti u opsegu (1-5)");
            }
            Console.WriteLine("Ocena " + ocena + " je ispravna");

        }
        static void Main(string[] args)
        {
            Console.WriteLine("Unesite ocenu:");
            int ocena = Convert.ToInt32(Console.ReadLine());
            try
            {
                ProveriOcenu(ocena);
            }
            catch (ArgumentException zoka)
            {
                Console.WriteLine("Greska: " + zoka.Message);
            }
            Console.ReadKey();
        }
    }
}