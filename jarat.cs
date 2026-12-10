using System;
using System.Collections.Generic;
using System.Text;

namespace RepterApp
{
    internal class jarat
    {
        string JaratSzam { get; set; }
        string Legitarsasag { get; set; }
        string Celallomas { get; set; }
        int TavolsagKm { get; set; }
        int UtasokSzama { get; set; }
        int JegyArEur { get; set; }
        bool Pontos { get; set; }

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
