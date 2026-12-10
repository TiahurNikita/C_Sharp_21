using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C_Sharp_21.Types
{
    internal class Pract3
    {
        public void Run()
        {
            //Task1();
            Task2();
        }
        private void Task1()
        {
            Console.WriteLine("How many numbers in series?");
            int n = Convert.ToInt32(Console.ReadLine()!);
            Console.Write("Odd numbers: ");
            Console.WriteLine(String.Join(' ', Generators.OddNumbers.Generate(n)));
            Console.Write("Even numbers: ");
            Console.WriteLine(String.Join(' ', Generators.EvenNumbers.Generate(n)));
            Console.Write("Primes: ");
            Console.WriteLine(String.Join(' ', Generators.Primes.Generate(n)));
            Console.Write("Fibonacci numbers: ");
            Console.WriteLine(String.Join(' ', Generators.FibonacciNumbers.Generate(n)));
        }

        private void Task2()
        {
            Console.WriteLine("How many lines in figure?");
            int n = Convert.ToInt32(Console.ReadLine()!);
            Console.WriteLine("Select figure: ");
            var values = Enum.GetValues(typeof(Figures.Forms));
            foreach(var i in values)
            {
                Console.Write((int)i);
                Console.Write(": ");
                Console.WriteLine(i.ToString());
            }
            var el = Convert.ToInt32(Console.ReadLine()!);

            switch ((Figures.Forms)el)
            {
                case Figures.Forms.Triangle:
                    Console.WriteLine("Triangle: ");
                    Figures.Triangle.Print(n);
                    break;
                case Figures.Forms.Square:
                    Console.WriteLine("Square: ");
                    Figures.Square.Print(n);
                    break;
                case Figures.Forms.Rectangle:
                    Console.WriteLine("Rectangle: ");
                    Figures.Rectangle.Print(n, n + 5);
                    break;
                default:
                    Console.WriteLine("Unknown figure");
                    break;
            }
        }
    }
}

namespace C_Sharp_21.Generators
{
    public class OddNumbers
    {
        public static int[] Generate(int count) {
            var res = new int[count];
            for(int i=0; i<count; i++)
            {
                res[i] = 2*i + 1;
            }
            return res;
        }
    }
    public class EvenNumbers
    {
        public static int[] Generate(int count)
        {
            var res = new int[count];
            for (int i = 1; i <= count; i++)
            {
                res[i-1] = 2 * i;
            }
            return res;
        }
    }

    public class FibonacciNumbers
    {
        public static int[] Generate(int count)
        {
            var res = new int[count];
            int a = 0, b = 1;
            for (int i = 0; i < count; i++)
            {
                res[i] = a;
                (a,b) = (b,a + b);
            }
            return res;
        }
    }

    public class Primes
    {
        private static bool IsPrime(int n)
        {
            if (n <= 1) return false;
            for(int i=2; i<=Math.Sqrt(n); i++)
            {
                if(n%i==0) return false;
            }
            return true;
        }
        public static int[] Generate(int count)
        {
            var res = new int[count];
            int c = 0, num = 2;
            while (c != count)
            {
                if (IsPrime(num))
                { 
                    res[c] = num;
                    c++;
                }
                num++;
            }
            return res;
        }
    }
}

namespace C_Sharp_21.Figures
{
    public enum Forms
    {
        Triangle,
        Square,
        Rectangle
    }
    public class Triangle
    {
        public static void Print(int lines)
        {
            for (int i = 0; i < lines; i++) {
                StringBuilder sb = new();
                sb.Append(new String(' ', (lines - i) - 1));
                sb.Append(new String('*', 2 * i + 1));
                Console.WriteLine(sb.ToString());
            }
        }
    }

    public class Square
    {
        public static void Print(int lines)
        {
            for (int i = 0; i < lines; i++)
            {
                Console.WriteLine(new String('*', lines));
            }
        }
    }

    public class Rectangle
    {
        public static void Print(int rows, int lines)
        {
            for (int i = 0; i < rows; i++)
            {
                Console.WriteLine(new String('*', lines));
            }
        }
    }
}