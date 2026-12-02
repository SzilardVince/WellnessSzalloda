using WellnessSzalloda;
List<Foglalas> foglalasok = new List<Foglalas>();
Console.WriteLine("Adatok beolvasása a foglalasok.txt fájlból...");
Console.WriteLine("\n Rögzített szállodai foglalások:");
string[] sorok = File.ReadAllLines("foglalasok.txt");
foreach(string sor in sorok){
    Foglalas daraboltsor= new Foglalas(sor);
    Console.WriteLine(daraboltsor.ToString());

}
Console.WriteLine("Összesített statisztika:");