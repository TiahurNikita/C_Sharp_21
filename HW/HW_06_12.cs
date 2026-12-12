using C_Sharp_21.BookTask;
using C_Sharp_21.Library.Operations;
using C_Sharp_21.Types;
using System;
using System.Collections.Generic;
using System.Runtime.Intrinsics.X86;
using System.Text;

namespace C_Sharp_21.HW
{
    internal class HW_06_12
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
            Product p1 = new Product("Apple (per kg)", 200, 89.7);
            Product p2 = new Product("Tomato (per kg)", 900, 53.2);
            Console.WriteLine(p1);
            Console.WriteLine(p2);
            Console.WriteLine();
            Console.WriteLine($"p1==p2: {p1==p2}");
            Console.WriteLine($"p1!=p2: {p1!=p2}");
            Console.WriteLine($"p1>p2: {p1>p2}");
            Console.WriteLine($"p1<p2: {p1<p2}");
            Console.WriteLine();
            p1 = p1 + 500;
            p2 = p2 - 100;
            Console.WriteLine(p1);
            Console.WriteLine(p2);
        }

        class Product
        {
            public string Name { get; set; } = "Prod1";
            private int quantity = 0;
            public int Quantity {  
                get => quantity;
                set{
                    if (value < 0) throw new ArgumentException("Quantity cannot be less than 0");
                    quantity = value;
                } 
            }
            private double price = 0;
            public double Price
            {
                get => price;
                set
                {
                    if (value < 0) throw new ArgumentException("Price cannot be less than 0");
                    price = value;
                }
            }

            public Product() { }

            public Product(string name, int quantity, double price)
            {
                Name = name;
                Quantity = quantity;
                Price = price;
            }

            public static Product operator +(Product p, int cnt)
            {
                p.Quantity += cnt;
                return p;
            }

            public static Product operator -(Product p, int cnt)
            {
                p.Quantity -= cnt;
                return p;
            }
            public static bool operator ==(Product p1, Product p2) => p1.Price == p2.Price;
            public static bool operator !=(Product p1, Product p2) => !(p1 == p2);

            public static bool operator >(Product p1, Product p2) => p1.Quantity > p2.Quantity;
            public static bool operator <(Product p1, Product p2) => p1.Quantity < p2.Quantity;
            public override string ToString() => $"{Name}: {Math.Round(Price, 2)}UAH, {Quantity}";

            public override bool Equals(object? obj) =>
                obj is Product p && p.Name == Name && p.Price == Price && p.Quantity == Quantity;
        }

        public void Task5()
        {
            Console.WriteLine("Task 5");
            Fraction f1 = new(6, 8);
            Fraction f2 = new(4, 12);
            Console.WriteLine($"f1: {f1}");
            Console.WriteLine($"f2: {f2}");
            f1.Reduce();
            Console.WriteLine($"f1.Reduce(): {f1}");
            Console.WriteLine();

            Console.WriteLine($"f2 == (1/3): {f2 == new Fraction(1, 3)}");
            Console.WriteLine($"f1 != f2: {f1 != f2}");
            Console.WriteLine($"f1.Equals(new Fraction(3, 4)): {f1.Equals(new Fraction(3, 4))}");
            Console.WriteLine();


            Console.WriteLine($"{f1} + {f2} = {f1 + f2}");
            Console.WriteLine($"{f1} - {f2} = {f1 - f2}");
            Console.WriteLine($"{f1} * {f2} = {f1 * f2}");
            Console.WriteLine($"{f1} / {f2} = {f1 / f2}");
            Console.WriteLine();
            f1[0] = 5;
            f1[1] = 16;
            Console.WriteLine($"f1: {f1}");
        }

        class Fraction
        {
            public int Numerator { get; set; }

            #region Denominator
            private int _denominator = 1;
            public int Denominator
            {
                get => _denominator;
                set
                {
                    if (value == 0)
                    {
                        throw new DivideByZeroException("Denominator set to 0");
                    }
                    _denominator = value;
                }
            }
            #endregion

            #region Constructors
            public Fraction()
            {
                Numerator = 0;
                Denominator = 1;
            }
            public Fraction(int n)
            {
                Numerator = n;
                Denominator = 1;
            }
            public Fraction(int numerator, int denominator)
            {
                Numerator = numerator;
                Denominator = denominator;
            }
            #endregion

            public Fraction Reduce()
            {
                if (Denominator < 0)
                {
                    Numerator = -Numerator;
                    Denominator = -Denominator;
                }
                int a = Numerator>0?Numerator:-Numerator;
                int b = Denominator;
                while (b != 0) (a, b) = (b, a % b);
                Numerator /= a;
                Denominator /= a;
                return this;
            }

            public override string ToString() => $"({Numerator}/{Denominator})";

            public static Fraction operator +(Fraction f1, Fraction f2) => new Fraction
            (
                f1.Numerator * f2.Denominator + f2.Numerator * f1.Denominator,
                f1.Denominator * f2.Denominator
            ).Reduce();

            public static Fraction operator -(Fraction f1, Fraction f2) => new Fraction
            (
                f1.Numerator * f2.Denominator - f2.Numerator * f1.Denominator,
                f1.Denominator * f2.Denominator
            ).Reduce();

            public static Fraction operator *(Fraction f1, Fraction f2) => new Fraction
            (
                f1.Numerator * f2.Numerator,
                f1.Denominator * f2.Denominator
            ).Reduce();

            public static Fraction operator /(Fraction f1, Fraction f2) => new Fraction
            (
                f1.Numerator * f2.Denominator,
                f1.Denominator * f2.Numerator
            ).Reduce();

            // Деякі оператори МАЮТЬ перевантажуватись парами
            public static bool operator true(Fraction f) => f.Numerator != 0;
            public static bool operator false(Fraction f) => f.Numerator == 0;

            public static bool operator ==(Fraction f1, Fraction f2) =>
                (long)f1.Numerator * f2.Denominator == (long)f2.Numerator * f1.Denominator;

            public static bool operator !=(Fraction f1, Fraction f2) => !(f1 == f2);

            public override bool Equals(object? obj) =>
                obj is Fraction f && this == f;
            public int this[int index]
            {
                get => index switch
                {
                    0 => Numerator,
                    1 => Denominator,
                    _ => throw new IndexOutOfRangeException()
                };

                set
                {
                    switch (index)
                    {
                        case 0: Numerator = value; break;
                        case 1: Denominator = value; break;
                        default: throw new IndexOutOfRangeException();
                    }
                }
            }
        }

        public void Task4()
        {
            Console.WriteLine("Task 4");
            TemperatureArray temp = new();
            temp[0] = -5.2;
            temp[1] = 10.5;
            temp[2] = -20.6;
            temp[3] = -11.2;
            temp[4] = 6.73;
            temp[5] = 15.2;
            temp[6] = 30.2;
            Console.WriteLine(temp);
            Console.WriteLine($"Average: {temp.Average()}");
            Console.WriteLine();
            temp[6] = 10.6;
            Console.WriteLine(temp);
        }

        class TemperatureArray
        {
            private double[] days = new double[7];
            public double this[int index]
            {
                get
                {
                    if (index < 0 || index > 6) throw new IndexOutOfRangeException($"No day of the week with index {index} available (0-6)");
                    return days[index];
                }

                set
                {
                    if (index < 0 || index > 6) throw new IndexOutOfRangeException($"No day of the week with index {index} available (0-6)");
                    days[index] = value;
                }
            }
            public double Average()
            {
                double res = 0;
                for(int i = 0; i<7; i++)
                {
                    res += days[i];
                }
                return Math.Round(res / 7.0, 4);
            }

            public override string ToString()
            {
                string[] days_names = ["Mon", "Tue", "Wed", "Thu", "Fri", "Sat", "Sun"];
                StringBuilder sb = new StringBuilder();
                sb.Append("Temperatures: \n");
                for (int i = 0; i < 7; i++)
                {
                    sb.Append($"{days_names[i]}: {days[i]}C\n");
                }
                return sb.ToString();
            }
        }

        public void Task3()
        {
            Console.WriteLine("Task 3");
            BookTask.BookList bl1 = new();
            Console.WriteLine(bl1);

            BookTask.Book b1 = new("Harry Potter", "Roaling");
            BookTask.Book b2 = new("The Hunger Games", "Suzanne Collins");
            BookTask.Book b3 = new("1984", "George Orwell");

            bl1 = bl1 + b1;
            bl1 = bl1 + b2;
            Console.WriteLine(bl1);
            Console.WriteLine($"In(b1): {bl1.In(b1)}");
            Console.WriteLine($"In(\"1984\") {bl1.In("1984")}");
            Console.WriteLine($"In(b3): {bl1.In(b3)}");
            Console.WriteLine($"bl1[0]: {bl1[0]}");
            Console.WriteLine($"bl1[\"Harry Potter\"]: {bl1["Harry Potter"]}");
            bl1 = bl1 - b2;
            Console.WriteLine(bl1);
            bl1 = bl1 + b3;
            BookTask.BookList bl2 = new();
            bl2.Name = "Winter books";
            bl2 = bl2 + b3;
            bl2 = bl2 + b1;
            Console.WriteLine(bl2);
            Console.WriteLine($"bl1 == bl2: {bl1 == bl2}");
            Console.WriteLine($"bl1.Equals(bl2): {bl1.Equals(bl2)}");
            bl2 = bl2 - b1;
            Console.WriteLine($"bl1 < bl2: {bl1 < bl2}");
            Console.WriteLine($"bl1 > bl2: {bl1 > bl2}");
            Console.WriteLine($"bl1 != bl2: {bl1 != bl2}");
        }

        public void Task2()
        {
            Console.WriteLine("Task 2");
            Shop s1 = new Shop();
            s1.Area = 6.98;
            s1.Print();
            Console.WriteLine();
            Shop s2 = new Shop();
            s2.Area = 12.4;
            s2.Print();
            Console.WriteLine();

            Console.WriteLine($"s1!=s2: {s1 != s2}");
            Console.WriteLine($"s1>s2: {s1 > s2}");
            Console.WriteLine($"s1<s2: {s1 < s2}");
            s1 = s1 + 5.42;
            Console.WriteLine($"{s1} (+ 5.42 m^2)");
            Console.WriteLine($"s1==s2: {s1 == s2}");
            Console.WriteLine($"s1.Equals(s2): {s1.Equals(s2)}");

            s2.Name = "Some other name";
            Console.WriteLine($"s1==s2: {s1 == s2}");
            Console.WriteLine($"s1.Equals(s2): {s1.Equals(s2)}");
            s1 = s1 - 8.7;
            Console.WriteLine($"{s1} (- 8.7 m^2)");
        }

        class Shop
        {
            private string name = "Shop";
            public String Name
            {
                get => name;
                set
                {
                    //Console.WriteLine($"Name changed from {name} to {value}");
                    name = value;
                }
            }
            public String Address { get; set; } = "Some street 5th";
            public String Description { get; set; } = "Clothes shop";
            public String Phone { get; set; } = "+380 56 567 23 66";
            public String Mail { get; set; } = "clothes@gmail.com";

            private double area = 0;
            public double Area
            {
                get => area;
                set
                {
                    if (value >= 0) area = Math.Round(value, 4);
                    else area = 0;
                }
            }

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

                Console.Write("Enter shop area: ");
                Area = Convert.ToDouble(Console.ReadLine());
            }

            public void Print()
            {
                Console.WriteLine($"Name: {Name}");
                Console.WriteLine($"Address: {Address}");
                Console.WriteLine($"Description: {Description}");
                Console.WriteLine($"Phone: {Phone}");
                Console.WriteLine($"Mail: {Mail}");
                Console.WriteLine($"Area: {Area}");
            }

            public static Shop operator +(Shop s, double cnt) => new()
            {
                Name = s.Name,
                Address = s.Address,
                Description = s.Description,
                Phone = s.Phone,
                Mail = s.Mail,
                Area = s.Area + cnt
            };

            public static Shop operator -(Shop s, double cnt) => new()
            {
                Name = s.Name,
                Address = s.Address,
                Description = s.Description,
                Phone = s.Phone,
                Mail = s.Mail,
                Area = s.Area - cnt
            };

            public static bool operator ==(Shop s1, Shop s2) => s1.Area == s2.Area;
            public static bool operator !=(Shop s1, Shop s2) => !(s1 == s2);
            public static bool operator <(Shop s1, Shop s2) => s1.Area < s2.Area;
            public static bool operator >(Shop s1, Shop s2) => s1.Area > s2.Area;

            public override bool Equals(object? obj) =>
                    obj is Shop s && s.Name == Name && s.Area == Area;

            public override string ToString() => $"{Name}: {Area} m^2";
        }

        public void Task1()
        {
            Console.WriteLine("Task 1");
            Journal j1 = new Journal();
            j1.Employees = 5;
            j1.Print();
            Console.WriteLine();
            Journal j2 = new Journal();
            j2.Employees = 15;
            j2.Print();
            Console.WriteLine();

            Console.WriteLine($"j1!=j2: {j1!=j2}");
            Console.WriteLine($"j1>j2: {j1>j2}");
            Console.WriteLine($"j1<j2: {j1<j2}");
            j1 = j1 + 10;
            Console.WriteLine($"{j1} (+ 10 employees)");
            Console.WriteLine($"j1==j2: {j1 == j2}");
            Console.WriteLine($"j1.Equals(j2): {j1.Equals(j2)}");

            j2.Name = "Some other name";
            Console.WriteLine($"j1==j2: {j1 == j2}");
            Console.WriteLine($"j1.Equals(j2): {j1.Equals(j2)}");
            j1 -= 8;
            Console.WriteLine($"{j1} (- 8 employees)");
        }

        class Journal
        {
            private string name = "Journal";
            public String Name
            {
                get => name;
                set
                {
                    //Console.WriteLine($"Name changed from {name} to {value}");
                    name = value;
                }
            }
            public int Foundation { get; set; } = 1988;
            public String Description { get; set; } = "Some journal";
            public String Phone { get; set; } = "+380 56 778 33 23";
            public String Mail { get; set; } = "some.journal@gmail.com";

            private int employees = 0;
            public int Employees
            {
                get => employees;
                set {
                    if(value>=0) employees = value;
                    else employees = 0;
                }
            }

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

                Console.Write("Enter employees count: ");
                Employees = Convert.ToInt32(Console.ReadLine());
            }

            public void Print()
            {
                Console.WriteLine($"Name: {Name}");
                Console.WriteLine($"Foundation year: {Foundation}");
                Console.WriteLine($"Description: {Description}");
                Console.WriteLine($"Phone: {Phone}");
                Console.WriteLine($"Mail: {Mail}");
                Console.WriteLine($"Employees: {Employees}");
            }

            public static Journal operator +(Journal j, int cnt) => new()
            {
                Name = j.Name,
                Foundation = j.Foundation,
                Description = j.Description,
                Phone = j.Phone,
                Mail = j.Mail,
                Employees = j.Employees + cnt
            };

            public static Journal operator -(Journal j, int cnt) => new()
            {
                Name = j.Name,
                Foundation = j.Foundation,
                Description = j.Description,
                Phone = j.Phone,
                Mail = j.Mail,
                Employees = j.Employees - cnt
            };

            public static bool operator ==(Journal j1, Journal j2) => j1.Employees == j2.Employees;
            public static bool operator !=(Journal j1, Journal j2) => !(j1 == j2);
            public static bool operator <(Journal j1, Journal j2) => j1.Employees < j2.Employees;
            public static bool operator >(Journal j1, Journal j2) => j1.Employees > j2.Employees;

            public override bool Equals(object? obj) =>
                    obj is Journal j && j.Name == Name && j.Employees == Employees;

            public override string ToString() => $"{Name}: {Employees}";
        }
    }
}

namespace C_Sharp_21.BookTask
{
    public class Book
    {
        public string Name { get; set; }
        public string Author { get; set; }

        public Book(string name, string author)
        {
            Name = name;
            Author = author;
        }

        public override string ToString() => $"\"{Name}\", {Author}";
        public override bool Equals(object? obj) =>
                    obj is Book b && b.Name == Name && b.Author == Author;
        public static bool operator ==(Book b1, Book b2) => b1.Equals(b2);
        public static bool operator !=(Book b1, Book b2) => !(b1 == b2);
    }

    public class BookList
    {
        public String Name { get; set; } = "Summer books";
        private Book[] books = new Book[0];

        public int Count => books.Length;

        public Book this[int index]
        {
            get {
                if (index < 0 || index >= Count) throw new IndexOutOfRangeException($"Book with index {index} cannot be found");
                return books[index];
            }

            set
            {
                if (index < 0 || index >= Count) throw new IndexOutOfRangeException($"Book with index {index} cannot be found");
                books[index] = value;
            }
        }

        public Book? this[string name]
        {
            get
            {
                for (int i = 0; i < Count; i++) { 
                    if(books[i].Name == name) return books[i];
                }
                return null;
            }
        }

        public bool In(Book book)
        {
            for (int i = 0; i < Count; i++)
            {
                if (books[i] == book) return true;
            }
            return false;
        }

        public bool In(string name)
        {
            for (int i = 0; i < Count; i++)
            {
                if (books[i].Name == name) return true;
            }
            return false;
        }

        public bool Add(Book book) {
            if (In(book)) return false;
            Book[] nBooks = new Book[Count + 1];
            for (int i = 0; i < Count; i++) {
                nBooks[i] = books[i];
            }
            nBooks[Count] = book;
            books = nBooks;
            return true;
        }

        public bool Delete(Book book)
        {
            int di = -1;
            for (int i = 0; i < Count; i++)
            {
                if (books[i] == book) { di = i; break; }
            }
            if (di == -1) return false;
            Book[] nBooks = new Book[Count - 1];
            int c = 0;
            for (int i = 0; i < Count; i++)
            {
                if (i == di) continue;
                nBooks[c] = books[i];
                c++;
            }
            books = nBooks;
            return true;
        }
        public bool Delete(string name)
        {
            Book? book = this[name];
            if(book is null) return false;
            return Delete(book);
        }

        public static BookList operator +(BookList bl, Book b)
        {
            bl.Add(b);
            return bl;
        }

        public static BookList operator -(BookList bl, Book b)
        {
            bl.Delete(b);
            return bl;
        }

        public static BookList operator -(BookList bl, string name)
        {
            bl.Delete(name);
            return bl;
        }

        public static bool operator ==(BookList bl1, BookList bl2) => bl1.Count == bl2.Count;
        public static bool operator !=(BookList bl1, BookList bl2) => !(bl1 == bl2);
        public static bool operator <(BookList bl1, BookList bl2) => bl1.Count < bl2.Count;
        public static bool operator >(BookList bl1, BookList bl2) => bl1.Count > bl2.Count;

        public override bool Equals(object? obj) =>
                obj is BookList bl && bl.Count == Count && bl.Name == Name;

        public override string ToString()
        {
            if (Count == 0) return $"{Name}: Empty list";
            StringBuilder sb = new();
            sb.Append($"List {Name}:\n");
            for (int i = 0; i < Count; i++)
            {
                sb.Append($"{i+1}: {books[i]}\n");
            }
            return sb.ToString();
        }

    }
}