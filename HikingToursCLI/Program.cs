using System.ComponentModel.Design;
using System.Globalization;

List<Tour> tours = [];

const string FilePath = "C:\\Users\\dan-egri.benjamin\\Desktop\\LinQDoga\\HikingToursCLI\\HikingToursCLI\\bin\\Debug\\tours.csv";
using StreamReader sr = new StreamReader(FilePath);
_ = sr.ReadLine();
while (!sr.EndOfStream)
{

    var tmp = sr.ReadLine().Split(',');

    tours.Add(new()
    {
        Nev = tmp[0],
        Hegyseg = tmp[1],
        Datum = DateTime.Parse(tmp[2]),
        Tav_km = float.Parse(tmp[3].Replace('.', ',')),
        Szint_m = int.Parse(tmp[4]),
        Letszam = int.Parse(tmp[5]),
        Vezeto = tmp[6]
    });
}

//1. feladat
var hanytura = tours.Count();
Console.WriteLine("1. feladat:Túrák száma: " + hanytura + " db");
Console.WriteLine();

//2. feladat
var osszeshanytura = tours.Sum(t => t.Letszam);
Console.WriteLine(" 2. feladat: Összes résztvevő " + osszeshanytura + " fő");
Console.WriteLine();

//3. feladat    
var leghosszabbTura = tours.Max(t => t.Tav_km);
Console.WriteLine(" 3. feladat: A leghosszabb túra: " + leghosszabbTura);
Console.WriteLine();
 
//4. feladat
var atlagosturahossz = tours.Average(t => t.Tav_km);
Console.WriteLine(" 4. feladat: Az átlagos táv: " + Math.Round(atlagosturahossz, 2) + " km");
Console.WriteLine();

//5. feladat
var vaneolyantura = tours.Any(t => t.Letszam > 30);  
Console.WriteLine($" 5. feladat:  {(vaneolyantura ? "Igen" : "Nem")} volt olyan túra, amelyen 30 főnél többen vettek részt ");
Console.WriteLine();

//6. feladat
var legfeljebb10kmturanev = tours.Where(t => t.Tav_km <= 10).Select(t => t.Nev).ToList(); 
var legfeljebb10kmturatavolsaguk = tours.Where(t => t.Tav_km <= 10).Select(t => t.Tav_km).ToList();
Console.WriteLine(" 6. feladat: A legfeljebb 10 km - es túrák:");
for (int i = 0; i < legfeljebb10kmturanev.Count; i++)
{
    Console.WriteLine($" {legfeljebb10kmturanev[i]} : {legfeljebb10kmturatavolsaguk[i]} km");
}

Console.WriteLine();

// 7.feladat

var hegysegkenti = tours.GroupBy(t => t.Hegyseg).Select(g => new
    {
        Hegyseg = g.Key,
        Darab = g.Count()
    })
    .OrderByDescending(x => x.Darab)
    .ThenBy(x => x.Hegyseg);

Console.WriteLine("7. feladat: Hegységenként a túrák száma:");

foreach (var item in hegysegkenti)
{
    Console.WriteLine($"{item.Hegyseg}: {item.Darab} db");
}

Console.WriteLine();

// 8.feladat

var turavezetokent = tours
    .GroupBy(t => t.Hegyseg)
    .Select(g => new
    {
        Hegyseg = g.Key,
        Letszam = g.Sum(t => t.Letszam)
    })
    .OrderByDescending(x => x.Letszam);

Console.WriteLine("8. feladat: Hegységenként a résztvevők száma:");

Console.WriteLine();

foreach (var item in turavezetokent)
{
    Console.WriteLine($"{item.Hegyseg}: {item.Letszam} fő");
}




