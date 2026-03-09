using System;

class Program
{
    static void Main(string[] args)
    {
        Console.Write("Cuantos términos de precisión desea: ");
        int n = int.Parse(Console.ReadLine());

        double suma = 0.0;
        int signo = 1;

        for (int i = 1; i <= n; i++)
        {
            int denominador = 2 * i - 1;

            suma += signo * (1.0 / denominador);

            signo *= -1;
        }

        double pi = 4 * suma;

        Console.WriteLine("pi = " + pi);
    }
}