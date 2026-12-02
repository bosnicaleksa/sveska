using System;

class Proizvod
{
    public string naziv;
    public int kolicina;
    public static int ukupnaKolicina = 0;
    public Proizvod(string naziv)
    {
        this.naziv = naziv;
        this.kolicina = 0;
    }
    public void Dodaj(int kolicinaZaDodavanje)
    {
        kolicina += kolicinaZaDodavanje;
        ukupnaKolicina += kolicinaZaDodavanje;
    }
}
class Program
{
    static void Main(string[] args)
    {
        Proizvod p1 = new Proizvod("Jabuke");
        Proizvod p2 = new Proizvod("Banane");
        p1.Dodaj(10);
        p2.Dodaj(15);
        p1.Dodaj(5);
        Console.WriteLine(p1.naziv + " - količina: " + p1.kolicina);
        Console.WriteLine(p2.naziv + " - količina: " + p2.kolicina);
        Console.WriteLine("Ukupna količina svih proizvoda: " + Proizvod.ukupnaKolicina);
        Console.ReadKey();
    }
}