using System;

class Program
{
    static void Main()
    {
        while (true)
        {
            Console.WriteLine("введите два числа через пробел (или q для выхода):");
            string line = Console.ReadLine();
            if (line == "q") break;

            string[] parts = line.Split(' ');
            if (parts.Length < 2)
            {
                Console.WriteLine("ошибка: введите два числа через пробел");
                continue;
            }

            if (!double.TryParse(parts[0], out double a) || !double.TryParse(parts[1], out double b))
            {
                Console.WriteLine("ошибка: некорректные числа");
                continue;
            }

            Console.WriteLine("выберите операцию (+, -, *, /) (или q для выхода):");
            string op = Console.ReadLine();
            if (op == "q") break;

            if (op == "/" && b == 0)
            {
                Console.WriteLine("ошибка: деление на ноль");
                continue;
            }

            double result = 0;

            switch (op)
            {
                case "+": result = a + b; break;
                case "-": result = a - b; break;
                case "*": result = a * b; break;
                case "/": result = a / b; break;
            }

            Console.WriteLine("Результат: " + result);
            Console.WriteLine();
        }
    }
}

