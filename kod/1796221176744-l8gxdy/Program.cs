using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Zadatak_45 
{
    class NegativanException : Exception
    {
        public NegativanException(string poruka) : base(poruka)
        { }
    }
    class Najveci : Exception
    {
        public Najveci() : base("Uneli ste preveliki broj!")
        { }
    }
    class Program
    {
        static void Main(string[] args)
        {
            try
            {
                Console.Write("Unesite ceo broj:");
                int broj = Convert.ToInt32(Console.ReadLine());

                if (broj < 0)
                {
                    throw new NegativanException("Uneti broj ne sme biti negativan.");
                }
                if (broj > 100)
                {
                    throw new Najveci();
                }
            }
            catch (NegativanException ex)
            {
                Console.WriteLine("Greska (sopstvenu izuzetak): " + ex.Message);
            }
            catch (Najveci ex)
            {
                Console.WriteLine("Greska (sopstvenu izuzetak): " + ex.Message);
            }
            Console.ReadKey();

        }
    }
}