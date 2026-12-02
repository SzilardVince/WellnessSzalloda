using System.Net.WebSockets;
using System.Security.Cryptography.X509Certificates;
using WellnessSzalloda;
List<Foglalas> foglalasok = new List<Foglalas>();
Console.WriteLine("Adatok beolvasása a foglalasok.txt fájlból...");
Console.WriteLine("\n Rögzített szállodai foglalások:");
string[] sorok = File.ReadAllLines("foglalasok.txt");
foreach(string sor in sorok){
    Foglalas daraboltsor= new Foglalas(sor);
    Console.WriteLine(daraboltsor.ToString());
    foglalasok.Add(daraboltsor);

}
Console.WriteLine("\nÖsszesített statisztika:");
Console.WriteLine($"Szálloda teljes bevétele: {foglalasok.Sum(x => x.FizetendoOsszeg())} Ft");
Console.WriteLine($"Legrövidebb tartózkodás: {foglalasok.Min(x => x.EjszakakSzama)} éjszaka, leghosszabb tartózkodás: {foglalasok.Max(x => x.EjszakakSzama)} éjszaka");
Console.WriteLine($"Átlagos tartózkodási idő: {foglalasok.Average(x => x.EjszakakSzama):F1} éjszaka");
Console.WriteLine($"Legtöbbet fizető vendég: {foglalasok.OrderByDescending(x => x.FizetendoOsszeg()).First().VendegNev} ({foglalasok.OrderByDescending(x => x.FizetendoOsszeg()).First().FizetendoOsszeg()} Ft)");
Console.WriteLine($"Wellness csomagos foglalások száma: {foglalasok.Where(x => x.WellnessCsomag==true).Count()} db");
Console.WriteLine($"\nLAKOSZTALY foglalások:");
foreach(Foglalas jelenadat in foglalasok.Where(x => x.SzobaTipus != "STANDARD"))
{
    Console.WriteLine($"{jelenadat.VendegNev} ({jelenadat.EjszakakSzama} éjszaka)");
}
Console.WriteLine($"\nEldöntés:");
Console.WriteLine($"Volt 200 000 Ft feletti foglalás: {(foglalasok.Max(x => x.FizetendoOsszeg()) > 200000 ? "Igen" : "Nem")}");
