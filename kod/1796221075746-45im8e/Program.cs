using System;

class Knjiga
{
    public string naslov;
    public int brojStrana;
}
class Program
{
    static void Main(string[] args)
    {
        Knjiga[] knjige = new Knjiga[4];
        // Unos podataka za 4 knjige
        for (int i = 0; i < knjige.Length; i++)
        {
            knjige[i] = new Knjiga();
            Console.Write("Unesite naslov " + (i + 1) + ". knjige: ");
            knjige[i].naslov = Console.ReadLine();

            Console.Write("Unesite broj strana: ");
            knjige[i].brojStrana = int.Parse(Console.ReadLine());
        }
        Console.WriteLine("\n--- Spisak knjiga ---");
        int ukupnoStrana = 0;
        // Ispis podataka i sabiranje strana
        for (int i = 0; i < knjige.Length; i++)
        {
            Console.WriteLine(knjige[i].naslov + " - " + knjige[i].brojStrana + " strana");
            ukupnoStrana += knjige[i].brojStrana;
        }
        double prosek = (double)ukupnoStrana / knjige.Length;
        Console.WriteLine("\nProsečan broj strana: " + prosek);
        Console.ReadKey();
    }
}