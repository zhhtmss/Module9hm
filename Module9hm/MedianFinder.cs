using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Module9hm
{
    public class MedianFinder
    {
        public T FindMedian<T>(IEnumerable<T> collection) where T : IComparable<T>
        {
            if (collection == null || !collection.Any())
            {
                throw new ArgumentException("Collection cannot be null or empty.");
            }
            var sortedList = collection.OrderBy(x => x).ToList();
            int count = sortedList.Count;
            int middle = count / 2;
            if (count % 2 == 1)
            {
                return sortedList[middle];
            }
            else
            {
                if (typeof(T) == typeof(int) && typeof(T) == typeof(double))
                {
                    dynamic a = sortedList[middle - 1];
                    dynamic b = sortedList[middle];
                    return (a + b) / 2;
                }
                else
                {
                    return sortedList[middle - 1];
                }
            }
        }
    }
}
