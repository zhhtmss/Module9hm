using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Module9hm
{
    public class SinglyLinkedList<T>
    {
        private class Node
        {
            public T Data;
            public Node Next;
            public Node(T data)
            {
                Data = data;
                Next = null;
            }
        }
        private Node head;
        private Node tail;
        private int count;
        public int Count => count;
        public bool IsEmpty => count == 0;
        public SinglyLinkedList()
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
            count--;
            if (IsEmpty)
                tail = null;
            return value;
        }
        public bool Contains(T item)
        {
            Node current = head;
            while (current != null)
            {
                if (EqualityComparer<T>.Default.Equals(current.Data, item))
                    return true;
                current = current.Next;
            }
            return false;
        }
        public void Clear()
        {
            head = null;
            tail = null;
            count = 0;
        }
    }
}
