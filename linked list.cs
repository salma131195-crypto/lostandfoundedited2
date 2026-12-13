using System;
using System.Collections.Generic;

namespace lostnfound
{
    public class LinkedList
    {
        public Node Head;
        public Node Tail;
        public int Count;

        public void AddLast(Item value)
        {
            Node newNode = new Node(value);
            if (Head == null)
            {
                Head = Tail = newNode;
            }
            else
            {
                Tail.Next = newNode;
                Tail = newNode;
            }
            Count++;
        }

        public bool Remove(int id)
        {
            if (Head == null)
            {
                return false;
            }

            Node current = Head;
            Node prev = null;

            while (current != null)
            {
                if (current.Data.Id == id)
                {
                    if (prev == null)
                    {
                        Head = current.Next;
                    }
                    else
                    {
                        prev.Next = current.Next;
                    }

                    if (current == Tail)
                    {
                        Tail = prev;
                    }

                    Count--;
                    return true;
                }

                prev = current;
                current = current.Next;
            }

            return false;
        }

        public void UpDateInfo(Node target, string type)
        {
            if (target == null || target.Data == null)
            {
                return;
            }

            target.Data.Type = type;
        }

        public void Print()
        {
            Node current = Head;
            while (current != null)
            {
                Console.WriteLine(current.Data);
                current = current.Next;
            }
        }
    }
}