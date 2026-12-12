using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C_Sharp_21.Types
{
    internal class Pract4
    {
        public void Run()
        {
            Task1();
        }
        private void Task1()
        {
            Worker w = new() { Name = "John Doe", Salary = 10000 };
            Console.WriteLine(w);
            w += 1000;
            Console.WriteLine(w);
            Worker w2 = new() { Name = "Jim Wite", Salary = 11000 };
            Worker w3 = new() { Name = "Jane Red", Salary = 12000 };

            if (w == w2) Console.WriteLine($"{w} == {w2}");
            else Console.WriteLine($"{w} != {w2}");

            if (w == w3) Console.WriteLine($"{w} == {w3}");
            else
            {
                if (w < w3) Console.WriteLine($"{w} < {w3}");
                if (w > w3) Console.WriteLine($"{w} > {w3}");
            }
            Worker w4 = new() { Name = "John Doe", Salary = 11000 };
            if (w.Equals(w4)) Console.WriteLine($"{w} & {w4} -- the same");
            else Console.WriteLine($"{w} & {w4} -- not the same");

            if (w.Equals(w2)) Console.WriteLine($"{w} & {w2} -- the same");
            else Console.WriteLine($"{w} & {w2} -- not the same");
        }
    }
    internal class Worker
    {
        public String Name { get; set; }
        public double Salary { get; set; }
        public override string ToString() => $"{Name}, ₴{Salary}";
        public override bool Equals(object? obj) =>
            obj is Worker w && w.Name == Name && w.Salary == Salary;

        public void operator +=(double value)  // Починаючи з C# 14 (.NET 10) дозволяється
        {                                      // окреме перевантаження операторів композитного
            Salary += value;                   // присвоювання (+=, -=, ...). У їх оголошенні
        }                                      // немає static
        public static bool operator ==(Worker w1, Worker w2) => w1.Salary == w2.Salary;
        public static bool operator !=(Worker w1, Worker w2) => !(w1 == w2);
        public static bool operator <(Worker w1, Worker w2) => w1.Salary < w2.Salary;
        public static bool operator >(Worker w1, Worker w2) => w1.Salary > w2.Salary;

    }
}
