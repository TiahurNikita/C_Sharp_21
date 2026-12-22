using System;
using System.Collections.Generic;
using System.Text;

namespace C_Sharp_21.HW
{
    internal class HW_20_12
    {
        public void Run()
        {
            //Task1();
            //Task2();
            Task4();
        }

        delegate int StringCount(string str);

        private void Task4()
        {
            Console.WriteLine("Task 4");
            string str = "hello світ! I люблю programming.";
            Console.WriteLine(str);
            StringCount[] operations = [ CountVowels, CountConsonants, CountSymbols];
            foreach(StringCount op in operations)
                Console.WriteLine($"{op.Method.Name}: {op(str)}");
        }

        private int CountVowels(string str)
        {
            int cnt = 0;
            char[] vowels = ['a', 'o', 'u', 'e', 'i',
            'а', 'я', 'у', 'ю', 'і', 'ї', 'и', 'е', 'є', 'о'];
            foreach (char c in str) { 
                if(vowels.Contains(char.ToLower(c))) cnt++;
            }
            return cnt;
        }

        private int CountConsonants(string str)
        {
            int cnt = 0;
            foreach(char s in str) if (char.IsLetter(s)) cnt++;
            cnt -= CountVowels(str);
            return cnt;
        }

        private int CountSymbols(string str) => str.Length;

        private void Task2()
        {
            Console.WriteLine("Task 2");
            Action showTime = () => Console.WriteLine($"Time: {DateTime.Now:HH:mm:ss}");
            Action showDate = () => Console.WriteLine($"Date: {DateTime.Today:dd.MM.yyyy}");
            Action showDayOfWeek = () => Console.WriteLine($"DayOfWeek: {DateTime.Today.DayOfWeek}");
            showTime();
            showDate();
            showDayOfWeek();

            Predicate<(double a, double b, double c)> triangleExists = (val) =>
            {
                return (val.a + val.b > val.c) 
                && (val.a + val.c > val.b) 
                && (val.b + val.c > val.a) && 
                val.a > 0 && val.b > 0 && val.c>0;
            };

            Predicate<(double a, double b)> rectangleExists = (val) => val.a > 0 && val.b>0;

            Func<double, double, double, double> triangleArea = (a, b, c) =>
            {
                if (!triangleExists((a, b, c)))
                    throw new ArgumentException("This triangle cannot exist.");
                double p = (a + b + c) / 2.0;
                return Math.Sqrt(p*(p-a)*(p-b)*(p-c));
            };

            Func<double, double, double> rectangleArea = (a, b) =>
            {
                if (!rectangleExists((a, b)))
                    throw new ArgumentException("This rectangle cannot exist.");
                return a*b;
            };
            Console.WriteLine($"Area of triangle with params 3, 4, 5: {triangleArea(3.0, 4.0, 5.0):F2}");
            Console.WriteLine($"Area of triangle with params 2.4, 7.3, 6.4: {triangleArea(2.4, 7.3, 6.4):F2}");
            Console.WriteLine($"Area of rectangle with params 4.5, 4: {rectangleArea(4.5, 4.0):F2}");
        }

        delegate bool NumberProperty(int el);

        private void Task1()
        {
            Console.WriteLine("Task 1");
            int[] arr = [5, 4, 2, 23, 55, 19, 56, 79, 13, 64];
            PrintArr(arr);
            int[] odd = FilterArr(IsOdd, arr);
            int[] even = FilterArr(IsEven, arr);
            int[] prime = FilterArr(IsPrime, arr);
            int[] fibonacci = FilterArr(IsFibonacci, arr);
            Console.Write("Odd: "); PrintArr(odd);
            Console.Write("Even: "); PrintArr(even);
            Console.Write("Prime: "); PrintArr(prime);
            Console.Write("Fibonacci: "); PrintArr(fibonacci);
        }

        private void PrintArr(int[] arr)
        {
            foreach(int a in arr) Console.Write($"{a} ");
            Console.WriteLine();
        }

        private int[] FilterArr(NumberProperty prop, params int[] arr)
        {
            int cnt = 0;
            foreach (int i in arr) {
                if (prop(i)) cnt++;
            }
            int[] res = new int[cnt];
            int n_i=0;
            foreach (int i in arr)
            {
                if (prop(i)) { res[n_i] = i;  n_i++; }
            }
            return res;
        }

        private bool IsOdd(int number) => number % 2 != 0;
        private bool IsEven(int number) => number % 2 == 0;
        private bool IsFibonacci(int number)
        {
            if (number <= 0) return false;
            long a = 1, b = 1;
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
            if (number % 2 == 0) return false;
            for (int i = 3; i <= Math.Sqrt(number); i+=2)
            {
                if (number % i == 0) return false;
            }
            return true;
        }
    }
}
