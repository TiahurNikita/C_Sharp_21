using C_Sharp_21.Oop;
using C_Sharp_21.ToDo;
using System;
using System.Collections.Generic;
using System.Text;

namespace C_Sharp_21.HW
{
    internal class HW_13_12
    {
        public void Run()
        {
            //Task123();
            //Task4();
            Task5();
        }

        public void Task5()
        {
            Console.WriteLine("Task 5");
            PasswordValidator pass1 = new PasswordValidator("hello");
            PasswordValidator pass2 = new PasswordValidator("helloWorld123");
            EmailValidator email1 = new EmailValidator("mail@gmail.com");
            EmailValidator email2 = new EmailValidator("mailgmail.com");
            EmailValidator email3 = new EmailValidator("mailgmail.co@m");
            EmailValidator email4 = new EmailValidator("ma il@gmail.com");

            if (pass1 is IValidator p1 && pass2 is IValidator p2)
            {
                Console.WriteLine($"{p1}, Validated: {p1.Validate()}");
                Console.WriteLine($"{p2}, Validated: {p2.Validate()}");
            }
            Console.WriteLine();
            if (email1 is IValidator e1 && email2 is IValidator e2 
                && email3 is IValidator e3 && email4 is IValidator e4)
            {
                Console.WriteLine($"{e1}, Validated: {e1.Validate()}");
                Console.WriteLine($"{e2}, Validated: {e2.Validate()}");
                Console.WriteLine($"{e3}, Validated: {e3.Validate()}");
                Console.WriteLine($"{e4}, Validated: {e4.Validate()}");
            }
        }

        public void Task4 (){
            Console.WriteLine("Task 4");
            Radio radio = new Radio("Some old radio");
            Television television = new Television("Samsung TV");
            if (television is IRemoteControl tv) { 
                tv.SetChannel(5);
                tv.TurnOn();
                tv.TurnOn();
                tv.SetChannel(5);
                tv.TurnOff();
            }
            Console.WriteLine();
            if (radio is IRemoteControl r) { 
                r.TurnOn();
                r.SetChannel(5);
                r.TurnOff();
            }
        }

        public void Task123()
        {
            Array arr = new() { Data = [6, 1, 2, 0, 3, 4, 5, 3, 3, 1, 2, 5] };
            if (arr is IOutput otp)
            {
                otp.Show();
                Console.WriteLine();
            }

            Console.WriteLine($"Task 1");
            if (arr is ICalc clc)
            {
                Console.WriteLine($"Greater than 5: {clc.Greater(5)} number(s)");
                Console.WriteLine($"Less than 3: {clc.Less(3)} number(s)");
            }

            Console.WriteLine($"Task 2");
            if (arr is IOutput2 io2)
            {
                io2.ShowOdd();
                io2.ShowEven();
            }
            Console.WriteLine($"Task 3");
            if (arr is ICalc2 ic2)
            {
                Console.WriteLine($"Distinct count: {ic2.CountDistinct()} number(s)");
                Console.WriteLine($"\"3\" count: {ic2.EqualToValue(3)} element(s)");
            }
        }
    }

    //Task 5

    interface IValidator
    {
        bool Validate();
    }

    class PasswordValidator : IValidator
    {
        public String Password { get; set; } = null!;

        public PasswordValidator(String password) {
            Password = password;
        }

        public bool Validate() => (!String.IsNullOrWhiteSpace(Password) 
            && Password.Length >= 10 && Password.Any(char.IsUpper) 
            && Password.Any(char.IsLower) && Password.Any(char.IsDigit));

        public override string ToString() => $"Password: {Password}";
    }

    class EmailValidator : IValidator
    {
        public String Email { get; set; } = null!;

        public EmailValidator(String email)
        {
            Email = email;
        }

        public bool Validate()
        {
            if (String.IsNullOrWhiteSpace(Email) || Email.Contains(' ')) return false;
            int i = Email.IndexOf('@');
            if (i <= 0 || i != Email.LastIndexOf('@')) return false;
            int d = Email.IndexOf('.', i+1);
            
            if(d <= i+1 || d >= Email.Length - 1) return false;
            return true;
        }

        public override string ToString() => $"Email: {Email}";
    }

    //Task 4

    interface IRemoteControl
    {
        void TurnOn();
        void TurnOff();
        void SetChannel(int channel);
    }

    class Television : IRemoteControl
    {
        public String Name { get; set; } = null!;
        public bool IsTurnedOn { get; private set; } = false;
        public int Channel { get; private set; } = 1;

        public Television(String name) { Name = name; }

        public void SetChannel(int channel)
        {
            if (channel <= 0) throw new ArgumentOutOfRangeException("TV channel cannot be <= 0");
            if (!IsTurnedOn)
            {
                Console.WriteLine($"Turn ON (TV) {Name} before changing the channel");
                return;
            }
            Channel = channel;
            Console.WriteLine($"(TV) {Name} channel switched to {channel}");
        }

        public void TurnOff()
        {
            if (!IsTurnedOn) { Console.WriteLine($"(TV) {Name} is already turned OFF");  return; }
            IsTurnedOn = false;
            Console.WriteLine($"(TV) {Name} is turned OFF");
        }

        public void TurnOn()
        {
            if (IsTurnedOn) { Console.WriteLine($"(TV) {Name} is already turned ON"); return; }
            IsTurnedOn = true;
            Console.WriteLine($"(TV) {Name} is turned ON");
        }
    }

    class Radio : IRemoteControl
    {
        public String Name { get; set; } = null!;
        public bool IsTurnedOn { get; private set; } = false;
        public int Channel { get; private set; } = 1;

        public Radio(String name) { Name = name; }

        public void SetChannel(int channel)
        {
            if (channel <= 0) throw new ArgumentOutOfRangeException("Radio channel cannot be <= 0");
            if (!IsTurnedOn)
            {
                Console.WriteLine($"Turn ON (Radio) {Name} before changing the channel");
                return;
            }
            Channel = channel;
            Console.WriteLine($"(Radio) {Name} channel switched to {channel}");
        }

        public void TurnOff()
        {
            if (!IsTurnedOn) { Console.WriteLine($"(Radio) {Name} is already turned OFF"); return; }
            IsTurnedOn = false;
            Console.WriteLine($"(Radio) {Name} is turned OFF");
        }

        public void TurnOn()
        {
            if (IsTurnedOn) { Console.WriteLine($"(Radio) {Name} is already turned ON"); return; }
            IsTurnedOn = true;
            Console.WriteLine($"(Radio) {Name} is turned ON");
        }
    }

    // Task 1-3
    interface ICalc2
    {
        int CountDistinct(); //— повертає кількість унікальних значень у контейнері даних;
        int EqualToValue(int valueToCompare); //— повертає кількість значень рівних valueToCompare.
    }

    interface IOutput2
    {
        void ShowEven();
        void ShowOdd();
    }

    interface ICalc
    {
        int Less(int valueToCompare); // — повертає кількість значень менших, ніж valueToCompare;
        int Greater(int valueToCompare); //— повертає кількість значень більших, ніж valueToCompare.
    }

    interface IOutput
    {
        void Show();
        void Show(String addon);
    }

    class Array : IOutput, ICalc, IOutput2, ICalc2
    {
        public int[] Data { set; get; } = [];

        public int Greater(int valueToCompare) => Data.Count(x => x > valueToCompare);

        public int Less(int valueToCompare) => Data.Count(x => x < valueToCompare);

        public void Show()
        {
            Console.Write(String.Join(", ", Data));
        }

        public void Show(string addon)
        {
            Show();
            Console.WriteLine(addon);
        }

        public void ShowEven() => Console.WriteLine(String.Join(", ", Data.Where(x => x % 2 == 0)));

        public void ShowOdd() => Console.WriteLine(String.Join(", ", Data.Where(x => x % 2 != 0)));

        public int CountDistinct() => Data.Distinct().Count();

        public int EqualToValue(int valueToCompare) => Data.Count(x => x == valueToCompare);
    }
}
