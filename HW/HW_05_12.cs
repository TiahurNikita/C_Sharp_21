using C_Sharp_21.Library.Books;
using C_Sharp_21.Library.Members;
using C_Sharp_21.Library.Operations;
using C_Sharp_21.TicTacToe;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace C_Sharp_21.HW
{
    internal class HW_05_12
    {
        public void Run()
        {
            //Task1();
            //Task2();
            //Task3();
            //Task4();
            //Task5();
            Task6();
        }
        public void Task6()
        {
            ToDo.List todo = new ToDo.List(10);

            todo.AddTask(new ToDo.Task("English HW", "p. 55-p. 89"));
            todo.AddTask(new ToDo.Task("Math HW", "N 345, 346, 348"));
            todo.AddTask(new ToDo.Task("Ukrainian HW", "p. 66-68, task 3, 5, 6"));
            todo.AddTask(new ToDo.Task("Physics HW", "p. 78-79, task 5, 6"));

            todo.SetStatus(0, ToDo.TaskStatus.InProgress);
            todo.SetStatus(1, ToDo.TaskStatus.Deferred);

            todo.PrintTasks();
            Console.WriteLine();
            todo.PrintTasksWithStatus(ToDo.TaskStatus.NotStarted);

        }
        public void Task5()
        {
            Library.Operations.LibraryOp op = new LibraryOp(10, 20);
            op.AddBook(new Library.Books.Book("Harry Potter", "Roaling", "Fantasy"));
            op.AddBook(new Library.Books.Book("The Hunger Games", "Suzanne Collins", "Dystopia"));

            op.AddMember(new Library.Members.Member("David", 123));
            op.AddMember(new Library.Members.Member("Andriy", 234));
            op.AddMember(new Library.Members.Member("Susan", 567));

            op.PrintBooks();
            Console.WriteLine();
            op.PrintMembers();

            Console.WriteLine(op.TakeBook("Harry Potter", 123) ? "David took Harry Potter" : "Error");
            Console.WriteLine(op.TakeBook("The Hunger Games", 234) ? "Andriy took The Hunger Games" : "Error");
            Console.WriteLine(op.TakeBook("Harry Potter", 567) ? "Susan took Harry Potter" : "Error");


            op.PrintBooks();
            Console.WriteLine();
            op.PrintMembers();

            Console.WriteLine(op.ReturnBook("Harry Potter", 123) ? "David returned Harry Potter" : "Error");

            op.PrintBooks();
            Console.WriteLine();
            op.PrintMembers();
        }
        public void Task4()
        {
            Console.Write("Enter string: ");
            string inp = Console.ReadLine();
            Console.WriteLine($"Result: {Morze.Translator.MorzeToText(inp)}");
        }

        public void Task3()
        {
            Console.Write("Enter string: ");
            string inp = Console.ReadLine();
            Console.WriteLine($"Result: {Morze.Translator.TextToMorze(inp)}");
        }

        public void Task2()
        {
            TicTacToe.Game game = new TicTacToe.Game();
            Random r = new();

            string first = "Player 1", second = "Player 2";
            if (r.Next(2) == 1)
            {
                (first, second) = (second, first);
            }
            Console.WriteLine($"The first to move is {first} (X): ");

            bool firstPlayerMove = true;
            while (game.EmptyCnt() > 0)
            {
                game.PrintBoard();
                if (firstPlayerMove)
                {
                    Console.WriteLine($"---{first} (X) move---");
                    Console.Write("Enter row (1-3): ");
                    int row = Convert.ToInt32(Console.ReadLine());
                    Console.Write("Enter col (1-3): ");
                    int col = Convert.ToInt32(Console.ReadLine());
                    if (game.Move(row - 1, col - 1, Cell.X))
                    {
                        firstPlayerMove = false;
                    }
                    else Console.WriteLine("Incorrect input");
                }
                else
                {
                    Console.WriteLine($"---{second} (O) move---");
                    Console.Write("Enter row (1-3): ");
                    int row = Convert.ToInt32(Console.ReadLine());
                    Console.Write("Enter col (1-3): ");
                    int col = Convert.ToInt32(Console.ReadLine());
                    if (game.Move(row - 1, col - 1, Cell.O))
                    {
                        firstPlayerMove = true;
                    }
                    else Console.WriteLine("Incorrect input");
                }
            }
            game.PrintBoard();
            Cell winner = game.Winner();

            if (winner == Cell.X) Console.WriteLine($"Winner is {first}!");
            else if (winner == Cell.O) Console.WriteLine($"Winner is {second}!");
            else Console.WriteLine("Draw");
        }

        public void Task1()
        {
            TicTacToe.Game game = new TicTacToe.Game();
            TicTacToe.Computer computer = new TicTacToe.Computer();
            Random r = new();
            TicTacToe.Cell player, ai;
            bool playerMove = false;
            player = TicTacToe.Cell.O;
            ai = TicTacToe.Cell.X;
            if (r.Next(2) == 1) { 
                (player, ai) = (ai, player); 
                playerMove = true;
            }
            Console.WriteLine($"You are - {player} the first move is X: ");

            while (game.EmptyCnt() > 0)
            {
                game.PrintBoard();
                if (playerMove)
                {
                    Console.Write("Enter row (1-3): ");
                    int row = Convert.ToInt32(Console.ReadLine());
                    Console.Write("Enter col (1-3): ");
                    int col = Convert.ToInt32(Console.ReadLine());
                    if (game.Move(row - 1, col - 1, player)) playerMove = false;
                    else Console.WriteLine("Incorrect input");
                }
                else
                {
                    Console.WriteLine("---Computer move---");
                    computer.Move(game, player, ai);
                    playerMove = true;
                }
                
            }
            game.PrintBoard();
            Cell winner = game.Winner();

            if (winner == player) Console.WriteLine("You win!");
            else if (winner == ai) Console.WriteLine("You lose:(");
            else Console.WriteLine("Draw");
        }
    }
}

namespace C_Sharp_21.ToDo
{
    public enum TaskStatus
    {
        NotStarted, InProgress, Completed, Deferred
    }
    public class Task
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public TaskStatus Status { get; set; }

        public Task(string name, string description) {
            Name = name;
            Description = description;
            Status = TaskStatus.NotStarted;
        }
    }

    public class List
    {
        private Task[] tasks;
        private int taskCnt;

        public List(int taskNum)
        {
            tasks = new Task[taskNum];
            taskCnt = 0;
        }

        public bool AddTask( Task task)
        {
            if (taskCnt >= tasks.Length) return false;
            tasks[taskCnt] = task;
            taskCnt++;
            return true;
        }

        public bool SetStatus(int i, TaskStatus status)
        {
            if (i < 0 || i >= taskCnt) return false;
            tasks[i].Status = status; 
            return true;
        }

        public void PrintTasks()
        {
            for(int i=0; i<taskCnt; i++)
            {
                Console.WriteLine($"{i} {tasks[i].Name}: {tasks[i].Description}, {tasks[i].Status}");
            }
        }
        public void PrintTasksWithStatus(TaskStatus status)
        {
            for (int i = 0; i < taskCnt; i++)
            {
                if(tasks[i].Status == status)
                    Console.WriteLine($"{i} {tasks[i].Name}: {tasks[i].Description}");
            }
        }
    }
}

namespace C_Sharp_21.Library.Operations
{
    public class LibraryOp
    {
        private Library.Books.Book[] books;
        private int bookCnt = 0;

        private Library.Members.Member[] members;
        private int memberCnt = 0;

        public LibraryOp(int books_available, int members_num)
        {
            books = new Library.Books.Book[books_available];
            members = new Library.Members.Member[members_num];
            bookCnt = 0;
            memberCnt = 0;
        }

        public Library.Books.Book SearchBook(string name)
        {
            for (int i = 0; i < bookCnt; i++)
                if (books[i].Name == name) return books[i];
            return null;
        }

        public Library.Members.Member SearchMember(int ticketNum)
        {
            for (int i = 0; i < memberCnt; i++)
                if (members[i].TicketNumber == ticketNum) return members[i];
            return null;
        }

        public bool AddBook(Library.Books.Book book)
        {
            if (bookCnt >= books.Length) return false;
            books[bookCnt] = book;
            bookCnt++;
            return true;
        }
        public bool AddMember(Library.Members.Member memb)
        {
            if (memberCnt >= members.Length || SearchMember(memb.TicketNumber) != null) return false;
            members[memberCnt] = memb;
            memberCnt++;
            return true;
        }

        public bool TakeBook(string name, int ticketNum)
        {
            Library.Members.Member memb = SearchMember(ticketNum);
            Library.Books.Book book = SearchBook(name);
            if (memb == null || book == null || !book.Available) return false;
            memb.Books++;
            book.Available = false;
            return true;
        }
        public bool ReturnBook(string name, int ticketNum)
        {
            Library.Members.Member memb = SearchMember(ticketNum);
            Library.Books.Book book = SearchBook(name);
            if (memb == null || book == null || book.Available || memb.Books<=0) return false;
            memb.Books--;
            book.Available = true;
            return true;
        }

        public void PrintBooks()
        {
            Console.WriteLine("---Library---");
            for (int i = 0; i < bookCnt; i++) {
                Console.WriteLine($"\"{books[i].Name}\", {books[i].Author}, {books[i].Genre}, {(books[i].Available ? "Available" : "Not available")}");
            }
        }
        public void PrintMembers()
        {
            Console.WriteLine("---Members---");
            for (int i = 0; i < memberCnt; i++)
            {
                Console.WriteLine($"{members[i].Name}, Ticket: {members[i].TicketNumber}, Taken books: {members[i].Books}");
            }
        }
    }
}

namespace C_Sharp_21.Library.Books
{
    public class Book
    {
        public string Name { get; set; }
        public string Author { get; set; }
        public string Genre { get; set; }
        public bool Available { get; set; }

        public Book(string name, string author, string genre) {
            Name = name;
            Author = author;
            Genre = genre;
            Available = true;
        }
    }
}

namespace C_Sharp_21.Library.Members
{
    public class Member
    {
        public string Name { get; set; }
        public int TicketNumber { get; set; }
        public int Books { get; set; }

        public Member(string name, int ticketNumber)
        {
            Name = name;
            TicketNumber = ticketNumber;
            Books = 0;
        }
    }
}

namespace C_Sharp_21.Morze
{ 
    public static class Translator
    {
        private static char[] Symbols =
        {
            'A', 'B', 'C', 'D', 'E', 'F', 'G', 'H', 'I', 'J',
            'K', 'L', 'M', 'N', 'O', 'P', 'Q', 'R', 'S', 'T',
            'U', 'V', 'W', 'X', 'Y', 'Z',
            '0', '1', '2', '3', '4', '5', '6', '7', '8', '9'
        };

        private static string[] Codes =
        {
            ".-",   "-...", "-.-.", "-..",  ".",    "..-.", "--.",  "....", "..",   ".---",
            "-.-",  ".-..", "--",   "-.",   "---",  ".--.", "--.-", ".-.",  "...",  "-",
            "..-",  "...-", ".--",  "-..-", "-.--", "--..",
            "-----", ".----", "..---", "...--", "....-", ".....", "-....", "--...", "---..", "----."
        };

        public static string TextToMorze(string txt)
        {
            StringBuilder sb = new();
            txt = txt.ToUpper();
            foreach(char c in txt)
            {
                if(c==' ')
                {
                    sb.Append("/ ");
                    continue;
                }
                for(int i = 0; i<Symbols.Length; i++)
                {
                    if (c==Symbols[i])
                    {
                        sb.Append(Codes[i]+' ');
                        break;
                    }
                }
            }
            return sb.ToString();
        }

        public static string MorzeToText(string txt)
        {
            StringBuilder sb = new();
            string[] code = txt.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            for(int i = 0; i < code.Length; i++)
            {
                string c = code[i];
                if (c == "/") { 
                    sb.Append(' ');
                    continue;
                }
                for (int j = 0; j < Symbols.Length; j++)
                {
                    if (c == Codes[j])
                    {
                        sb.Append((char)Symbols[j]);
                        break;
                    }
                }
            }
            return sb.ToString();
        }
    }
}

namespace C_Sharp_21.TicTacToe
{
    public enum Cell
    {
        None,
        X,
        O
    }

    public class Game
    {
        private Cell[,] board = new Cell[3, 3];
        public Cell[,] Board {
            get => board;
            private set => board = value;
        }

        public Game() {
            for (int i = 0; i < 3; i++) {
                for (int j = 0; j < 3; j++) {
                    Board[i, j] = Cell.None;
                }
            }
        }

        public bool Move(int x, int y, Cell player) {
            if (x < 0 || x > 2 || y < 0 || y > 2 || Board[x, y] != Cell.None) return false;
            Board[x, y] = player;
            return true;
        }

        public Cell Winner() {
            for (int i = 0; i < 3; i++)
            {
                if ((Board[i, 0] != Cell.None) && (Board[i, 0] == Board[i, 1]) && (Board[i, 0] == Board[i, 2]))
                {
                    return Board[i, 0];
                }
                if ((Board[0, i] != Cell.None) && (Board[0, i] == Board[1, i]) && (Board[0, i] == Board[2, i]))
                {
                    return Board[0, i];
                }
            }
            if((Board[0, 0] != Cell.None) && (Board[0, 0] == Board[1, 1]) && (Board[0, 0] == Board[2, 2]))
            {
                return Board[0, 0];
            }
            if ((Board[0, 2] != Cell.None) && (Board[0, 2] == Board[1, 1]) && (Board[2, 0] == Board[1, 1]))
            {
                return Board[0, 2];
            }

            return Cell.None;
        }

        public int EmptyCnt()
        {
            if (Winner() != Cell.None) return 0;
            int cnt = 0;
            for (int i = 0; i < 3; i++)
            {
                for (int j = 0; j < 3; j++)
                {
                    if (Board[i, j] == Cell.None) cnt++;
                }
            }
            return cnt;
        }

        public void PrintBoard()
        {
            Console.WriteLine("\n   1  2  3");
            Console.WriteLine("  ---------");
            for (int i = 0; i < 3; i++)
            {
                Console.Write($"{i + 1} ");
                for (int j = 0; j < 3; j++)
                {
                    char symb;
                    switch (Board[i, j])
                    {
                        case Cell.O: symb = 'O'; break;
                        case Cell.X: symb = 'X'; break;
                        default: symb = '*'; break;
                    }
                    Console.Write($"|{symb}|");
                }
                Console.WriteLine();
                Console.WriteLine("  ---------");
                
            }
            Console.WriteLine();
        }
    }

    public class Computer
    {
        public void Move(Game game, Cell player, Cell ai) {
            int emptyCnt = game.EmptyCnt();
            int c = 0;
            int[,] empty = new int[emptyCnt, 2];
            for (int i = 0; i < 3; i++)
            {
                for (int j = 0; j < 3; j++)
                {
                    if(game.Board[i, j] == Cell.None)
                    {
                        empty[c, 0] = i;
                        empty[c, 1] = j;
                        c++;
                        
                        game.Board[i, j] = ai;
                        if (game.Winner() == ai) return;
                        game.Board[i, j] = Cell.None;
                    }
                }
            }
            for (int i = 0; i < emptyCnt; i++)
            { 
                int x = empty[i, 0], y = empty[i, 1];
                game.Board[x, y] = player;
                if (game.Winner() == player)
                {
                    game.Board[x, y] = ai;
                    return;
                }
                game.Board[x, y] = Cell.None;
            }
            if(game.Board[1, 1] == Cell.None)
            {
                game.Board[1, 1] = ai;
                return;
            }

            if (emptyCnt > 0)
            {
                Random r = new Random();
                int move = r.Next(emptyCnt);
                int x = empty[move, 0], y = empty[move, 1];
                game.Board[x, y] = ai;
            }
        }
    }
}