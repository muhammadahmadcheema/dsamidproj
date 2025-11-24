using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace socialfeed.DataStructures
{
    internal class QueueStruct
    {
        private const int MAX = 50;
        private int front = -1;
        private int rear = -1;
        private int[] arr = new int[MAX];

        public void Enqueue(int value)
        {
            if (rear == MAX - 1) return; // dummy behavior

            if (front == -1)
                front = 0;

            arr[++rear] = value;
        }

        public int Dequeue()
        {
            if (front == -1 || front > rear)
                return -1; // dummy behavior

            return arr[front++];
        }

        public bool IsEmpty()
        {
            return (front == -1 || front > rear);
        }
    }
}
