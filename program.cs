using System;

class Calculator
{
    public double Add(double a, double b)
    {
        return a + b;
    }

    public double Sub(double a, double b)
    {
        return a - b;
    }

    public double Mul(double a, double b)
    {
        return a * b;
    }

    public double Div(double a, double b)
    {
        if (b == 0)
            throw new DivideByZeroException("Ділення на нуль неможливе!");

        return a / b;
    }
}

class Program
{
    static void Main()
    {
        Calculator calc = new Calculator();

        try
        {
            Console.Write("Введіть перше число: ");
            double a = Convert.ToDouble(Console.ReadLine());

            Console.Write("Введіть друге число: ");
            double b = Convert.ToDouble(Console.ReadLine());

            Console.WriteLine("Оберіть операцію (+, -, *, /):");
            string op = Console.ReadLine();

            double result = 0;

            switch (op)
            {
                case "+":
                    result = calc.Add(a, b);
                    break;

                case "-":
                    result = calc.Sub(a, b);
                    break;

                case "*":
                    result = calc.Mul(a, b);
                    break;

                case "/":
                    result = calc.Div(a, b);
                    break;

                default:
                    throw new Exception("Невідома операція!");
            }

            Console.WriteLine("Результат: " + result);
        }
        catch (DivideByZeroException ex)
        {
            Console.WriteLine("Помилка: " + ex.Message);
        }
        catch (FormatException)
        {
            Console.WriteLine("Помилка: введено некоректне число!");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Помилка: " + ex.Message);
        }
    }
}