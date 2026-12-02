using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Zadatak_30
{
    class Osoba
    {
        public string ime;
        public int godine;
        public Osoba(int godine, string ime)
        {
            this.ime = ime;
            this.godine = godine;
        }
    }
    class Program
    {
        static void Main(string[] args)
        {
            Osoba p1 = new Osoba(15, "Mihajlo");
            Console.WriteLine("Osoba: " + p1.ime + "Godine  " + p1.godine);
            Console.ReadKey();
        }
    }
}