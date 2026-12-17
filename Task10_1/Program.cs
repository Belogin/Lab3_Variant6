using System;

class Program
{
    static double F(double x)
    {
        return 1.0 / Math.Tan(1.08 * x) - x * x;
    }

    static double F2(double x)
    {
        return 2.0 * 1.08 * 1.08 * Math.Cos(1.08 * x) / Math.Pow(Math.Sin(1.08 * x), 3) - 2.0;
    }

    static void Main()
    {
        Console.Write("Введите a: ");
        double a = Convert.ToDouble(Console.ReadLine());
        Console.Write("Введите b: ");
        double b = Convert.ToDouble(Console.ReadLine());
        Console.Write("Введите eps: ");
        double eps = Convert.ToDouble(Console.ReadLine());

        double xn, x0;
        if (F(a) * F2(a) < 0)
        {
            xn = b;
            x0 = a;
        }
        else
        {
            xn = a;
            x0 = b;
        }

        double x1, diff;
        do
        {
            x1 = x0 - (xn - x0) / (F(xn) - F(x0)) * F(x0);
            diff = Math.Abs(x1 - x0);
            x0 = x1;
        }
        while (diff >= eps);

        Console.WriteLine($"x = {x1:F4}");
    }
}
