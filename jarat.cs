using System;
using System.Collections.Generic;
using System.Text;

namespace RepterApp
{
    internal class jarat
    {
         public string JaratSzam { get; set; }
        public string Legitarsasag { get; set; }
        string Celallomas { get; set; }
        public int TavolsagKm { get; set; }
        public int UtasokSzama { get; set; }
        public int JegyArEur { get; set; }
        public bool Pontos { get; set; }

        public jarat(string jaratSzam, string legitarsasag, string celallomas, int tavolsagKm, int utasokSzama, int jegyArEur, bool pontos)
        {
            JaratSzam = jaratSzam;
            Legitarsasag = legitarsasag;
            Celallomas = celallomas;
            TavolsagKm = tavolsagKm;
            UtasokSzama = utasokSzama;
            JegyArEur = jegyArEur;
            Pontos = pontos;
        }
        public override string ToString()
        {
            return$"{JaratSzam} - {Legitarsasag} -> {Celallomas} ({TavolsagKm} km) | Utasok: {UtasokSzama} fő | Ár: {JegyArEur} EUR";
        }
    }
}
