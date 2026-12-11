// version SuperMegaCalc
using System;

class App {
    static void Main() {
        Console.WriteLine("Калькулятор БЕМС");

        Console.Write("Введите первое число: ");
        int num1 = int.Parse(Console.ReadLine());

        Console.Write("Выберите операцию (+, -, *): ");
        string operation = Console.ReadLine();

        Console.Write("Введите второе число: ");
        int num2 = int.Parse(Console.ReadLine());

        switch (operation) {
            case "+":
                Console.WriteLine("Сумма: " + Add(num1, num2));
                break;
            case "-":
                Console.WriteLine("Разность: " + Subtract(num1, num2));
                break;
            case "*":
                Console.WriteLine("Произведение: " + Multiply(num1, num2));
                break;
            default:
                Console.WriteLine("Неизвестная операция.");
                break;
        }
    }

    static int Add(int a, int b) {
        return a + b;
    }

    static int Subtract(int a, int b) {
        return a - b;
    }

    static int Multiply(int a, int b) {
        return a * b;
    }
}
