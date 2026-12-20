using System;
using System.Collections.Generic;
using System.Text;

namespace C_Sharp_21.Generics
{
    internal class Delegates
    {
        //   Тип повернення
        //        |       назва
        //        |         |  перелік параметрів (без параметрів)
        //        |         |     |
        delegate void EmptyMethod();
        public void Run()
        {
            Console.WriteLine("Делегати");
            // через те, що метод PrintHello відповідає сигнатурі делегата EmptyMethod
            // (повернення void та без параметрів) він може бути переданим до Execute
            Execute(PrintHello);
            // окрім постійних методів делегатом може бути анонімний метод (лямбда)
            Execute(PrintHello, () => Console.WriteLine("Anonymus method"));
            Console.WriteLine("--------------------");
            var (bestIndex, res) = BestStrategy(
                [1, 2, 3, 4, 5],
                [
                    (x) => x.Length % 2 == 0 ? x.Sum() : x.Average(),
                    MeanArithmetic,
                    MeanGeometric,
                    //MeanQuadratic,
                    MeanHarmonic,
                ]
            );
            Console.WriteLine($"Індекс найкращої стратегії - {bestIndex} з результатом {res:F2}");
        }
        private void PrintHello()
        {
            Console.WriteLine("Hello");
        }
        // делегат, як тип даних, дозволяє оперувати з методами, зокрема робити їх масиви
        //                   |
        private void Execute(params EmptyMethod[] actions)
        {
            foreach (var action in actions) {
                action(); // або action.Invoke();
            } 
        }

        delegate double Strategy(int[] data);
        private (int, double) BestStrategy(int[] data, params Strategy[] strategies)
        {
            int n = 0;
            double res = strategies[0](data);
            for (int i = 1; i < strategies.Length; i++)
            {
                double r = strategies[i](data);
                if (r > res)
                {
                    res = r;
                    n = i;
                }
            }
            return (n, res);
        }
        private double MeanArithmetic(int[] data) => (double)data.Sum() / data.Length;
        private double MeanHarmonic(int[] data) => (double)data.Length / data.Select(x => 1.0/x).Sum();
        private double MeanGeometric(int[] data) {
            double prod = 1;
            foreach(int a in data) prod *= a;
            return Math.Pow(prod, 1.0/data.Length);
        }
        private double MeanQuadratic(int[] data) => Math.Sqrt((double)data.Select(x => (double)x * x).Sum() / data.Length);
    }
}
/*
* Делегати
* Делегати - типізація методів
* оголошення делегату задає назву типу, який задає сигнатуру методів:
* які результати повертаються та які параметри приймаються
 */