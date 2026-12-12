using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C_Sharp_21.Types
{
    internal class Operators
    {
        public void Run()
        {
            Console.WriteLine("Перевантаження операторів");
            Fraction a = new(1, 3);
            Fraction b = new(1, 5);
            Console.WriteLine($"{a} + {b} = {a + b}");
            Fraction f0 = new();
            if (f0)  // перевантаження оп. true/false дозволяє вміщувати дроби до умовного оператора
            {
                Console.WriteLine($"{f0} сприймається як true");
            }
            else
            {
                Console.WriteLine($"{f0} сприймається як false");
            }
            a[0] = 2;
            Console.WriteLine($"a = {a}: a[0] = {a[0]}, a[1] = {a[1]}");
        }
    }

    internal struct Fraction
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

        public override string ToString() => $"({Numerator}/{Denominator})";

        public static Fraction operator +(Fraction f1, Fraction f2) => new()
        {
            Numerator = f1.Numerator * f2.Denominator + f2.Numerator * f1.Denominator,
            Denominator = f1.Denominator * f2.Denominator
        };

        // Деякі оператори МАЮТЬ перевантажуватись парами
        public static bool operator true(Fraction f) => f.Numerator != 0;
        public static bool operator false(Fraction f) => f.Numerator == 0;

        // оператор [] замінено на indexer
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
}
/* Перевантаження операторів
 * Оператори - специфічні форми методів, для яких діють окремі
 * синтаксичні правила, наприклад, замість a.Add(b) пишемо a += b
 * Перевантаження оператора - створення відповідного методу-оператора,
 * який буде автоматично запускатись коли об'єкти даного класу 
 * будуть зустрічатись в операторній формі.
 * 
 */
