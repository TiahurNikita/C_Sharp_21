using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C_Sharp_21.Types
{
    internal class Enums
    {
        public void Run()
        {
            MoveDirection md;
            md = MoveDirection.Left;
            switch (md)
            {
                case MoveDirection.Left:
                    break;
                case MoveDirection.Top:
                    break;
                case MoveDirection.Right:
                    break;
                case MoveDirection.Bottom:
                    break;
                default:
                    break;
            }
            md = (MoveDirection)10; //автоматичного контролю за прямими значеннями - немає
        }

        internal enum MoveDirection
    {
        Left,
        Top,
        Right,
        Bottom
    }
    }
}
/*
Переліки (перечислення, Enums) - типи даних зі встановленим
переліком можливих значень
Технічно, це цілий тип з автоматичною нумерацією.
За потреби, нумерацію можна змінити як повністю, так і частково.
*/
