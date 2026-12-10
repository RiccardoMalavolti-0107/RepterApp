using RepterApp;

List<jarat> jaratok = new List<jarat>();

foreach (var sor in File.ReadAllLines("jaratok.txt").Skip(1))
{
    var adatok = sor.Split('|');
    var jarat = new jarat(
        jaratSzam: adatok[0],
        legitarsasag: adatok[1],
        celallomas: adatok[2],
        tavolsagKm: int.Parse(adatok[3]),
        utasokSzama: int.Parse(adatok[4]),
        jegyArEur: int.Parse(adatok[5]),
        pontos: bool.Parse(adatok[6])
    );
    jaratok.Add(jarat);
}

foreach (var item in jaratok)
{
    if (item.Pontos == true && item.TavolsagKm <= 1000)
    {
        Console.WriteLine(item);
    }
}
Console.WriteLine("////////////////////////////////////////////////////////////////////////////////////////////////////////");
foreach (var item in jaratok.Select(j => j.Legitarsasag).Distinct())
{
    Console.WriteLine(item);
}
Console.WriteLine("////////////////////////////////////////////////////////////////////////////////////////////////////////");

foreach (var item in jaratok.OrderByDescending(j => j.UtasokSzama).Take(3))
{
    Console.WriteLine(item);
}
Console.WriteLine("////////////////////////////////////////////////////////////////////////////////////////////////////////");
