using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace C_Sharp_21.HW
{
    internal class HW_28_11
    {
        public void Run()
        {
            //Task1();
            //Task2();
            //Task3();
            //Task4();
            //Task5();
            //Task6();
            Task7();
        }

        public void Task7()
        {
            Console.WriteLine("Task 7");
            Reservoir r1 = new Reservoir(10);

            r1.Print();
            Console.WriteLine();

            Reservoir r2 = new Reservoir(10, "Steel", true);

            r2.Print();
            r2.Fill();
            r2.Clear();
            r2.Clear();
            Console.WriteLine();

            Reservoir r3 = new Reservoir(10, "Metal");

            r3.Print();
            Console.WriteLine();
        }

        class Reservoir
        {
            private double volume = 10;
            public double Volume { 
                get => volume; 
                set {
                    if (value > 0) volume = value;
                    else Console.WriteLine("Volume cant be less or equal 0");
                } 
            }
            public String Material { get; set; } = "Glass";
            public bool Filled { get; set; } = false;

            public Reservoir(double volume)
            {
                Volume = volume;
            }

            public Reservoir(double volume, String material)
            {
                Volume = volume;
                Material = material;
            }

            public Reservoir(double volume, String material, bool filled)
            {
                Volume = volume;
                Material = material;
                Filled = filled;
            }

            public void Fill()
            {
                if (Filled) Console.WriteLine("Overflow!!!");
                else { 
                    Filled = true;
                    Console.WriteLine("Reservoir is full now");
                }
            }

            public void Clear()
            {
                if (!Filled) Console.WriteLine("Reservoir is already empty");
                else
                {
                    Filled = false;
                    Console.WriteLine("Reservoir is empty now");
                }
            }

            public void Print()
            {
                Console.WriteLine($"Volume: {Volume}");
                Console.WriteLine($"Material: {Material}");
                Console.WriteLine($"Filled: {Filled}");
            }
        }

        public void Task6()
        {
            Console.WriteLine("Task 6");
            Shop shop = new Shop();

            shop.Print();
            Console.WriteLine();

            shop.InputInfo();
            Console.WriteLine();
            shop.Print();
            Console.WriteLine();

            Console.Write("Enter new name: ");
            shop.Name = Console.ReadLine();
            shop.Print();
        }

        class Shop
        {
            private string name = "Shop";
            public String Name
            {
                get => name;
                set
                {
                    Console.WriteLine($"Name changed from {name} to {value}");
                    name = value;
                }
            }
            public String Address { get; set; } = "Some street 5th";
            public String Description { get; set; } = "Clothes shop";
            public String Phone { get; set; } = "+380 56 567 23 66";
            public String Mail { get; set; } = "clothes@gmail.com";

            public void InputInfo()
            {
                Console.Write("Enter shop name: ");
                Name = Console.ReadLine();

                Console.Write("Enter shop address: ");
                Address = Console.ReadLine();

                Console.Write("Enter shop description: ");
                Description = Console.ReadLine();

                Console.Write("Enter shop phone: ");
                Phone = Console.ReadLine();

                Console.Write("Enter shop mail: ");
                Mail = Console.ReadLine();
            }

            public void Print()
            {
                Console.WriteLine($"Name: {Name}");
                Console.WriteLine($"Address: {Address}");
                Console.WriteLine($"Description: {Description}");
                Console.WriteLine($"Phone: {Phone}");
                Console.WriteLine($"Mail: {Mail}");
            }
        }

        public void Task5()
        {
            Console.WriteLine("Task 5");
            Journal journal = new Journal();

            journal.Print();
            Console.WriteLine();

            journal.InputInfo();
            Console.WriteLine();
            journal.Print();
            Console.WriteLine();

            Console.Write("Enter new name: ");
            journal.Name = Console.ReadLine();
            journal.Print();
        }

        class Journal
        {
            private string name = "Journal";
            public String Name { 
                get => name;
                set
                {
                    Console.WriteLine($"Name changed from {name} to {value}");
                    name = value;
                } 
            }
            public int Foundation { get; set; } = 1988;
            public String Description { get; set; } = "Some journal";
            public String Phone { get; set; } = "+380 56 778 33 23";
            public String Mail { get; set; } = "some.journal@gmail.com";

            public void InputInfo()
            {
                Console.Write("Enter journal name: ");
                Name = Console.ReadLine();

                Console.Write("Enter journal foundation year: ");
                Foundation = Convert.ToInt32(Console.ReadLine());

                Console.Write("Enter journal description: ");
                Description = Console.ReadLine();

                Console.Write("Enter journal phone: ");
                Phone = Console.ReadLine();

                Console.Write("Enter journal mail: ");
                Mail = Console.ReadLine();
            }

            public void Print()
            {
                Console.WriteLine($"Name: {Name}");
                Console.WriteLine($"Foundation year: {Foundation}");
                Console.WriteLine($"Description: {Description}");
                Console.WriteLine($"Phone: {Phone}");
                Console.WriteLine($"Mail: {Mail}");
            }
        }

        public void Task4()
        {
            Console.WriteLine("Task 4");
            Website site = new Website();
            site.Print();

            Console.WriteLine();
            site.InputInfo();
            site.Print();

            Console.WriteLine();
            Console.Write("Enter new description: ");
            site.Description = Console.ReadLine();
            Console.WriteLine($"New site description: {site.Description}");

            Console.WriteLine();
            Console.Write("Enter new IP: ");
            site.Ip = Console.ReadLine();

            Console.WriteLine();
            site.Print();
        }

        class Website
        {
            private string name = "YouTube";
            private string ip = "142.250.0.0";
            
            public String Name
            {
                get => name;
                set
                {
                    Console.WriteLine($"Name changed from {name} to {value}");
                    name = value;
                }
            }

            public String Link { get; set; } = "www.youtube.com";
            public String Description { get; set; } = "Videos";
            
            public String Ip { 
                get => ip;
                set {
                    Console.WriteLine($"Site IP changed from {ip} to {value}");
                    ip = value;
                }
            }
            
            public void InputInfo()
            {
                Console.Write("Enter site name: ");
                Name = Console.ReadLine();

                Console.Write("Enter site link: ");
                Link = Console.ReadLine();

                Console.Write("Enter site description: ");
                Description = Console.ReadLine();

                Console.Write("Enter site IP: ");
                Ip = Console.ReadLine();
            }

            public void Print() {
                Console.WriteLine($"Name: {Name}");
                Console.WriteLine($"Link: {Link}");
                Console.WriteLine($"Description: {Description}");
                Console.WriteLine($"IP: {Ip}");
            }
        }

        public void Task3()
        {
            Console.WriteLine("Task 3");
            Console.Write("Array: ");
            int[] arr = { 1, 4, 77, 112, 34, 4, 34, 12, 34, 176 };
            Console.WriteLine(String.Join(", ", arr));
            int[] filter = { 4, 34, 77 };
            Console.Write("Filter: ");
            Console.WriteLine(String.Join(", ", filter));
            int[] res = FilterArr(arr, filter);
            Console.Write("Result: ");
            Console.WriteLine(String.Join(", ", res));
        }

        private int[] FilterArr(int[] arr, int[] filter)
        {
            int cnt = 0;
            for (int i = 0; i < arr.Length; i++)
            {
                if(!In(filter, arr[i])) cnt++;
            }
            int[] res = new int[cnt];
            int res_i = 0;
            for (int i = 0; i < arr.Length; i++)
            {
                if (!In(filter, arr[i])) { 
                    res[res_i] = arr[i];
                    res_i++;
                }
            }
            return res;
        }

        private bool In(int[] arr, int n)
        {
            for (int i = 0; i < arr.Length; i++) {
                if (arr[i] == n) return true;
            }
            return false;
        }

        public void Task2()
        {
            Console.WriteLine("Task 2");
            Console.Write("Enter number: ");
            int num = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine(IsPalindrome(num)?"Palindrome": "Not a palindrome");

        }

        private bool IsPalindrome(int number)
        {
            if (number < 0) return false;
            int rev = 0, t = number;
            while (t > 0)
            {
                rev *= 10;
                rev += t % 10;
                t /= 10;
            }
            return rev == number;
        }

        public void Task1()
        {
            Console.WriteLine("Task 1");
            Console.Write("Enter square size: ");
            int length = Convert.ToInt32(Console.ReadLine());
            Console.Write("Enter symbol: ");
            char symb = Console.ReadKey().KeyChar;
            Console.WriteLine();
            Square(length, symb);
        }
        private void Square(int length, char symb)
        {
            if (length <= 0) return;
            for (int i = 0; i < length; i++) { 
                for(int j = 0; j < length; j++)
                {
                    Console.Write(symb);
                }
                Console.WriteLine();
            }
        }
    }
}
