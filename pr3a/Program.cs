using System;

namespace calculator_c_sharp
{
    class Program
    {
        static void Main(string[] args)
        {
            string value;
            do
            {
                Console.WriteLine("Выберите тип операции:");
                Console.WriteLine("1 - 1 задание");
                Console.WriteLine("2 - 2 задание");
                Console.WriteLine("3 - 3 задание");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        BasicOperations();
                        break;
                    case "2":
                        AdvancedOperations();
                        break;
                    case "3":
                        QuadraticEquation();
                        break;
                    default:
                        Console.WriteLine("Неправильный выбор");
                        break;
                }

                Console.Write("Вы хотите продолжить?(y/n):");
                value = Console.ReadLine();
            }
            while (value == "y" || value == "Y");
        }

        static void BasicOperations()
        {
            int res;
            Console.Write("Введите первое число:");
            int num1 = Convert.ToInt32(Console.ReadLine());
            Console.Write("Введите второе число:");
            int num2 = Convert.ToInt32(Console.ReadLine());
            Console.Write("Введите символ(/,+,-,*):");
            string symbol = Console.ReadLine();

            switch (symbol)
            {
                case "+":
                    res = num1 + num2;
                    Console.WriteLine("Сумма:" + res);
                    break;
                case "-":
                    res = num1 - num2;
                    Console.WriteLine("Вычитание:" + res);
                    break;
                case "*":
                    res = num1 * num2;
                    Console.WriteLine("Произведение:" + res);
                    break;
                case "/":
                    if (num2 == 0)
                    {
                        Console.WriteLine("Ошибка: деление на ноль!");
                    }
                    else
                    {
                        res = num1 / num2;
                        Console.WriteLine("Деление:" + res);
                    }
                    break;
                default:
                    Console.WriteLine("Неправильный ввод");
                    break;
            }
        }

        static void AdvancedOperations()
        {
            Console.Write("Выберите операцию (^ - степень, sqrt - корень, % - остаток):");
            string operation = Console.ReadLine();

            switch (operation)
            {
                case "^":
                    Console.Write("Введите число:");
                    double baseNum = Convert.ToDouble(Console.ReadLine());
                    Console.Write("Введите степень:");
                    double exponent = Convert.ToDouble(Console.ReadLine());
                    double powerResult = Math.Pow(baseNum, exponent);
                    Console.WriteLine($"Результат: {baseNum} ^ {exponent} = {powerResult}");
                    break;

                case "sqrt":
                    Console.Write("Введите число для извлечения корня:");
                    double sqrtNum = Convert.ToDouble(Console.ReadLine());
                    if (sqrtNum < 0)
                    {
                        Console.WriteLine("Ошибка: нельзя извлечь корень из отрицательного числа!");
                    }
                    else
                    {
                        double sqrtResult = Math.Sqrt(sqrtNum);
                        Console.WriteLine($"Квадратный корень из {sqrtNum} = {sqrtResult}");
                    }
                    break;

                case "%":
                    Console.Write("Введите первое число:");
                    int num1 = Convert.ToInt32(Console.ReadLine());
                    Console.Write("Введите второе число:");
                    int num2 = Convert.ToInt32(Console.ReadLine());
                    if (num2 == 0)
                    {
                        Console.WriteLine("Ошибка: деление на ноль!");
                    }
                    else
                    {
                        int remainder = num1 % num2;
                        Console.WriteLine($"Остаток от деления {num1} на {num2} = {remainder}");
                    }
                    break;

                default:
                    Console.WriteLine("Неправильная операция");
                    break;
            }
        }

        static void QuadraticEquation()
        {
            Console.WriteLine("Решение квадратного уравнения ax^2 + bx + c = 0");
            Console.Write("Введите коэффициент a:");
            double a = Convert.ToDouble(Console.ReadLine());
            Console.Write("Введите коэффициент b:");
            double b = Convert.ToDouble(Console.ReadLine());
            Console.Write("Введите коэффициент c:");
            double c = Convert.ToDouble(Console.ReadLine());

            if (a == 0)
            {
                Console.WriteLine("Это не квадратное уравнение (a не может быть равно 0)");
                return;
            }

            double discriminant = b * b - 4 * a * c;
            Console.WriteLine($"Дискриминант D = {discriminant}");

            if (discriminant > 0)
            {
                double x1 = (-b + Math.Sqrt(discriminant)) / (2 * a);
                double x2 = (-b - Math.Sqrt(discriminant)) / (2 * a);
                Console.WriteLine($"Уравнение имеет два корня:");
                Console.WriteLine($"x1 = {x1}");
                Console.WriteLine($"x2 = {x2}");
            }
            else if (discriminant == 0)
            {
                double x = -b / (2 * a);
                Console.WriteLine($"Уравнение имеет один корень:");
                Console.WriteLine($"x = {x}");
            }
            else
            {
                Console.WriteLine("Уравнение не имеет действительных корней");
            }
        }
    }
}