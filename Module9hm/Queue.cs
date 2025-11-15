using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Module9hm
{
    public class PriorityQueue<T> where T : IComparable<T>
    {
        private List<T> heap_;

        public int Count => heap_.Count;
        public bool IsEmpty => heap_.Count == 0;
        
        public PriorityQueue()
        {
            heap_ = new List<T>();
        }

        public void Enqueue(T item)
        {
            heap_.Add(item);
            int ci = heap_.Count - 1; 
            while (ci > 0)
            {
                int pi = (ci - 1) / 2; 
                if (heap_[ci].CompareTo(heap_[pi]) >= 0) break;
                T tmp = heap_[ci];
                heap_[ci] = heap_[pi];
                heap_[pi] = tmp;
                ci = pi;
            }
        }

        public T Dequeue()
        {
            if (IsEmpty)
                throw new InvalidOperationException("Priority queue is empty.");
            T result = heap_[0];
            heap_[0] = heap_[heap_.Count - 1];
            heap_.RemoveAt(heap_.Count - 1);
            int pi = 0;
            while (true)
            {
                int ci = pi * 2 + 1; 
                if (ci >= heap_.Count) break; 
                int rc = ci + 1;     
                if (rc < heap_.Count && heap_[rc].CompareTo(heap_[ci]) < 0)
                    ci = rc;
                if (heap_[pi].CompareTo(heap_[ci]) <= 0) break;
                T tmp = heap_[pi];
                heap_[pi] = heap_[ci];
                heap_[ci] = tmp;
                pi = ci;
            }
            return result;
        }
        public T Peek()
        {
            if (IsEmpty)
                throw new InvalidOperationException("Priority queue is empty.");
            return heap_[0];
        }
        public void Clear()
        {
            heap_.Clear();
        }
        public override string ToString()
        {
            return string.Join(", ", heap_);
        }
    }
}
