using System;
using System.Collections.Generic;
using System.Text;

namespace C_Sharp_21.Oop
{
    internal class Pract7
    {
        public void Run()
        {
            Array arr = new() { Data = [6, 1, 2, 0, 3, 4, 5] };
            String addon;
            if (arr is IMath math)
            {
                addon = $" min: {math.Min()}, max: {math.Max()}, avg: {math.Avg():F2}, includes 3: {
                    math.Search(3)}, includes 7: {math.Search(7)}";
            }
            else addon = "-- END OF MESSAGE --";
            if (arr is IOutput otp)
            {
                otp.Show();
                Console.WriteLine();
                otp.Show(addon);
            }
            else
            {
                Console.WriteLine("Object does not implement IOutput");
            }
            
            if(arr is ISort srt)
            {
                Console.WriteLine("Enter 1 to Sort by ASC, 2 - DESC: ");
                byte a = Convert.ToByte(Console.ReadLine());
                if (a == 1 || a == 2)
                {
                    srt.SortByParam(a==1);
                    arr.Show($"--- {(a == 1 ? "ASC" : "DESC")} ---");
                    Console.WriteLine();
                }
                    
            }
        }
    }
    
    interface IOutput
    {
        void Show();
        void Show(String addon);
    }

    interface IMath
    {
        int Max();
        int Min();
        float Avg();
        bool Search(int valueToSearch);
    }

    interface ISort
    {
        void SortAsc();// — сортування за зростанням;
        void SortDesc();// — сортування за спаданням;
        void SortByParam(bool isAsc);
    }

    class Array : IOutput, IMath, ISort
    {
        public int[] Data { set; get; } = [];

        public float Avg() => (float)Data.Average();

        public int Max() => Data.Max();

        public int Min() => Data.Min();

        public bool Search(int valueToSearch) => 
            Data.Any(x => x == valueToSearch);
        public void Show()
        {
            Console.Write(String.Join(", ", Data));
        }

        public void Show(string addon)
        {
            Show();
            Console.WriteLine(addon);
        }

        public void SortAsc()
        {
            Data.Sort();
        }

        public void SortByParam(bool isAsc)
        {
            if (isAsc) SortAsc();
            else SortDesc();
        }

        public void SortDesc()
        {
            Data.Sort((a,b) => b.CompareTo(a));
        }
    }
}
