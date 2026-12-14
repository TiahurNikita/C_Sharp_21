using C_Sharp_21.TicTacToe;
using System;
using System.Collections.Generic;
using System.Text;

namespace C_Sharp_21.HW
{
    internal class HW_12_12
    {
        public void Run()
        {
            //Task1();
            //Task2();
            //Task3();
            //Task4();
            //Task5();
            Task6();
        }

        public void Task6()
        {
            Console.WriteLine("Task 6");
            Product[] products = [
                new Furniture("Chair", 6000, 6),
                new Furniture("Lamp", 500, 20),
                new Electronics("Laptop", 100000, true),
                new Electronics("Smart Watch", 2000, false),
            ];
            foreach (var product in products)
            {
                Console.WriteLine(product);
                Console.WriteLine($"Discount(%)-{
                    product.CalculateDiscount()*100}%, new price - {
                    (product.Price*(1-product.CalculateDiscount())):F2}");
            }
        }


        public void Task5()
        {
            Console.WriteLine("Task 5");
            Course course = new Course("English IELTS", 25);
            Course online_course = new OnlineCourse("Deutsch Goethe B2.2", 15, "Goethe Institut");
            Console.WriteLine(course);
            Console.WriteLine();
            Console.WriteLine(online_course);
        }

        public void Task4()
        {
            Console.WriteLine("Task 4");
            Worker[] workers = [
                new President("Mihai Ivan", 50000, "Romania"),
                new Security("Jason Statham", 200000, "0-24"),
                new Manager("Jensen Huang", 100000000, "NVIDIA"),
                new Engineer("Tony Stark", 5000000000, "Military technologies"),

            ];
            foreach (var worker in workers)
            {
                worker.Print();
                Console.WriteLine();
            }
        }

        public void Task3()
        {
            Console.WriteLine("Task 3");
            Instrument[] instruments = [
                new Violin("Some violin", "Violin characteristics"),
                new Trombone("Some trombone", "Trombone characteristics"),
                new Ukulele("Some ukulele", "Ukulele characteristics"),
                new Cello("Some cello", "Cello characteristics"),
            ];
            foreach (var instrument in instruments)
            {
                instrument.Sound();
                instrument.Show();
                instrument.Desc();
                instrument.History();
                Console.WriteLine();
            }
        }

        public void Task2()
        {
            Console.WriteLine("Task 2");
            Device[] devices = [
                new Kettle("Kettle Bosch", "2L, 2200 W"),
                new Microwave("LG", "40L, 2500 MHz"),
                new Car("Mercedes-AMG GT Black Series P One Edition", 
                "4L V8,  100 km/h in 3.1s, max - 325 km/h"),
                new Steamboat("Cool boat", "Steam-powered"),
            ];
            foreach (var device in devices) {
                device.Sound();
                device.Show();
                device.Desc();
                Console.WriteLine();
            }
        }

        public void Task1()
        {
            Console.WriteLine("Task 1");
            Product_M cola = new Product_M("Coca-Cola", 40, 70, "UAH");
            Product_M computer = new Product_M("Computer", 1265, 54, "USD");
            Money[] moneys = [
                new Money(5, 60, "USD"),
                new Money(89, 5, "UAH"),
                cola, computer,
                ];
            foreach (var money in moneys) {
                money.Print();
            }
            cola.Reduce(5, 6);
            computer.Reduce(65, 80);
            Console.WriteLine();
            Console.WriteLine($"cola.Reduce(5, 6): {cola}");
            Console.WriteLine($"computer.Reduce(65, 80): {computer}");
        }
    }

    //Task 6

    abstract class Product
    {
        public String Name { get; set; } = null!;
        private double _price = 0;
        public double Price {
            get => _price;
            set
            {
                if (value < 0)
                    throw new ArgumentOutOfRangeException("Price cannot be negative");
                _price = value;
            }
        }

        public Product(String name, double price)
        {
            Name = name;
            Price = price;
        }

        public abstract double CalculateDiscount();

        public override string ToString() => $"{Name}, {Price}₴";
    }

    class Electronics : Product
    {
        public bool Guarantee { get; set; } = false;
        public Electronics(String name, double price, bool guarantee) : base(name, price)
        {
            Guarantee = guarantee;
        }

        public override double CalculateDiscount()
        {
            return Guarantee ? 0.2 : 0.1;
        }

        public override string ToString() => $"{base.ToString()}, {(Guarantee ? "has guarantee" : "no guarantee")}";
    }

    class Furniture : Product
    {
        private int _quantity = 0;
        public int Quantity
        {
            get => _quantity;
            set
            {
                if (value < 0)
                    throw new ArgumentOutOfRangeException("Quantity cannot be negative");
                _quantity = value;
            }
        }
        public Furniture(String name, double price, int quantity) : base(name, price)
        {
            Quantity = quantity;
        }

        public override double CalculateDiscount()
        {
            return Quantity >= 10 ? 0.10 : Quantity * 0.01;
        }

        public override string ToString() => $"{base.ToString()}, {Quantity} psc";
    }

    //Task 5

    class Course
    {
        public String Name { get; set; } = null!;
        public int Duration { get; set; } = 0;

        public Course(String name, int duration){
            Name = name;
            Duration = duration;
        }

        public override string ToString() => $"Course \"{Name}\", Duration: {Duration}h";
    }

    class OnlineCourse : Course
    {
        public String Platform { get; set; } = null!;
        public OnlineCourse(String name, int duration, String platform) : base(name, duration)
        {
            Platform = platform;
        }
        public override string ToString() => $"{base.ToString()}, Platform: {Platform}";
    }

    //Task 4

    abstract class Worker
    {
        public String Name { get; set; } = null!;
        public double Salary { get; set; }

        public Worker(String name, double salary)
        {
            Name = name;
            Salary = salary;
        }

        public abstract void Print();
    }

    class President : Worker
    {
        public String Country { get; set; } = null!;
        public President(String name, double salary, String country) : base(name, salary)
        {
            Country = country;
        }

        public override void Print()
        {
            Console.WriteLine($"{Name} is the president of a country {Country} - salary {Salary:N0}$");
        }
    }

    class Security : Worker
    {
        public String WorkHours { get; set; } = null!;
        public Security(String name, double salary, String workHours) : base(name, salary)
        {
            WorkHours = workHours;
        }

        public override void Print()
        {
            Console.WriteLine($"{Name} is the security guard, that works in {WorkHours} - salary {Salary:N0}$");
        }
    }

    class Manager : Worker
    {
        public String Company { get; set; } = null!;
        public Manager(String name, double salary, String company) : base(name, salary)
        {
            Company = company;
        }

        public override void Print()
        {
            Console.WriteLine($"{Name} is the top-manager, that works in {Company} - salary {Salary:N0}$");
        }
    }

    class Engineer : Worker
    {
        public String Specialization { get; set; } = null!;
        public Engineer(String name, double salary, String specialization) : base(name, salary)
        {
            Specialization = specialization;
        }

        public override void Print()
        {
            Console.WriteLine($"{Name} is the engineer in the field of {Specialization} - salary {Salary:N0}$");
        }
    }

    // Task 3

    class Instrument
    {
        public String Category { get; set; } = null!;
        public String Name { get; set; } = null!;
        public String Characteristics { get; set; } = null!;
        public String StringSound { get; set; } = null!;

        public String Hist { get; set; } = null!;

        public Instrument(String category, String name, String characteristics, String stringSound, String history)
        {
            Name = name;
            Characteristics = characteristics;
            Category = category;
            StringSound = stringSound;
            Hist = history;
        }

        public void Sound() => Console.WriteLine(StringSound);
        public void Show() => Console.WriteLine($"{Name}({Category})");
        public void Desc() => Console.WriteLine($"Characteristics: {Characteristics}");
        public void History() => Console.WriteLine($"History: {Hist}");
    }

    class Violin : Instrument
    {
        public Violin(String name, String characteristics) :
            base(nameof(Violin), name, characteristics, "~~~Violin sounds~~~", "~1530 - Andrea Amati")
        { }
    }

    class Trombone : Instrument
    {
        public Trombone(String name, String characteristics) :
            base(nameof(Trombone), name, characteristics, "~~~Trombone sounds~~~", "~1450 - Flemish/Burgundian brass instrument makers")
        { }
    }

    class Ukulele : Instrument
    {
        public Ukulele(String name, String characteristics) :
            base(nameof(Ukulele), name, characteristics, "~~~Ukulele sounds~~~", "1879 - Manuel Nunes, Jose do Espirito Santo, Augusto Dias")
        { }
    }

    class Cello : Instrument
    {
        public Cello(String name, String characteristics) :
            base(nameof(Cello), name, characteristics, "~~~Cello sounds~~~", "~1530 - Andrea Amati")
        { }
    }

    // Task 2

    class Device
    {
        public String Category { get; set; } = null!;
        public String Name { get; set; } = null!;
        public String Characteristics { get; set; } = null!;
        public String StringSound { get; set; } = null!;

        public Device(String category, String name, String characteristics, String stringSound)
        {
            Name = name;
            Characteristics = characteristics;
            Category = category;
            StringSound = stringSound;
        }

        public void Sound() => Console.WriteLine(StringSound);
        public void Show() => Console.WriteLine($"{Name}({Category})");
        public void Desc() => Console.WriteLine($"Characteristics: {Characteristics}");
    }

    class Kettle : Device
    {
        public Kettle(String name, String characteristics) : 
            base(nameof(Kettle), name, characteristics, "Pshhhhhhhhhhhh")
        {}
    }

    class Microwave : Device
    {
        public Microwave(String name, String characteristics) :
            base(nameof(Microwave), name, characteristics, "Uuuuuuuuuuuu")
        { }
    }

    class Car : Device
    {
        public Car(String name, String characteristics) :
            base(nameof(Car), name, characteristics, "Vroooom")
        { }
    }

    class Steamboat : Device
    {
        public Steamboat(String name, String characteristics) :
            base(nameof(Steamboat), name, characteristics, "Tooo Tooooo")
        { }
    }

    // Task 1
    class Money
    {
        public String Currency { get; set; } = null!;
        private int _whole = 0;
        public int Whole {
            get => _whole;
            set
            {
                if (value < 0)
                    throw new ArgumentOutOfRangeException("Whole cannot be less than 0");
                _whole = value;
            }
        }
        private int _remain = 0;
        public int Remain {
            get => _remain; 
            set
            {
                if (value < 0)
                    throw new ArgumentOutOfRangeException("Remain cannot be less than 0");
                _whole += value/100;
                _remain = value%100;
            }
        }

        public Money(int whole, int remain, String currency)
        {
            Whole = whole;
            Remain = remain;
            Currency = currency;
        }
        
        public override string ToString() => $"{Whole}.{Remain:D2} {Currency}";
        public void Print() => Console.WriteLine(ToString());
    }

    class Product_M : Money
    {
        public String Name { get; set; } = null!;
        public Product_M(String name, int whole, int remain, String currency) : base(whole, remain, currency)
        {
            Name = name;
        }

        public void Reduce(int whole, int remain)
        {
            if (whole < 0 || remain < 0)
                throw new ArgumentOutOfRangeException("Reduce amount cannot be less than 0");
            int num = Whole * 100 + Remain;
            int d_num = whole * 100 + remain;
            if (d_num > num)
                throw new InvalidOperationException("Reduce amount cannot greater than product price");
            num -= d_num;
            Whole = num / 100;
            Remain = num % 100;
        }
        public void Reduce(double value)
        {
            if (value<0)
                throw new ArgumentOutOfRangeException("Reduce amount cannot be less than 0");
            int num = Whole * 100 + Remain;
            int d_num = (int)Math.Round(value * 100);
            if (d_num > num)
                throw new InvalidOperationException("Reduce amount cannot greater than product price");
            num -= d_num;
            Whole = num / 100;
            Remain = num % 100;
        }

        public override string ToString() => $"{Name}: {base.ToString()}";
    }
}
