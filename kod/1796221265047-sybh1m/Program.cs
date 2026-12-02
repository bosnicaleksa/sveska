using System;

class Automobil
{
    public string marka;
    public int godisteProizvodnje;

    public void Prikazi()
    {
        Console.WriteLine("Marka: " + marka);
        Console.WriteLine("Godište proizvodnje: " + godisteProizvodnje);
    }
}

class Program
{
    static void Main(string[] args)
    {
        Automobil auto = new Automobil();

        auto.marka = "Audi";
        auto.godisteProizvodnje = 2020;

        auto.Prikazi();

        Console.ReadKey();
    }
}