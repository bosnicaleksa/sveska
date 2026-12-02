using System;

class Stan
{
    public string vlasnik;
    public double sirina;
    public double duzina;

    public double IzracunajPovrsinu()
    {
        return sirina * duzina;
    }
}

class Program
{
    static void Main(string[] args)
    {
        Stan s1 = new Stan();
        s1.vlasnik = "Marko";
        s1.sirina = 6.5;
        s1.duzina = 10.0;

        Stan s2 = new Stan();
        s2.vlasnik = "Nikola";
        s2.sirina = 8.0;
        s2.duzina = 9.0;

        double p1 = s1.IzracunajPovrsinu();
        double p2 = s2.IzracunajPovrsinu();

        Console.WriteLine(s1.vlasnik + " ima stan površine: " + p1 + " m2");
        Console.WriteLine(s2.vlasnik + " ima stan površine: " + p2 + " m2");

        if (p1 > p2)
        {
            Console.WriteLine("Veći stan ima: " + s1.vlasnik);
        }
        else if (p2 > p1)
        {
            Console.WriteLine("Veći stan ima: " + s2.vlasnik);
        }
        else
        {
            Console.WriteLine("Oba stana imaju istu površinu.");
        }

        Console.ReadKey();
    }
}