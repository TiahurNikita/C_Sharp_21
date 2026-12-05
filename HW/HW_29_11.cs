using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C_Sharp_21.HW
{
    internal class HW_29_11
    {
        public void Run()
        {
            //StartTask1();
            StartTask2();
            //StartTask3();
            //StartTask4();
            //StartTask5();
        }
        public void StartTask5()
        {
            try
            {
                Task5();
            }
            catch (ArgumentOutOfRangeException ex)
            {
                Console.WriteLine($"ArgumentOutOfRangeException: {ex.Message}");
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"ArgumentException: {ex.Message}");
            }
            catch (InvalidOperationException ex)
            {
                Console.WriteLine($"InvalidOperationException: {ex.Message}");
            }
            catch (FormatException ex)
            {
                Console.WriteLine($"FormatException: {ex.Message}");
            }
        }

        private void Task5()
        {
            BankAccount ba1 = new BankAccount();
            ba1.Input();
            ba1.Print();
            Console.WriteLine();

            BankAccount ba2 = new BankAccount("MyName", 500);
            ba2.Print();

            ba2.Deposit(20.6);
            ba2.Withdraw(250);
            ba2.Withdraw(600);
        }

        class BankAccount
        {
            private String name = "Name";
            private double balance = 0;
            public String Name
            {
                get => name;
                set
                {
                    if (value == null || value.Length == 0)
                        throw new ArgumentException("Name cannot be empty");
                    for (int i = 0; i < value.Length; i++)
                    {
                        if ((char.ToUpper(value[i]) < 'A' || char.ToUpper(value[i]) > 'Z') && value[i] != ' ')
                        {
                            throw new ArgumentException("Name must contain only letters and \' \'");
                        }
                    }
                    name = value;
                }

            }

            public double Balance
            {
                get => balance;
                private set
                {
                    if (value < 0)
                    {
                        throw new ArgumentOutOfRangeException(nameof(balance), "Balance cannot be less than 0$");
                    }
                    balance = value;
                }
            }
            public BankAccount() { 
            }

            public BankAccount(string name)
            {
                Name = name;
            }
            public BankAccount(string name, double balance)
            {
                Name = name;
                Balance = balance;
            }

            public void Deposit(double amount) {
                if(amount < 0)
                {
                    throw new ArgumentOutOfRangeException(nameof(amount), "Deposit amount cannot be less than 0$");
                }
                Balance += amount;
                Console.WriteLine($"{Name}, your balance is now {Balance}$");
            }
            public void Withdraw(double amount)
            {
                if (amount < 0)
                {
                    throw new ArgumentOutOfRangeException(nameof(amount), "Withdraw amount cannot be less than 0$");
                }
                if(Balance<amount)
                {
                    throw new InvalidOperationException($"Not enough fund on the account! Got: {amount}$ with balance: {Balance}$");
                }
                Balance -= amount;
                Console.WriteLine($"{Name}, your balance is now {Balance}$");
            }
            public void Input()
            {
                Console.Write("Enter account owner: ");
                Name = Console.ReadLine();
                Console.Write("Enter initial balance: ");
                Balance = Convert.ToDouble(Console.ReadLine());
            }

            public void Print()
            {
                Console.WriteLine($"{Name}, you have {Balance}$ on your account");
            }

        }

        public void StartTask4()
        {
            try
            {
                Task4();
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
            Console.WriteLine("Enter logical expression: ");
            String ? expr = Console.ReadLine();
            if (expr == null)
            {
                throw new NullReferenceException("NULL got as ReadLine");
            }
            if (expr.Length == 0)
            {
                throw new FormatException("Empty string conversion impossible");
            }
            int op_start = -1;
            for (int i=0; i<expr.Length; i++) {
                char c = expr[i];
                if(c=='>' || c == '<' || c=='=' || c == '!')
                {
                    op_start = i;
                    break;
                }
            }
            if (op_start == -1) {
                throw new FormatException("Operator cannot be found");
            }
            if (op_start == 0) {
                throw new FormatException("Left number is empty");
            }
            string op = expr[op_start].ToString();
            if (op_start + 1 < expr.Length && expr[op_start + 1] == '=')
            {
                op += expr[op_start + 1];
            }
            if (op == "=" || op == "!")
            {
                throw new FormatException($"Invalid operator \'{op}\'");
            }
            int second_start = op_start + op.Length;
            if (second_start >= expr.Length)
            {
                throw new FormatException("Right number is empty");
            }

            int a, b;
            if (expr[0] == '-') a = -IntFromString(expr[1..op_start]);
            else a = IntFromString(expr[..op_start]);
            if (expr[second_start] == '-') b = -IntFromString(expr[(second_start + 1)..]);
            else b = IntFromString(expr[second_start..]);
            bool res;
            switch (op) {
                case ">": res = a > b; break;
                case ">=": res = a >= b; break;
                case "<": res = a < b; break;
                case "<=": res = a <= b; break;
                case "==": res = a == b; break;
                case "!=": res = a != b; break;
                default: throw new FormatException($"Invalid operator \'{op}\'");
            }
            Console.WriteLine(res ? "true" : "false");
        }

        public void StartTask3()
        {
            try
            {
                Task3();
            }
            catch (ArgumentOutOfRangeException ex)
            {
                Console.WriteLine($"ArgumentOutOfRangeException: {ex.Message}");
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"ArgumentException: {ex.Message}");
            }
        }

        private void Task3()
        {
            Passport pass1 = new Passport();
            pass1.Input();
            pass1.Print();
            Console.WriteLine();

            Passport pass2 = new Passport("012334567", "Vasya Petkin", "01.01.2020", "01.01.2030");
            pass2.Print();
            Console.WriteLine();

            pass2.Date = "01.a0.2021";
        }

        class Passport
        {
            private String passNum = "012345678";
            private String name = "Name";
            private String date = "01.01.2001";
            private String dueDate = "10.10.2005";

            public String PassNum{
                get => passNum; 
                set
                {
                    if (value == null || value.Length == 0)
                    {
                        throw new ArgumentException("Passport number cannot be empty");
                    }
                    if (value.Length != 9)
                    {
                        throw new ArgumentException("Passport number must contain 9 characters");
                    }
                    for (int i = 0; i < 9; i++) {
                        if (value[i] < '0' || value[i] > '9') {
                            throw new ArgumentException("Passport number must contain only digits");
                        }
                    }
                    passNum = value;
                }

            }

            public String Name
            {
                get => name;
                set
                {
                    if (value == null || value.Length == 0)
                        throw new ArgumentException("Name cannot be empty");
                    for (int i = 0; i < value.Length; i++)
                    {
                        if ((char.ToUpper(value[i]) < 'A' || char.ToUpper(value[i]) > 'Z') && value[i]!=' ')
                        {
                            throw new ArgumentException("Name must contain only letters and \' \'");
                        }
                    }
                    name = value;
                }

            }

            public String Date
            {
                get => date;
                set
                {
                    if (value == null || value.Length == 0)
                        throw new ArgumentException("Date cannot be empty");
                    if (value.Length != 10)
                    {
                        throw new ArgumentException("Date must contain 10 characters");
                    }
                    if (value[2] != '.' || value[5]!='.')
                    {
                        throw new ArgumentException("Date must be separated by \'.\'");
                    }
                    for (int i = 0; i < 10; i++)
                    {
                        if (i==2||i==5) continue;
                        if (value[i] < '0' || value[i] > '9')
                        {
                            throw new ArgumentException($"Invalid symbol in date \'{value[i]}\' in pos {i}");
                        }
                    }
                    int day = Convert.ToInt32(value[..2]);
                    int month = Convert.ToInt32(value[3..5]);
                    int year = Convert.ToInt32(value[6..]);
                    if (day < 1 || day > 31) {
                        throw new ArgumentOutOfRangeException(nameof(Date), "Day must be between 1 and 31");
                    }
                    if (month < 1 || month > 12)
                    {
                        throw new ArgumentOutOfRangeException(nameof(Date), "Month must be between 1 and 12");
                    }
                    if (year < 1991 || year > 2026)
                    {
                        throw new ArgumentOutOfRangeException(nameof(Date), "Year must be between 1991 and 2026");
                    }
                    date = value;
                }
            }

            public String DueDate
            {
                get => dueDate;
                set
                {
                    if (value == null || value.Length == 0)
                        throw new ArgumentException("Date cannot be empty");
                    if (value.Length != 10)
                    {
                        throw new ArgumentException("Date must contain 10 characters");
                    }
                    if (value[2] != '.' || value[5] != '.')
                    {
                        throw new ArgumentException("Date must be separated by \'.\'");
                    }
                    for (int i = 0; i < 10; i++)
                    {
                        if (i == 2 || i == 5) continue;
                        if (value[i] < '0' || value[i] > '9')
                        {
                            throw new ArgumentException($"Invalid symbol in date \'{value[i]}\' in pos {i}");
                        }
                    }
                    int day = Convert.ToInt32(value[..2]);
                    int month = Convert.ToInt32(value[3..5]);
                    int year = Convert.ToInt32(value[6..]);
                    if (day < 1 || day > 31)
                    {
                        throw new ArgumentOutOfRangeException(nameof(DueDate), "Day must be between 1 and 31");
                    }
                    if (month < 1 || month > 12)
                    {
                        throw new ArgumentOutOfRangeException(nameof(DueDate), "Month must be between 1 and 12");
                    }
                    if (year < 1991 || year > 2036)
                    {
                        throw new ArgumentOutOfRangeException(nameof(DueDate), "Year must be between 1991 and 2036");
                    }
                    dueDate = value;
                }
            }

            public Passport()
            {

            }

            public Passport(string passNum)
            {
                PassNum = passNum;
            }

            public Passport(string passNum, string name)
            {
                PassNum = passNum;
                Name = name;
            }

            public Passport(string passNum, string name, string date)
            {
                PassNum = passNum;
                Name = name;
                Date = date;
            }

            public Passport(string passNum, string name, string date, string dueDate)
            {
                PassNum = passNum;
                Name = name;
                Date = date;
                DueDate = dueDate;
            }

            public void Input()
            {
                Console.Write("Enter passport number: ");
                PassNum = Console.ReadLine();
                Console.Write("Enter full name: ");
                Name = Console.ReadLine();
                Console.Write("Enter give date: ");
                Date = Console.ReadLine();
                Console.Write("Enter due date: ");
                DueDate = Console.ReadLine();
            }

            public void Print()
            {
                Console.WriteLine($"Passport number: {PassNum}");
                Console.WriteLine($"Full name: {Name}");
                Console.WriteLine($"Give date: {Date}");
                Console.WriteLine($"Due date: {DueDate}");
            }
        }

        public void StartTask2()
        {
            try
            {
                WordToNumber();
            }
            catch (NullReferenceException ex)
            {
                Console.WriteLine($"Execution error: {ex.Message}");
            }
            catch (FormatException ex)
            {
                Console.WriteLine($"Procession error: {ex.Message}");
            }
        }

        private void WordToNumber()
        {
            Console.WriteLine("Enter number (zero-nine): ");
            String? inp = Console.ReadLine();
            if (inp == null)
            {
                throw new NullReferenceException("NULL got as ReadLine");
            }
            if (inp.Length == 0)
            {
                throw new FormatException("Empty string conversion impossible");
            }
            String word = "";
            foreach (char c in inp)
            {
                word += char.ToLower(c);
            }
            int res;
            switch (word)
            {
                case "zero": res = 0; break;
                case "one": res = 1; break;
                case "two": res = 2; break;
                case "three": res = 3; break;
                case "four": res = 4; break;
                case "five": res = 5; break;
                case "six": res = 6; break;
                case "seven": res = 7; break;
                case "eight": res = 8; break;
                case "nine": res = 9; break;
                default:
                    throw new FormatException($"Unknown input word: \'{inp}\'");
            }
            Console.WriteLine($"Result: {res}");
        }

        public void StartTask1()
        {
            try
            {
                Calculator();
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
            catch (ArgumentOutOfRangeException ex)
            {
                Console.WriteLine($"ArgumentOutOfRangeException error: {ex.Message}");
            }
        }

        private void Calculator()
        {
            Console.WriteLine("Enter base system (2-16): ");
            int baseSystem = IntFromString(Console.ReadLine());
            if(baseSystem<2||baseSystem>16)
            {
                throw new ArgumentOutOfRangeException(nameof(baseSystem), "Base system must be between 2 and 16");
            }
            Console.WriteLine("Enter result system (2-16): ");
            int resultSystem = IntFromString(Console.ReadLine());
            if (resultSystem < 2 || resultSystem > 16)
            {
                throw new ArgumentOutOfRangeException(nameof(resultSystem), "Result system must be between 2 and 16");
            }
            Console.WriteLine("Enter number: ");
            String? numString = Console.ReadLine();
            if (numString == null)
            {
                throw new NullReferenceException("NULL got as ReadLine");
            }
            if (numString.Length == 0)
            {
                throw new FormatException("Empty string conversion impossible");
            }
            long inDecimal = 0;
            foreach (char base_c in numString)
            {
                char c = char.ToUpper(base_c);
                int digit;
                if (c>='0'&&c<='9')
                    digit = (int)(c - '0');
                else if(c>='A'&&c<='F')
                {
                    digit = (int)(c - 'A' + 10);
                }
                else
                {
                    throw new FormatException($"Invalid symbol '{base_c}' (code {(int)base_c}) detected");
                }
                if(digit>=baseSystem) throw new FormatException($"Invalid symbol '{base_c}' (code {(int)base_c}) detected");
                inDecimal = inDecimal * baseSystem + digit;
                if (inDecimal > int.MaxValue)
                {
                    throw new OverflowException("Integer overflow: number too big");
                }
            }
            
            String resString = "";
            if (inDecimal == 0) resString = "0";
            while (inDecimal > 0)
            {
                long t = inDecimal % resultSystem;
                char symb;
                if (t<10) symb = (char)('0'+ t);
                else symb = (char)('A' + (t - 10));
                resString = symb + resString;
                inDecimal /= resultSystem;
            }
            Console.WriteLine($"Result in {resultSystem}: {resString}");
        }

        private int IntFromString(String? str)
        {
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
                if (res > int.MaxValue)
                {
                    throw new OverflowException("Integer overflow: number too big");
                }
            }
            
            return (int)res;
        }
    }
}
