using RepterApp;

List<Jarat> jaratok = new List<Jarat>();

foreach (var sor in File.ReadAllLines("jaratok.txt").Skip(1))
{
    if (string.IsNullOrWhiteSpace(sor))
    {
        continue;
    }

    var adatok = sor.Split('|');
    var jarat = new Jarat(
        jaratSzam: adatok[0].Trim(),
        legitarsasag: adatok[1].Trim(),
        celallomas: adatok[2].Trim(),
        tavolsagKm: int.Parse(adatok[3].Trim()),
        utasokSzama: int.Parse(adatok[4].Trim()),
        jegyArEur: int.Parse(adatok[5].Trim()),
        pontos: bool.Parse(adatok[6].Trim())
    );
    jaratok.Add(jarat);
}

Console.WriteLine(jaratok.Count);
Console.WriteLine("////////////////////////////////////////////////////////////////////////////////////////////////////////");

int szamlalo = jaratok.Count(j => j.Pontos && j.TavolsagKm >= 1000);
Console.WriteLine(szamlalo);
Console.WriteLine("////////////////////////////////////////////////////////////////////////////////////////////////////////");

string egyediLegitarsasagok = string.Join(", ", jaratok.Select(j => j.Legitarsasag).Distinct());
Console.WriteLine(egyediLegitarsasagok);
Console.WriteLine("////////////////////////////////////////////////////////////////////////////////////////////////////////");

foreach (var item in jaratok.OrderByDescending(j => j.UtasokSzama).Take(3))
{
    Console.WriteLine(item);
}
Console.WriteLine("////////////////////////////////////////////////////////////////////////////////////////////////////////");

Console.WriteLine(jaratok.Sum(j => j.UtasokSzama));
Console.WriteLine("////////////////////////////////////////////////////////////////////////////////////////////////////////");
Console.WriteLine(Math.Round(jaratok.Average(j => j.JegyArEur), 1));
Console.WriteLine("////////////////////////////////////////////////////////////////////////////////////////////////////////");
Console.WriteLine(jaratok.Max(j => j.TavolsagKm));
Console.WriteLine(jaratok.Min(j => j.TavolsagKm));
Console.WriteLine("////////////////////////////////////////////////////////////////////////////////////////////////////////");

var legdragabb = jaratok.OrderByDescending(j => j.JegyArEur).First();
Console.WriteLine($"{legdragabb.JaratSzam} - {legdragabb.Celallomas} - {legdragabb.JegyArEur} EUR");

var legkevesebbUtas = jaratok.OrderBy(j => j.UtasokSzama).First();
Console.WriteLine($"{legkevesebbUtas.JaratSzam} - {legkevesebbUtas.Legitarsasag} - {legkevesebbUtas.UtasokSzama} fő");

var af807 = jaratok.FirstOrDefault(j => j.JaratSzam == "AF-807");
if (af807 != null)
{
    Console.WriteLine($"{af807.Legitarsasag} - {af807.Celallomas} - {af807.UtasokSzama} fő");
}

var elsoKesettWizz = jaratok.FirstOrDefault(j => j.Legitarsasag == "WizzAir" && !j.Pontos);
if (elsoKesettWizz != null)
{
    Console.WriteLine($"{elsoKesettWizz.JaratSzam} - {elsoKesettWizz.Celallomas}");
}
Console.WriteLine("////////////////////////////////////////////////////////////////////////////////////////////////////////");

bool vanLegalabb200Utas = jaratok.Any(j => j.UtasokSzama >= 200);
Console.WriteLine(vanLegalabb200Utas ? "Igen" : "Nem");

bool mindenTav500Felett = jaratok.All(j => j.TavolsagKm > 500);
Console.WriteLine(mindenTav500Felett ? "Igen" : "Nem");

List<string> celallomasok = jaratok.Select(j => j.Celallomas).ToList();
bool szerepelBecs = celallomasok.Contains("Bécs");
Console.WriteLine(szerepelBecs ? "Szerepel" : "Nem szerepel"); //asd