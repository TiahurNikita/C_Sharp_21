using System.Text;

namespace C_Sharp_21 // простори імен групують класи
{
    internal class Program // весь код групується у класах (методах) 
    {                      // поза класами код не створюється
        static void Main(string[] args)    // першим запускається цей метод
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;
            Console.WriteLine("Платформа Microsoft .NET та мова програмування C#");
            ////new Intro.VarsTypes().Run(); // Видаляти об'єкти немає потреби
            ////new Intro.Arrays().Run();
            //new Intro.Strings().Run();
            //// За це відповідає окремий модуль платформи - GC Garbage Collector
            //Homework
            /*
            //new HW.HW_22_11().Task1();
            //new HW.HW_22_11().Task2();
            //new HW.HW_22_11().Task3_8();
            //new HW.HW_22_11().Task4();
            //new HW.HW_22_11().Task5();
            //new HW.HW_22_11().Task6();
            //new HW.HW_22_11().Task7();
            //new HW.HW_22_11().Task9();*/
            //new Types.Classes().Demo();
            //new Types.Pract1().Start();
            //Console.WriteLine("Передано параметри: ");
            //foreach(String arg in args)
            //{
            //    Console.WriteLine(arg);
            //}
            //new Intro.Exceptions().Run();
            //new Types.Pract2().Start();
            //Homework
            //new HW.HW_28_11().Run();
            //new HW.HW_29_11().Run();
            //new Types.Structures().Run();
            //new Types.Enums().Run();
            //new Types.Pract3().Run();
            //new HW.HW_05_12().Run();
            //new HW.HW_06_12().Run();
            //new Oop.Inheritance().Run();
            //new Oop.Interfaces().Run();
            //new Oop.Pract7().Run();
            //new HW.HW_12_12().Run();
            //new HW.HW_13_12().Run();
            //new Generics.Intro().Run();
            //new Generics.Delegates().Run();
            //new Generics.PractDelegates().Run();
            //new HW.HW_19_12().Run();
            new HW.HW_20_12().Run();
        }
    }
}

/*
Платформа Microsoft .NET та мова програмування C#
C# (C-Sharp) - мова 4 покоління (4GL), що базується на платформі .NET
Загальна ідея:
програма мовою C# компілюється (транслюється) до проміжної мови
 MSIL (Microsoft Intermediate Language), схожою на Асемблер.
Цей файл з проміжним байт-кодом є виконавчим (.exe) і опрацьовується
платформою, яка "на льоту" (just in time, JIT) докомпільовує його
до процесорного коду, який реально виконується.

JScript----\          |     |
VisualBasic-\         |.NET |
C# (text) --> MSIL -->| JIT |---> CPU
F# ---------/         |     |
C++.NET----/          |     |
                      Managed     Unmanaged

Така схема виконання дозволяє зробити мову програмування придатною
для різних операційних платформ (Windows, Linux, Mac, Android тощо)
для яких випускаються різні збірки .NET, які приймають однакові програми.

IDE (Integrated Development Equipment - устаткування розробника)
 Microsoft Visual Studio
 Jetbrains Rider
 Mono
 VS Code

CLR - Common Language Runtime - середовище виконання (спільне для різних мов)
JIT - Just In Time Compiller - компілятор виконання (перетворювач IL коду
      до процесорного)
FCL - Framework Class Library - набір бібліотек класів для використання
      у програмах .NET
*/