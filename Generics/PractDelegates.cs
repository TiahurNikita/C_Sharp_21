using System;
using System.Collections.Generic;
using System.Text;

namespace C_Sharp_21.Generics
{
    internal class PractDelegates
    {
        delegate void MessagePrinter(String message);

        public void Run()
        {
            Predicate<int>[] tests = [
                IsOdd,
                IsEven,
                IsFibonacci,
                IsPrime,
             ];
            Console.Write("Введіть число: ");
            int number = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Результати перевірок: ");
            foreach (var test in tests) {
                Console.WriteLine($"{test.Method.Name}: {test(number)}");
            }
        }

        private bool IsOdd(int number) => number % 2 != 0;
        private bool IsEven(int number) => number % 2 == 0;
        private bool IsFibonacci(int number)
        {
            if (number <= 0) return false;
            int a = 1, b = 1;
            while (a <= number)
            {
                if (a == number) return true;
                (a, b) = (b, a + b);
            }
            return false;
        }

        private bool IsPrime(int number)
        {
            if (number < 2) return false;
            if (number == 2) return true;
            for(int i=2; i<=Math.Sqrt(number); i++){ 
                if(number%i == 0) return false;
            }
            return true;
        }


        public void Task1()
        {
            MessagePrinter[] printers = [PrintLower, PrintUpper];
            String message = "Hello world!";
            Console.WriteLine($"Зареєстровано принтерів: {printers.Length}");
            Console.WriteLine("Який використати?");
            int choice = Convert.ToInt32(Console.Read() - '0');
            if (choice <= printers.Length && choice >= 1) printers[choice - 1](message);
            else Console.WriteLine("Incorrect input argument");
        }

        private void PrintUpper(String message) => Console.WriteLine(message.ToUpper());
        private void PrintLower(String message) => Console.WriteLine(message.ToLower());
    }
}
/*
Створіть додаток, що відображає текстове повідомлення. 
Використовуйте механізм делегатів. Делегат повинен повертати 
void і приймати один параметр типу string (текст повідомлення). 
Для тестування додатка створіть різні методи для виклику через делегат.

Створіть додатки для виконання арифметичних операцій. Підтримувані операції:
Перевірка числа на парність;
Перевірка числа на непарність;
Перевірка чи є число простим;
Перевірка чи є число числом Фібоначчі.
Обов'язково використовуйте делегат типу Predicate.
 */