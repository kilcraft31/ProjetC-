using System.Diagnostics;

Console.WriteLine("Calcule de performance");

var sw = Stopwatch.StartNew();

for (int j = 0; j < 10; j++)
{
    // 50 millions d'itérations avec des calculs mathématiques pour simuler une charge de travail
    double sum = 1;
    for (int i = 0; i < 50_000_000; i++)
    {
        // cosinus et sinus
        sum += Math.Sin(i) + Math.Cos(i);
        // racine carrée
        sum += Math.Sqrt(i);
        // exponentielle et logarithme
        sum += Math.Exp(i % 10) + Math.Log(i + 1);
        // puissance
        sum += Math.Pow(i % 100, 3);
        // une opération simple pour éviter les optimisations du compilateur
        sum += 1.000000001;
    }
}

sw.Stop();
Console.WriteLine($"Temps de calcul: {sw.ElapsedMilliseconds} ms");