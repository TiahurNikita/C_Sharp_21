using C_Sharp_21.LinkedList;
using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;

namespace C_Sharp_21.HW
{
    internal class HW_19_12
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

        private void Task6()
        {
            Console.WriteLine("Task 6");
            Console.WriteLine($"[5, 2, 9, 1, 6]: {FindMedian<int>(5, 2, 9, 1, 6)}");
            Console.WriteLine($"[\"apple\", \"banana\", \"cherry\", \"date\", \"fig\"]: {
                FindMedian<string>("apple", "banana", "cherry", "date", "fig")}");
            Console.WriteLine($"[4, 1, 7, 9, 3, 8]: {FindMedian<int>(4, 1, 7, 9, 3, 8)}");
            Console.WriteLine($"[\"apple\", \"banana\", \"cherry\", \"date\"]: {
                FindMedian<string>("apple", "banana", "cherry", "date")}");
        }

        public object FindMedian<T>(params T[] args) where T : IComparable<T>
        {
            if (args == null || args.Length == 0)
                throw new ArgumentException("1 or more arguments required to use this function");

            T[] sorted = (T[])args.Clone();
            System.Array.Sort(sorted);

            int i = sorted.Length / 2;

            if (sorted.Length % 2 != 0) return sorted[i];

            if (sorted[i] is int || sorted[i] is double || sorted[i] is float 
                || sorted[i] is long || sorted[i] is decimal)
                return (Convert.ToDouble(sorted[i - 1]) + Convert.ToDouble(sorted[i])) / 2.0;
            
            return sorted[i - 1];
        }

        private void Task5()
        {
            Console.WriteLine("Task 5");
            LinkedList.DoubleLinkedList<string> dll = new();
            dll.InsertAtBeginning("hello");
            dll.InsertAtEnd("world");
            dll.InsertAtEnd("!");
            dll.Display();
            dll.InsertAfter("people", "hello");
            dll.InsertAfter("and", "people");
            dll.Display();
            Console.WriteLine($"2nd el: {dll.Head!.Next!.Data}");
            Console.WriteLine($"2nd from end el: {dll.Tail!.Prev!.Data}");
            dll.DeleteFromBeginning();
            dll.DeleteSpecific("and");
            dll.Display();
            dll.DeleteFromEnd();
            dll.DeleteFromBeginning();
            dll.Display();
            dll.DeleteFromEnd();
            dll.Display();
        }

        private void Task4()
        {
            Console.WriteLine("Task 4");
            LinkedList.SingleLinkedList<string> sll = new();
            sll.InsertAtBeginning("hello");
            sll.InsertAtEnd("world");
            sll.InsertAtEnd("!");
            sll.Display();
            sll.InsertAfter("people", "hello");
            sll.InsertAfter("and", "people");
            sll.Display();
            Console.WriteLine($"3d el: {sll.Head!.Next!.Next!.Data}");
            sll.DeleteFromBeginning();
            sll.DeleteSpecific("and");
            sll.Display();
            sll.DeleteFromEnd();
            sll.DeleteFromBeginning();
            sll.Display();
            sll.DeleteFromEnd();
            sll.Display();
        }

        private void Task3()
        {
            Console.WriteLine("Task 3");
            CircularBuffer<double> cb = new CircularBuffer<double>(3);
            cb.Push(0.5);
            cb.Push(4.3);
            cb.Push(6.8);
            Console.WriteLine($"Pop: {cb.Pop()}");
            cb.Push(-8.9);
            Console.WriteLine($"Peek: {cb.Peek()}");
            while (!cb.IsEmpty)
            {
                Console.Write($"{cb.Pop()} ");
            }

            Console.WriteLine();
        }

        class CircularBuffer<T>
        {
            private T[] circle;
            private int head = 0;
            private int tail = 0;

            public int Count { get; private set; } = 0;
            public int Capacity => circle.Length;

            public bool IsEmpty => Count == 0;
            public bool IsFull => Count == Capacity;

            public CircularBuffer(int capacity){
                if(capacity <= 0) 
                    throw new ArgumentOutOfRangeException(nameof(capacity), "Capacity must be greater than 0");
                circle = new T[capacity];
            }

            public void Push(T element) {
                if (IsFull)
                    throw new InvalidOperationException("Buffer is full");
                circle[tail] = element;
                tail = (tail + 1) % Capacity;
                Count++;
            }

            public T Pop()
            {
                if (IsEmpty)
                    throw new InvalidOperationException("Buffer is empty");
                T el = circle[head];
                head = (head + 1) % Capacity;
                Count--;
                return el;
            }

            public T Peek()
            {
                if (IsEmpty)
                    throw new InvalidOperationException("Buffer is empty");
                return circle[head];
            }
        }

        private void Task2()
        {
            Console.WriteLine("Task 2");
            MaxPriorityQueue<string> mpq = new();
            mpq.Insert("hello", 9);
            mpq.Insert("world", 4);
            mpq.Insert("abc", -1);
            mpq.Insert("goodbye", 12);
            Console.WriteLine($"Extract max priority: {mpq.ExtractMax()}");
            Console.WriteLine($"Max priority now: {mpq.Maximum()}");
            mpq.IncreaseKey("abc", 20);
            Console.WriteLine($"Max priority now: {mpq.Maximum()}");
        }

        class MaxPriorityQueue<T>
        {
            private List<(T Element, int Priority)> queue = [];

            public int Count { get => queue.Count; }

            public void Insert(T element, int priority) => queue.Add((element, priority));

            public T Maximum()
            {
                if(Count == 0) throw new InvalidOperationException("Queue is empty");
                int m_i = GetMaxIndex();
                return queue[m_i].Element;
            }

            public T ExtractMax()
            {
                if (Count == 0) throw new InvalidOperationException("Queue is empty");
                int m_i = GetMaxIndex();
                T element = queue[m_i].Element;
                queue.RemoveAt(m_i);
                return element;
            }

            public void IncreaseKey(T element, int k)
            {
                if (Count == 0) throw new InvalidOperationException("Queue is empty");
                int f_i = -1;
                for (int i = 0; i < Count; i++)
                {
                    if (Equals(queue[i].Element, element)) { f_i = i; break; }    
                }
                if (f_i == -1) throw new ArgumentException("No element found");
                if(k< queue[f_i].Priority) throw new ArgumentException("Can't decrease priority");
                queue[f_i] = (queue[f_i].Element, k);
            }

            private int GetMaxIndex()
            {
                int m_i = 0;
                for(int i=1; i<Count; i++)
                {
                    if (queue[i].Priority > queue[m_i].Priority) 
                        m_i = i;
                }
                return m_i;
            }
        }

        private void Task1()
        {
            Console.WriteLine("Task 1");
            int a = 5, b = 6;
            string c = "apple", d = "banana";
            Console.WriteLine($"a b: {a} {b}");
            Console.WriteLine($"c d: {c} {d}");
            Console.WriteLine("After swap:");
            Swap<int>(ref a, ref b);
            Swap<string>(ref c, ref d);
            Console.WriteLine($"a b: {a} {b}");
            Console.WriteLine($"c d: {c} {d}");
        }
        public void Swap<T>(ref T x, ref T y) => (x, y) = (y, x);
    }
}


namespace C_Sharp_21.LinkedList
{
    class Node<T>
    {
        public T Data { get; set; }
        public Node<T>? Next { get; set; }
        public Node<T>? Prev { get; set; }

        public Node(T data)
        {
            Data = data;
            Next = null;
            Prev = null;
        }
    }

    class DoubleLinkedList<T>
    {
        public Node<T>? Head { get; private set; } = null;
        public Node<T>? Tail { get; private set; } = null;
        public int Count { get; private set; } = 0;
        public bool IsEmpty => Count == 0;

        public void InsertAtBeginning(T data)
        {
            Node<T> newNode = new Node<T>(data);
            if (Head == null) Head = Tail = newNode;
            else
            {
                newNode.Next = Head;
                Head.Prev = newNode;
                Head = newNode;
            }
            Count++;
        }

        public void InsertAtEnd(T data)
        {
            Node<T> newNode = new Node<T>(data);
            if (Tail == null) Head = Tail = newNode;
            else
            {
                Tail.Next = newNode;
                newNode.Prev = Tail;
                Tail = newNode;
            }
            Count++;
        }

        public void InsertAfter(T data, T location)
        {
            if (Head == null)
                throw new InvalidOperationException("DoubleLinkedList is empty");

            Node<T> temp = Head;
            while (!Equals(temp.Data, location))
            {
                if (temp.Next == null)
                    throw new ArgumentException("Cannot find location in list", nameof(location));
                temp = temp.Next;
            }
            Node<T> newNode = new Node<T>(data);
            newNode.Prev = temp;
            newNode.Next = temp.Next;
            if (temp.Next == null) Tail = newNode;
            else temp.Next.Prev = newNode;
            temp.Next = newNode;
            Count++;
        }

        public void DeleteFromBeginning()
        {
            if (Head == null)
                throw new InvalidOperationException("DoubleLinkedList is already empty! Deletion isn't possible");
            if (Head == Tail) Head = Tail = null;
            else
            {
                Head = Head.Next;
                Head!.Prev = null;
            }
            Count--;
        }

        public void DeleteFromEnd()
        {
            if (Tail == null)
                throw new InvalidOperationException("DoubleLinkedList is already empty! Deletion isn't possible");
            if (Head == Tail) Head = Tail = null;
            else
            {
                Tail = Tail.Prev;
                Tail!.Next = null;
            }
            Count--;
        }

        public void DeleteSpecific(T location)
        {
            if (Head == null)
                throw new InvalidOperationException("DoubleLinkedList is already empty! Deletion isn't possible");
            Node<T>? temp = Head;
            while(temp!=null && !Equals(temp.Data, location)) temp = temp.Next;
            if(temp==null)
                throw new ArgumentException("Cannot find location in list", nameof(location));
            if (temp == Head) { DeleteFromBeginning(); return; }
            if (temp == Tail) { DeleteFromEnd(); return; }
            temp.Prev!.Next = temp.Next;
            temp.Next!.Prev = temp.Prev;
            Count--;
        }

        public void Display()
        {
            if (Head == null)
            {
                Console.WriteLine("DoubleLinkedList is empty");
                return;
            }
            Node<T>? temp = Head;
            while (temp != null)
            {
                if (temp.Next != null) Console.Write($"{temp.Data}<->");
                else Console.WriteLine(temp.Data);
                temp = temp.Next;
            }
        }
    }

    class SingleLinkedList<T>
    {
        public Node<T>? Head { get; private set; } = null;
        public int Count { get; private set; } = 0;
        public bool IsEmpty => Count == 0;

        public void InsertAtBeginning(T data)
        {
            Node<T> newNode = new Node<T>(data);
            if (Head == null) Head = newNode; 
            else
            {
                newNode.Next = Head;
                Head = newNode;
            }
            Count++;
        }

        public void InsertAtEnd(T data)
        {
            Node<T> newNode = new Node<T>(data);
            if (Head == null) Head = newNode;
            else
            {
                Node<T> temp = Head;
                while(temp.Next != null) temp = temp.Next;
                temp.Next = newNode;
            }
            Count++;
        }

        public void InsertAfter(T data, T location)
        {
            if (Head == null)
                throw new InvalidOperationException("SingleLinkedList is empty");
            Node<T> temp = Head;
            while (!Equals(temp.Data, location)) {
                if(temp.Next == null)
                    throw new ArgumentException("Cannot find location in list", nameof(location));
                temp = temp.Next;
            }
            Node<T> newNode = new Node<T>(data);
            newNode.Next = temp.Next;
            temp.Next = newNode;
            Count++;
        }

        public void DeleteFromBeginning()
        {
            if (Head == null) 
                throw new InvalidOperationException("SingleLinkedList is already empty! Deletion isn't possible");
            Head = Head.Next;
            Count--;
        }

        public void DeleteFromEnd()
        {
            if (Head == null)
                throw new InvalidOperationException("SingleLinkedList is already empty! Deletion isn't possible");
            if (Head.Next == null) { Head = null; Count--; return; }
            Node<T> temp = Head;
            while (temp.Next!.Next != null) { 
                temp = temp.Next;
            }
            temp.Next = null;
            Count--;
        }

        public void DeleteSpecific(T location)
        {
            if (Head == null)
                throw new InvalidOperationException("SingleLinkedList is already empty! Deletion isn't possible");
            if(Equals(Head.Data, location))
            {
                Head = Head.Next; Count--; return;
            }
            Node<T> temp1 = Head;
            Node<T>? temp2 = Head.Next;
            while (temp2 != null)
            {
                if (Equals(temp2.Data, location))
                {
                    temp1.Next = temp2.Next; Count--; return;
                }
                    
                temp1 = temp2;
                temp2 = temp2.Next;
            }
            throw new ArgumentException("Cannot find location in list", nameof(location));
        }

        public void Display()
        {
            if (Head == null)
            {
                Console.WriteLine("SingleLinkedList is empty");
                return;
            }
            Node<T>? temp = Head;
            while (temp != null)
            {
                if(temp.Next !=null) Console.Write($"{temp.Data}->");
                else Console.WriteLine(temp.Data);
                temp = temp.Next;
            }
        }
    }
}