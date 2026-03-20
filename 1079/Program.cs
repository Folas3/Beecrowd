using System;
using System.Globalization;

class Program
{
    static void Main(string[] args)
    {
        int N = int.Parse(Console.ReadLine());

        for (int i = 0; i < N; i++)
        {
            string[] valores = Console.ReadLine().Split(' ');

            double A = double.Parse(valores[0], CultureInfo.InvariantCulture);
            double B = double.Parse(valores[1], CultureInfo.InvariantCulture);
            double C = double.Parse(valores[2], CultureInfo.InvariantCulture);

            double media = (A * 2 + B * 3 + C * 5) / 10;

            Console.WriteLine(media.ToString("F1", CultureInfo.InvariantCulture));
        }
    }
}