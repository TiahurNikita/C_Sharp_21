using System;
using System.Collections.Generic;
using System.Text;

namespace C_Sharp_21.Generics
{
    internal class Stack<T>
    {
        private List<T> stack = [];

        public int Count { get => stack.Count; }

        public void Push(T element) { stack.Add(element); }

        public T Pop()
        {
            if (Count == 0) throw new InvalidOperationException("Popping empty stack");
            T last = stack.Last();
            stack.Remove(last);
            return last;
        }

        public T Peek() => stack.Last();
    }
}
/* Створіть generic-клас Стека. 
 * Реалізуйте стандартні методи та властивості для роботи стеку:
pop;
push;
peek;
count.
 */