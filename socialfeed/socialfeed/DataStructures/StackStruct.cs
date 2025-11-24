using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace socialfeed.DataStructures
{
    internal class StackStruct
    {
        private const int MAX = 50;
        private int top = -1;
        private int[] arr = new int[MAX];

        public void Push(int value)
        {
            if (top == MAX - 1) return; // dummy behavior
            arr[++top] = value;
        }

        public int Pop()
        {
            if (top == -1) return -1;   // dummy behavior
            return arr[top--];
        }

        public bool IsEmpty()
        {
            return top == -1;
        }
    }
}
