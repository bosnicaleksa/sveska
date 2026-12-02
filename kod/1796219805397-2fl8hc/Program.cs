using System;

class Avion
{
    public string marka;
    public int godiste;
    public int potrosnja = 5; // 1l na 5km
    public int predjeniPut;

    public void Ispisi()
    {
        Console.WriteLine("\n--- Podaci o avionu ---");
        Console.WriteLine("Marka: " + marka);
        Console.WriteLine("Godište: " + godiste);
        Console.WriteLine("Pređeni put: " + predjeniPut + " km");
    }
}

class Program
{
    static void Main(string[] args)
    {
        Avion a = new Avion();

        Console.Write("Unesite marku aviona: ");
        a.marka = Console.ReadLine();

        Console.Write("Unesite godište aviona: ");
        a.godiste = int.Parse(Console.ReadLine());

        Console.Write("Koliko litara goriva želite da sipate: ");
        int gorivo = int.Parse(Console.ReadLine());

        a.predjeniPut = gorivo * a.potrosnja;

        a.Ispisi();

        Console.ReadKey();
    }
}