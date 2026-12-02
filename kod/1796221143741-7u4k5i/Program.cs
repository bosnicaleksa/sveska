using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Zadatak_43 
{
    class Program
    {
        static void Main(string[] args)
        {
            int[] brojevi = { 10, 20, 30, 40 };
            Console.Write("Unesite redi broj elementa (0-4): ");
            int indeks = Convert.ToInt32(Console.ReadLine());
            Console.Write("Sa kojim brojem oces da ga delim? ");
            int delilac = Convert.ToInt32(Console.ReadLine());
            try
            {
                Console.WriteLine("Element a indeksu: " + indeks + " je: " + brojevi[indeks]);
                int rez = brojevi[indeks] / delilac;
                Console.WriteLine("Reziltat je: " + rez);
            }
            catch (IndexOutOfRangeException)
            {
                Console.WriteLine("Greska: ne postoji element sa tim rednim brojem u nizu!");
            }
            catch (Exception pera)
            {
                Console.WriteLine(pera.Message);
            }
            Console.ReadKey();
        }
    }
}