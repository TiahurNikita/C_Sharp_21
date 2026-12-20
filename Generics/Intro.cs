using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;

namespace C_Sharp_21.Generics
{
    internal class Intro
    {
        public void Run()
        {
            Console.WriteLine("Generic - узагальнене програмування");
            Type dbl = typeof(double);
            Console.WriteLine(FirstG<int>(10, 20));
            Console.WriteLine(MaxG<int>(2, 12));
            Console.WriteLine(Max3<int>(5, 22, 12));
            Console.WriteLine(MaxG<string>("2", "12"));
            Console.WriteLine(Max3<string>("2", "12", "a"));
            Console.WriteLine(Max<int>(1, 5, 6, 8, 1 , 3));
            Console.WriteLine(Min<int>(1, 5, 6, 8, -1 , 3));
            Console.WriteLine(Min<string>("2", "12", "a"));

            Console.WriteLine(Sum<int>(1, 2, 3, 4, 5));
            Console.WriteLine(Sum<string>("1", "2", "3", "4", "5"));
            Console.WriteLine("--------------------------");
            Stack<int> stack = new();
            stack.Push(10);
            stack.Push(20);
            stack.Push(30);
            try { while (true) Console.WriteLine(stack.Pop()); }
            catch { Console.WriteLine("--- END ---"); }
        }
        
        public T Max3<T>(T x, T y, T z) where T : IComparable<T> {
                T a = x.CompareTo(y) > 0 ? x : y;
                return z.CompareTo(a) > 0 ? z : a;
        }
        
        // узагальнена функцыя, що повертає перший аргумент
        public T FirstG<T>(T x, T y) => x;


        //якщо над типами передбачаються операції, то необхідно
        //додати обмеження щодо припустипиз типів
        //public T MaxG<T>(T x, T y) where T : IComparisonOperators<T, T, bool> => x > y ? x : y;

        //                    вимагаємо, щоб T імплементовував інтерфейс порівняння
        //                                        |
        public T MaxG<T>(T x, T y) where T : IComparable<T> => x.CompareTo(y) > 0 ? x : y;

        //Варіадичні функції/методи або "варіадікі" (variadic) -
        //такі, що можуть приймати довільну кількість аргументів
        //одного типу. Оголошуються з оператором "params"
        public T Max<T>(params T[] args) where T : IComparable<T>
        {
            if (args.Length == 0)
                throw new ArgumentException("1 or more arguments requiered to use this function");
            T max = args[0];
            foreach (T x in args){
                if(x.CompareTo(max) > 0) max = x;
            }
            return max;
        }

        public T Min<T>(params T[] args) where T : IComparable<T>
        {
            if (args.Length == 0)
                throw new ArgumentException("1 or more arguments requiered to use this function");
            T min = args[0];
            foreach (T x in args)
            {
                if (min.CompareTo(x) > 0) min = x;
            }
            return min;
        }

        public T Sum<T>(params T[] args)
        {
            dynamic s = (dynamic)args[0]!;
            foreach (T x in args.Skip(1))
            {
                s += (dynamic)x!;
            }
            return s;
        }
    }
}
/*
 Generic - узагальнене програмування
Можна розглядати як розвиток шаблоного (template) програмування у С++
Проте
 - teplate є "заготовкою" за якою компілятор створює копії 
    під кожен знайдений тип даних
 - Generic дозволяє прямо передати тип даних без необхідності
    створення копій
Узагальнене програмування - створення коду, який придатний для роботи
з різними типами даних, які передаються в якості додаткового параметра
 */