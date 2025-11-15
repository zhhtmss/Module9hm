using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Module9hm
{
    public class CircularQueue<T>
    {
        private T[] items;
        private int front;
        private int rear;
        private int count;

        public int Count => count;
        public int Capacity => items.Length;
        public bool IsEmpty => count == 0;
        public bool IsFull => count == items.Length;

        public CircularQueue(int capacity)
        {
            items = new T[capacity];
            front = 0;
            rear = 0;
            count = 0;
        }
        public void Enqueue(T item)
        {
            if (IsFull)
                throw new InvalidOperationException("Circular queue is full.");
            items[rear] = item;
            rear = (rear + 1) % items.Length;
            count++;
        }
        public T Dequeue()
        {
            if (IsEmpty)
                throw new InvalidOperationException("Circular queue is empty.");
            T item = items[front];
            front = (front + 1) % items.Length;
            count--;
            return item;
        }

        public T Peek()
        {
            if (IsEmpty)
                throw new InvalidOperationException("Circular queue is empty.");
            return items[front];
        }
        public void Clear()
        {
            front = 0;
            rear = 0;
            count = 0;
        }
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("CircularQueue: [");
            for (int i = 0; i < count; i++)
            {
                sb.Append(items[(front + i) % items.Length]);
                if (i < count - 1)
                    sb.Append(", ");
            }
            sb.Append("]");
            return sb.ToString();
        }
    }
}
