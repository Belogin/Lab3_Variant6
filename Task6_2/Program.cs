using System;

class Program
{
    static double F(double x)
    {
        return x * x * x - 0.2 * x * x + 0.4 * x - 1.4;
    }

    static void Main()
    {
        Console.Write("Введите a: ");
        double a = Convert.ToDouble(Console.ReadLine());
        Console.Write("Введите b: ");
        double b = Convert.ToDouble(Console.ReadLine());
        Console.Write("Введите eps: ");
        double eps = Convert.ToDouble(Console.ReadLine());

        do
        {
            double c = (a + b) / 2;

            if (F(a) * F(c) < 0)
                b = c;
            else
                a = c;
        }
        while (b - a > eps);

        double x = (a + b) / 2;
        double delta = (b - a) / 2;

        Console.WriteLine($"x = {x:F4}");
        Console.WriteLine($"delta = {delta:F5}");
    }
}
