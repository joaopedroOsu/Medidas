Console.Write("Entre com a medida (em metros):");
double metros = Convert.ToDouble(Console.ReadLine());
double km = metros / 1000;
double cm = metros * 100;

Console.Write($"{cm} cm");
Console.Write($"\n{metros} m");
Console.Write($"\n{km} km");