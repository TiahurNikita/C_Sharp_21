using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C_Sharp_21.Types
{
    internal class Structures
    {
        public void Run()
        {
            Console.WriteLine("Структури");
            PointS a = new() { X = 10, Y = 10 }; // різні структури - робиться копія
            PointS b = a;
            Console.Write(a);
            Console.WriteLine(b);
            a.X = 30; // Зміни стосуються лише a
            Console.Write(a);
            Console.WriteLine(b);
            //******************
            Console.WriteLine();
            PointC a2 = new() { X = 10, Y = 20 }; //класи - робиться посилання
            PointC b2 = a2;
            Console.Write(a2);
            Console.WriteLine(b2);
            a2.X = 30; // Зміни стосуються обох
            Console.Write(a2);
            Console.WriteLine(b2);
        }
        internal struct PointS
        {
            public double X { get; set; }
            public double Y { get; set; }

            public override string ToString()
            {
                return $"({X};{Y})";
            }
        }

        internal class PointC
        {
            public double X { get; set; }
            public double Y { get; set; }

            public override string ToString()
            {
                return $"({X};{Y})";
            }
        }
    }
}

/* Структури - це базові типи для Value-об'єктів.
 * Об'єкти структур створюються у стеку (аналогічно локальним змінним)
 * Об'єкти класів - "у купі", у стеку зберігається лише посилання на них
 * Вираз new() для структур запускає їх конструктор в існуючому об'єкті
 * Вираз new() для класів запускає створення нового об'єкту
 * 
 * Складність виникає, коли структура є частиною класу
internal class PointC
{ PointS p; }
* Вирішується на рівні платформи шляхом упаковки/розпаковки (boxing/unboxing)
* при цьому створюється проміжний об'єкт з структурою, який поводиться як
* референсний тип, але за потреби роботи з ним, вилучається структура зі
* своєю поведінкою.
* Порада: краще запобігати роботі зі структурами в референсному контексті
* з метою покращення продуктивності.
* 
* Інший спосіб перевести структури до референсних типів - Nullable або ?
* PointS - структура
* PointS? - рефересний тип (box), який дозволяє значення null
* Nullable<PointS>
 */