using System;
using System.Collections.Generic;
using System.Text;

namespace WellnessSzalloda
{
    public class Foglalas
    {
       public string VendegNev { get; set; }
        public string SzobaTipus { get; set; }
        public int EjszakakSzama { get; set; }
        public int VendegekSzama { get; set; }
        public bool WellnessCsomag { get; set; }






        public Foglalas(string sor)
        { string[] adatok = sor.Split(';');
            VendegNev = adatok[0];
            SzobaTipus = adatok[1];
            EjszakakSzama = int.Parse(adatok[2]);
            VendegekSzama = int.Parse(adatok[3]);
            WellnessCsomag = bool.Parse(adatok[4]);
        }
        public int FizetendoOsszeg()
        {
           int vegoszeg=0;
            if (SzobaTipus == "STANDARD")
            {
                vegoszeg += 22000 * EjszakakSzama;
            }
            else
            {
                vegoszeg += 38000 * EjszakakSzama;
            }
            if (WellnessCsomag)
            {
                vegoszeg += 1500 * EjszakakSzama * VendegekSzama;
            }
            if (EjszakakSzama >= 5)
            {
                vegoszeg += ((int)(0.9*vegoszeg));
            }
            return vegoszeg;
        }
        public override string ToString()
        {
            return $"{VendegNev} ({SzobaTipus}): {EjszakakSzama} éjszaka, {VendegekSzama} fő [{(WellnessCsomag ? "Wellnessel" : "Wellness nélkül")}] - Fizetendő: {FizetendoOsszeg()} Ft";
        }
    }
}
