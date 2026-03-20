using System;

class Program
{
    static void Main(string[] args)
    {
        int N = int.Parse(Console.ReadLine());

        for (int i = 2; i <= N; i += 2)
        {
            int quadrado = i * i;
            Console.WriteLine(i + "^2 = " + quadrado);
        }
    }
}