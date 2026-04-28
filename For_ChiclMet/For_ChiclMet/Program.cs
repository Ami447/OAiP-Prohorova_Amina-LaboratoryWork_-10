using System;

class Interpolation
{
    static void Main()
    {
        double[] x = { 5, 6, 7 };
        double[] y = { Function(5), Function(6), Function(7) };
        double a = 5.5;

        Console.WriteLine("Значение функции f({0}) = {1:F6}", a, Function(a));
        Console.WriteLine("Полином Лагранжа: {0:F6}", Lagrange(x, y, a));
        Console.WriteLine("1-я формула Ньютона: {0:F6}", NewtonForward(x, y, a));
        Console.WriteLine("2-я формула Ньютона: {0:F6}", NewtonBackward(x, y, a));
    }
    static double Function(double x)
    {
        double num = x * x + Math.Cos(x);
        double den = x * x * x + 1;
        return num / den;
    }
    static double Lagrange(double[] x, double[] y, double a)
    {
        int n = x.Length;
        double result = 0;
        for (int i = 0; i < n; i++)
        {
            double term = y[i];
            for (int j = 0; j < n; j++)
                if (j != i)
                    term *= (a - x[j]) / (x[i] - x[j]);
            result += term;
        }
        return result;
    }
    static double NewtonForward(double[] x, double[] y, double a)
    {
        int n = x.Length;
        double h = x[1] - x[0];
        double[,] diff = new double[n, n];

        for (int i = 0; i < n; i++)
        {
            diff[i, 0] = y[i];
        }

        for (int j = 1; j < n; j++)
        {
            for (int i = 0; i < n - j; i++)
            {
                diff[i, j] = diff[i + 1, j - 1] - diff[i, j - 1];
            }
        }

        double result = diff[0, 0];
        double fact = 1;
        double mult = 1;

        for (int i = 1; i < n; i++)
        {
            mult *= (a - x[i - 1]);
            fact *= i;
            result += diff[0, i] * mult / (fact * Math.Pow(h, i));
        }

        return result;
    }
    static double NewtonBackward(double[] x, double[] y, double a)
    {
        int n = x.Length;
        double h = x[1] - x[0];
        double[,] diff = new double[n, n];

        for (int i = 0; i < n; i++)
        {
            diff[i, 0] = y[i];
        }

        for (int j = 1; j < n; j++)
        {
            for (int i = 0; i < n - j; i++)
            {
                diff[i, j] = diff[i + 1, j - 1] - diff[i, j - 1];
            }
        }

        double result = diff[n - 1, 0];
        double fact = 1;
        double mult = 1;

        for (int i = 1; i < n; i++)
        {
            mult *= (a - x[n - i]);
            fact *= i;
            result += diff[n - 1 - i, i] * mult / (fact * Math.Pow(h, i));
        }

        return result;
    }
}