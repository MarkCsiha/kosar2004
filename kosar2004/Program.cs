using System.Text;

const string SrcPath = "C:\\Users\\csiha.mark\\Desktop\\ACB LIGA\\kosar2004\\kosar2004\\data\\eredmenyek.csv";

List<Merkozes> merkozesek = new List<Merkozes>();

using StreamReader sr = new StreamReader(SrcPath, Encoding.UTF8);
_ = sr.ReadLine(); // fejlec

while (!sr.EndOfStream)
{
    merkozesek.Add(new Merkozes(sr.ReadLine()!.Split(';'))); 
}

Console.WriteLine($"Mérkőzések száma: {merkozesek.Count}");

Console.WriteLine("\n3. feladat:");
int cRMhazai = merkozesek.Count(m => m.HazaiCsapat == "Real Madrid");
Console.WriteLine($"RM hazai: {cRMhazai}");
int cCRMidegen = merkozesek.Count(m => m.IdegenCsapat == "Real Madrid");
Console.WriteLine($"RM idegen: {cCRMidegen}");

Console.WriteLine("\n4. feladat: ");
bool voltDontetlen = merkozesek.Any(m => m.HazaiPont == m.IdegenPont);
Console.WriteLine($"{(voltDontetlen ? "VOLT" : "Nem volt")}");

string barcaNeve = merkozesek
    .First(m => m.HazaiCsapat.Contains("Barcelona")).HazaiCsapat;
Console.WriteLine($"{barcaNeve}");

Console.WriteLine("\n6. feladat");
var nov14meccsek = merkozesek.Where(m => m.Idopont == DateOnly.Parse("2004-11-21"));

foreach (var m in nov14meccsek)
{
    Console.WriteLine($"\t{m}");
}

Console.WriteLine("\n7. feladat: 20-nál többet látogatott stadionok");
var slStadionok = merkozesek.GroupBy(m => m.Helyszin)
                            .Where(g => g.Count() > 20);

foreach (var g in slStadionok)
{
    Console.WriteLine($"\t{g.Key} : ({g.Count()})");
}
