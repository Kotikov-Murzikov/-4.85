
Console.Write("Введите n: ");
double n = Convert.ToDouble(Console.ReadLine());

double t;
t = n / 12;
double c2;
c2 = Math.Round(t, 0);
double c22;
c22 = n % 12;

double i;
i = c2 % 10;
double z;
z = c2 % 100;

double p = c22 % 10;
double o = c22 % 100;
/*double u;
u = i + p;
double y;
y = z + p;
/*double c222 = b - 1;
double c6;
c6 = t % 10;
double c9 = Math.Round(c6, 0);*/

if (i == 1 & c2 != 11)
{
    Console.WriteLine($"{c2} год.");
}
else if ((i == 2 || i == 3 || i == 4) & (z != 12 || z != 13 || z != 14))
{
    Console.WriteLine($"{c2} года.");
}
else
{
    Console.WriteLine($"{c2} лет.");
}

if (p == 1 & c22 != 11)
{
    Console.WriteLine($"{c22} месяц.");
}
else if (c22 == 0)
{
    Console.WriteLine($"Ровно.");
}
else if ((p == 2 || p == 3 || p == 4) & (o != 12 || o != 13 || o != 14))
{
    Console.WriteLine($"{c22} месяца.");
}
else
{
    Console.WriteLine($"{c22} месяцев.");
}