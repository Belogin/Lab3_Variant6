using System;

class Program
{
    static double F(double x)
    {
        return x * x * x - 0.2 * x * x + 0.4 * x - 1.4;
    }

    static double F2(double x)
    {
        return 6.0 * x - 0.4;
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
