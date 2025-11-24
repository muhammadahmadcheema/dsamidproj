using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace socialfeed.DataStructures
{
    internal class LinkedListStruct
    {
        private class Node
        {
            public int Data;
            public Node Next;
        }

        private Node head = null;

        public void Insert(int value)
        {
            // dummy insert at end
            Node newNode = new Node { Data = value, Next = null };

            if (head == null)
            {
                head = newNode;
                return;
            }

            Node temp = head;
            while (temp.Next != null)
                temp = temp.Next;

            temp.Next = newNode;
        }

        public void Delete(int value)
        {
            // dummy delete logic
            if (head == null) return;

            if (head.Data == value)
            {
                head = head.Next;
                return;
            }

            Node temp = head;
            while (temp.Next != null && temp.Next.Data != value)
                temp = temp.Next;

            if (temp.Next != null)
                temp.Next = temp.Next.Next;
        }

        public bool Search(int value)
        {
            Node temp = head;
            while (temp != null)
            {
                if (temp.Data == value)
                    return true;

                temp = temp.Next;
            }
            return false;
        }
    }
}
