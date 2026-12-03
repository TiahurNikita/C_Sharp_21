using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C_Sharp_21.Types
{
    internal class Pract1
    {

        public void Start()
        {
            //StartTask1();
            //StartTask2();
            StartTask3();
            City city = new()
            {
                Name = "Niko",
                Country = "UA",
                Citizens = 500_000,
                //PhonePrefix = "+380512",
                Districts = ["Central", "Ingul"]
            };
        }

        class City
        {
            public String Name { get; set; } = "The City";
            public String Country { get; set; } = "The Country";
            public long Citizens { get; set; } = 100_000_000;
            public String PhonePrefix { get; set; } = "+380";
            public String[] Districts { get; set; } = { "Tairovo", "Poskot" };
        }

        public void StartTask3()
        {
            Console.Write("Task 3: Enter array size (10-default): ");
            Random rnd = new();
            int num = Convert.ToInt32(Console.ReadLine());
            int[] arr = new int[num];
            if (num <= 0) num = 10;
            for (int i = 0; i < num; i++)
            {
                arr[i] = rnd.Next(100);
            }
            Console.WriteLine($"Data: {String.Join(", ", arr)}");
            Console.WriteLine("+/- to Sort ASC/DESC");
            ConsoleKeyInfo c = Console.ReadKey(true);
            if (c.KeyChar == '+')
            {
                SortAsc(arr);
                Console.WriteLine($"ASC: {String.Join(", ", arr)}");
                
            }
            else
            {
                SortDsc(arr);
                Console.WriteLine($"ASC: {String.Join(", ", arr)}");
            }
        }

        private int[] SortAsc(int[] arr)
        {
            bool change = false;
            do
            {
                change = false;
                for (int i = 0; i < arr.Length-1; i++)
                {
                    if (arr[i] < arr[i + 1])
                    {
                        (arr[i], arr[i + 1]) = (arr[i+1], arr[i]);
                        change = true;
                    }
                }
            }while (change);
            return arr;
        }

        private int[] SortDsc(int[] arr)
        {
            bool change = false;
            do
            {
                change = false;
                for (int i = 0; i < arr.Length - 1; i++)
                {
                    if (arr[i] > arr[i + 1])
                    {
                        (arr[i], arr[i + 1]) = (arr[i + 1], arr[i]);
                        change = true;
                    }
                }
            } while (change);
            return arr;
        }

        public void StartTask2()
        {
            Console.Write("Task 2: Enter number: ");
            int num = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine(isFibonacci(num) ? "Yes" : "No");
        }

        private bool isFibonacci(int num)
        {

            long a = 1, b = 1;
            do
            {
                if (b == num) return true;
                (a, b) = (b, a + b);
            } while (b <= num);
            return false;
        }

        public void StartTask1()
        {
            Console.Write("Task 1: Enter range from: ");
            int rangeFrom = Convert.ToInt32(Console.ReadLine());
            Console.Write("Enter range to: ");
            int rangeTo = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine($"Product: {Task1(rangeFrom, rangeTo)}");
        }

        private long Task1(int rangeFrom, int rangeTo)
        {
            long res = 1;
            for (int i = Math.Min(rangeFrom, rangeTo); i<=Math.Max(rangeFrom, rangeTo); ++i)
            {
                res *= i;
            }
            return res;
        }
    }
}
