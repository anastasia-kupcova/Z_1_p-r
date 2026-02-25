using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Zadanie_1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // 1. Нечётные числа от 11 до 20
            Console.WriteLine("1. Нечётные числа от 11 до 20:");
            for (int i = 11; i <= 20; i++)
            {
                if (i % 2 != 0)
                    Console.Write(i + " ");
            }
            Console.WriteLine("\n");

            // 2. Числа кратные 3 от 1 до 100
            int count = 0;
            for (int i = 1; i <= 100; i++)
                if (i % 3 == 0)
                    count++;
            Console.WriteLine($"2. Чисел кратных 3 от 1 до 100: {count}\n");

            // 3. Квадрат числа
            Console.Write("3. Введите число: ");
            if (double.TryParse(Console.ReadLine(), out double num))
                Console.WriteLine($"Квадрат числа {num} = {num * num}\n");

            // 4. Степени двойки до 1000
            Console.WriteLine("4. Степени двойки до 1000:");
            for (int i = 1; i <= 1000; i *= 2)
                Console.Write(i + " ");
            Console.WriteLine("\n");

            // 5. Запрос пароля
            Console.WriteLine("5. Запрос пароля");
            int correctPassword = 12345;
            int userInput;
            Console.WriteLine("Введите пароль (целое число):");
            do
            {
                Console.Write("Пароль: ");
                while (!int.TryParse(Console.ReadLine(), out userInput))
                    Console.Write("Ошибка! Введите целое число: ");
                if (userInput != correctPassword)
                    Console.WriteLine("Неверный пароль! Попробуйте снова.");
            }
            while (userInput != correctPassword);
            Console.WriteLine("Доступ разрешён!");

            // 6. Сумма квадратов цифр
            Console.Write("6. Введите число для суммы квадратов цифр: ");
            string input = Console.ReadLine();
            if (int.TryParse(input, out int number))
            {
                int sum = 0, n = Math.Abs(number);
                while (n > 0)
                {
                    int d = n % 10;
                    sum += d * d;
                    n /= 10;
                }
                Console.WriteLine($"Сумма квадратов цифр = {sum}");
            }
        }
    }
}
