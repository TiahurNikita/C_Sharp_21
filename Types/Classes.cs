using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Authentication;
using System.Text;
using System.Threading.Tasks;

namespace C_Sharp_21.Types
{
    internal class Classes
    {
        private int x; // це поле з обмеженим доступом тільки в межах класу
        protected int y; // це поле доступно також у спадкових класах
        public int w; // це поле доступно з усіх класів (не рекомендується для полів)

        // Properties - Властивості. Конструкції, що формують аксесори автоматично або спрощено
        public int X { get; set; } // Регістрозалежність (case sensivity) - різне
                                   // сприйняття символів різного розміру. (не рекомендується
                                   // створення елементів, імена яких відрізняються лише
                                   // регістром символів: x та X) Спосіб вирішення - додавання
                                   // "_" до імен приватних елементів

        private int _y;            // Не авто-властивість: вводиться прихована змінна
        public int Y {             // та прямо описуються аксесори: геттер та сеттер
            get => _y;             // В таких формах можна, наприклад, додатии перевірку
            set {                  // або додаткову обробку даних.
                _y = value;        // Поширена практика - формування повідомлень про зміни
                Console.WriteLine($"Зафіксована зміна Y = {value}");
            }                      //
        }                          //

        //Властивості з різними аксесорами:
        public int A { get; private set; } // читання - для всіх, а зміна - тільки в класі
        public int B { get => 10; } // тільки для читання - як замінник констант
        public int C { get; init; } // читання + ініціалізація у конструкторі
        public String TypeName { get => this.GetType().Name; }

        // Конструктори: може бути декілька з різними модифікаторами доступу
        public Classes()
        {
            A = 10;
        }

        public Classes(int a) // конструктор з параматрами 
        {
            A = a;
        }

        private Classes(int a, int c)
        {
            A = a;
            C = c;
        }
        // Описання будь-якого конструктора прибирає конструктор за замовчуванням
        public void Demo() // метод, доступний з усіх класів (для методів - ОК)
        {
            Console.WriteLine("Типи даних. Класи.");
            Y = 10;
            Console.WriteLine(Y);
            Console.WriteLine("Type of object: " + TypeName);
        }

        class SubClass // Nested tyoe (nested class) - внутрішній тип (в середині іншого)
        {
            public int Sub { get; set; }
        }
    }
}
/*
Типи даних. Класи.
Типи даних у C# (.NET) - це об'єкти, які формуються (набираються) із
заданого переліку "будівельних блоків". Їх перелік та особливості
використання регулюються положенням CTS (Common Type System)
- є декілька модифікаторів видності: для типів та їх частин
  public, private - для всіх,
  internal - для типів, 
  protected - для елементів
- "будівельними блоками" є:
  = поля
  = методи
  = властивості - нові елементи платформи
  = конструктори
  = вкладені (nested) типи
*/