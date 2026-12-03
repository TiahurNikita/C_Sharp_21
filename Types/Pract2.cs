using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C_Sharp_21.Types
{
    internal class Pract2
    {
        /*Користувач вводить з клавіатури в рядок набір символів від 0-9. 
         * Необхідно перетворити рядок у число цілого типу. 
         * Передбачити випадок виходу за межі діапазону, 
         * що визначається типом int. Використовуйте механізм виключень.*/

        /*
         Користувач вводить з клавіатури в рядок набір 0 і 1. 
        Необхідно перетворити рядок у число цілого типу в десятковому поданні. 
        Передбачити випадок виходу за межі діапазону, що визначається типом int, 
        неправильне введення. Використовуйте механізм виключень.
         */

        public void Start()
        {
            Console.WriteLine("Практика 2");
            //StartTask1();
            //StartTask2();
            Task4();
        }

        public void StartTask2()
        {
            try
            {
                Task2();
            }
            catch (NullReferenceException ex)
            {
                Console.WriteLine($"Execution error: {ex.Message}");
            }
            catch (FormatException ex)
            {
                Console.WriteLine($"Procession error: {ex.Message}");
            }
            catch (OverflowException ex)
            {
                Console.WriteLine($"Evaluation error: {ex.Message}");
            }
        }

        private void Task2()
        {
            Console.WriteLine("Enter binary number and press Enter: ");
            String? numString = Console.ReadLine();
            if (numString == null)
            {
                throw new NullReferenceException("NULL got as ReadLine");
            }
            if (numString.Length == 0)
            {
                throw new FormatException("Empty string conversion impossible");
            }
            long res = 0;
            foreach (char c in numString)
            {
                int digit = (int)(c - '0');
                if (digit < 0 || digit > 1)
                {
                    throw new FormatException($"Non-binary-digit symbol '{c}' (code {(int)c}) detected");
                }
                res = res * 2 + digit;
            }
            if (res > int.MaxValue)
            {
                throw new OverflowException("Integer overflow: number too big");
            }
            Console.WriteLine($"Integer value: {res}");
        }

        public void StartTask1()
        {
            try
            {
                Task1();
            }
            catch (NullReferenceException ex)
            {
                Console.WriteLine($"Execution error: {ex.Message}");
            }
            catch (FormatException ex)
            {
                Console.WriteLine($"Procession error: {ex.Message}");
            }
            catch (OverflowException ex)
            {
                Console.WriteLine($"Evaluation error: {ex.Message}");
            }
        }
        private void Task4()
        {
            Console.Write("Enter excetion with nubmers and '*': ");
            String? expr = Console.ReadLine();
            long res = 1;
            try
            {
                String[] parts = expr.Split('*');
                foreach (string str in parts)
                {
                    res *= IntFromString(str);
                }
                Console.WriteLine($"Result: {res}");
            }
            catch (NullReferenceException ex)
            {
                Console.WriteLine($"Execution error: {ex.Message}");
            }
            catch (FormatException ex)
            {
                Console.WriteLine($"Procession error: {ex.Message}");
            }
            catch (OverflowException ex)
            {
                Console.WriteLine($"Evaluation error: {ex.Message}");
            }

        }

        private void Task1()
        {
            Console.WriteLine("Enter number and press Enter: ");
            String? numString = Console.ReadLine();
            if (numString == null) {
                throw new NullReferenceException("NULL got as ReadLine");
            }
            if (numString.Length == 0) {
                throw new FormatException("Empty string conversion impossible");
            }
            long res = 0;
            foreach (char c in numString) {
                int digit = (int)(c - '0');
                if (digit < 0 || digit > 9) {
                    throw new FormatException($"Non-digit symbol '{c}' (code {(int)c}) detected");
                }
                res = res * 10 + digit;
            }
            if (res > int.MaxValue)
            {
                throw new OverflowException("Integer overflow: number too big");
            }
            Console.WriteLine($"Integer value: {res}");
        }
        private int IntFromString(String? str) {
            if (str == null)
            {
                throw new NullReferenceException("NULL got as ReadLine");
            }
            if (str.Length == 0)
            {
                throw new FormatException("Empty string conversion impossible");
            }
            long res = 0;
            foreach (char c in str)
            {
                int digit = (int)(c - '0');
                if (digit < 0 || digit > 9)
                {
                    throw new FormatException($"Non-digit symbol '{c}' (code {(int)c}) detected");
                }
                res = res * 10 + digit;
            }
            if (res > int.MaxValue)
            {
                throw new OverflowException("Integer overflow: number too big");
            }
            return (int)res;
        }
    }
}
