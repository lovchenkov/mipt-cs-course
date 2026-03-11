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
            double a = double.Parse(parts[0]);
            double b = double.Parse(parts[1]);

            Console.WriteLine("выберите операцию (+, -, *, /) (или q для выхода):");
            string op = Console.ReadLine();
            if (op == "q") break;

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
