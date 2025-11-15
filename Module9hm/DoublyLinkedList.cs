using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Module9hm
{
    public class DoublyLinkedList<T>
    {
        private class Node
        {
            public T Data;
            public Node Next;
            public Node Prev;
            public Node(T data)
            {
                Data = data;
                Next = null;
                Prev = null;
            }
        }
        private Node head;
        private Node tail;
        private int count;

        public int Count => count;
        public bool IsEmpty => count == 0;
        public DoublyLinkedList()
        {
            head = null;
            tail = null;
            count = 0;
        }
        public void AddFirst(T item)
        {
            Node newNode = new Node(item);
            if (IsEmpty)
            {
                head = newNode;
                tail = newNode;
            }
            else
            {
                newNode.Next = head;
                head.Prev = newNode;
                head = newNode;
            }
            count++;
        }
        public void AddLast(T item)
        {
            Node newNode = new Node(item);
            if (IsEmpty)
            {
                head = newNode;
                tail = newNode;
            }
            else
            {
                tail.Next = newNode;
                newNode.Prev = tail;
                tail = newNode;
            }
            count++;
        }
        public T RemoveFirst()
        {
            if (IsEmpty)
                throw new InvalidOperationException("List is empty.");
            T value = head.Data;
            head = head.Next;
            if (head != null)
                head.Prev = null;
            else
                tail = null; 
            count--;
            return value;
        }
        public T RemoveLast()
        {
            if (IsEmpty)
                throw new InvalidOperationException("List is empty.");
            T value = tail.Data;
            tail = tail.Prev;
            if (tail != null)
                tail.Next = null;
            else
                head = null; 
            count--;
            return value;
        }
        public void Clear()
        {
            head = null;
            tail = null;
            count = 0;
        }
    }
}
