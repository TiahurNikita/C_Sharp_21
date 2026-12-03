using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C_Sharp_21.Intro
{
    internal class Exceptions
    {
        public void Run()
        {
            Console.WriteLine("Вийнятки, обробка вийняткових ситуацій (Exception Handling)");
            try
            {
                //Factor(0, 0);
                //Factor(1, 0);
                //Factor(2, 1);
                //Factor(1, 20);
                Console.WriteLine(Factor(1, 10));

            }
            catch (ArgumentOutOfRangeException ex)                              // блоки catch відповідають
            {                                                                   // за оброблення вийнятків
                Console.WriteLine($"ArgumentOutOfRangeException: {ex.Message}");// Блоків може бути багато,
            }                                                                   // кожен зі своїм типом
            catch (ArgumentException ex)                                        // вийнятків. Спрацьовує
            {                                                                   // тільки один - перший, тип
                Console.WriteLine($"ArgumentException: {ex.Message}");          // якого зводиться до вийнятку
            }                                                                   // (є типом або батьківським
            catch (OverflowException ex)                                        // типом для вийнятку), тому
            {                                                                   // порядок блоків: від дочірніх
                Console.WriteLine($"OverflowException: {ex.Message}");          // до батьківських типів.
            }                                                                   // Останнім іде максимально
            catch (Exception ex)                                                // загальний - Exception
            {                                                                   // Якщо якийсь з блоків виконується,
                Console.WriteLine($"Undefined Exception: {ex.Message}");        // то вийняткова ситуація скасовується
            }                                                                   // і програма продовжує роботу.
            finally {                                                           // Якщо ні, то вся програма завершує
                Console.WriteLine("Finally");                                   // роботу в аварійному режимі.
            }                                                                   // Блок finally виконується завжди
        }                                                                       // як при нормальному виконанні,
                                                                                // так і при вийнятку.
        private int Factor(int from, int to)
        {
            if (from <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(from),
                    $"Argument '{nameof(from)}' must be positive");
            }
            if (to <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(to),
                    $"Argument '{nameof(to)}' must be positive");
            }
            if (from > to)
            {
                throw new ArgumentException(
                    $"Argument '{nameof(to)}' must not be smaller than '{nameof(from)}'");
            }
            long res = 1;
            for (int i = from; i <= to; ++i) {
                res *= i;
                if(res > int.MaxValue)
                {
                    throw new OverflowException("Integer overflow");
                }
            }
            return (int)res;
        }
    }
}

/* Вийнятки, обробка вийняткових ситуацій (Exception Handling)
 * У .NET вийнятки є частиною платформи і контролюються нею.
 * Вийнятки позначають, що нормальна робота не може бути продовжена
 * і повідомляють причину виникнення проблеми
 * - типом вийнятку (класом)
 * - повідомленням, що передається з об'єктом-вийнятком
 * Всі вийнятки є похідними від спільного класу Exception, але
 * створення вийнятків цього типу не рекомендується, оскільки
 * губиться інформація про характер вийнятку
 */