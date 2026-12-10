using System;

class Program
{
    static void Main()
    {
        //Исходные данные (Вариант 6):
        double[] x = { 0, Math.PI / 4, Math.PI / 2, 3 * Math.PI / 4, Math.PI };
        double[] y = { 0, 0.7071, 1.0000, 0.7071, 0 };
        double x_val = Math.PI / 8;

        //Метод Лагранжа
        double p_lagrange = Lagrange(x, y, x_val);
        Console.WriteLine("Метод Лагранжа");
        Console.WriteLine($"P(π/8) = {p_lagrange:F6}");

        //Метод Ньютона
        double p_newton = Newton(x, y, x_val);
        Console.WriteLine("\nМетод Ньютона:");
        Console.WriteLine($"P(π/8) = {p_newton:F6}");

        //Проверка: точное значение sin(π/8)
        Console.WriteLine($"\nТочное значение sin(π/8) = {Math.Sin(x_val):F6}");
    }

    // Метод Лагранжа
    static double Lagrange(double[] x, double[] y, double x_val)
    {
        int n = x.Length;
        double result = 0;

        for (int i = 0; i < n; i++)
        {
            double Li = 1;
            for (int j = 0; j < n; j++)
            {
                if (j != i)
                {
                    Li *= (x_val - x[j]) / (x[i] - x[j]);
                }
            }
            result += y[i] * Li;
        }

        return result;
    }

    // Метод Ньютона (для равноотстоящих узлов)
    static double Newton(double[] x, double[] y, double x_val)
    {
        int n = x.Length;
        double h = x[1] - x[0]; // шаг = π/4
        double q = (x_val - x[0]) / h;

        // Копируем y в массив delta
        double[] delta = new double[n];
        for (int i = 0; i < n; i++)
        {
            delta[i] = y[i];
        }

        double result = delta[0]; // y_0
        double q_factor = 1;

        for (int order = 1; order < n; order++)
        {
            // Считаем разности текущего порядка
            for (int i = 0; i < n - order; i++)
            {
                delta[i] = delta[i + 1] - delta[i];
            }

            // Если разность стала 0, дальше считать не нужно
            if (delta[0] == 0)
            {
                break;
            }

            // Коэффициент q(q-1)...(q-order+1) / order!
            q_factor *= (q - order + 1) / order;
            result += delta[0] * q_factor;
        }

        return result;
    }
}
