using System;

class Program
{
    static void Main()
    {
        double x = 0, y = 0, z = 0;
        double x1, y1, z1;

        double dx = 0, dy = 0, dz = 0; 

        double eps = 0.001;

        int iter = 0;
        int maxIter = 1000;

        do
        {
            x1 = (2 + 2 * y + z) / 4;
            y1 = 11 - 3 * x - 2 * z;
            z1 = (9 - x - 2 * y) / 3;

            dx = Math.Abs(x1 - x);
            dy = Math.Abs(y1 - y);
            dz = Math.Abs(z1 - z);

            x = x1;
            y = y1;
            z = z1;

            iter++;

            if (iter > maxIter)
            {
                Console.WriteLine("Нет сходимости!");
                return;
            }

        } while (Math.Max(Math.Max(dx, dy), dz) > eps);

        Console.WriteLine($"Якоби:");
        Console.WriteLine($"x = {x:F3}, y = {y:F3}, z = {z:F3}");
        Console.WriteLine($"Итераций: {iter}");
    }
}