namespace Module9hm
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //task1
            Console.WriteLine("Task1:");
            int a = 5, b = 10;
            Console.WriteLine($"Before Swap: a = {a}, b = {b}");
            var generic = new Generic();
            generic.Swap<int>(ref a, ref b);
            Console.WriteLine($"After Swap: a = {a}, b = {b}");
            Console.WriteLine();
            //task2
            Console.WriteLine("Task2:");
            var priorityQueue = new PriorityQueue<int>();
            priorityQueue.Enqueue(5);
            priorityQueue.Enqueue(2);
            priorityQueue.Enqueue(8);
            priorityQueue.Enqueue(1);
            Console.WriteLine($"Priority Queue: {priorityQueue}");
            Console.WriteLine("Dequeue elements in priority order:");
            priorityQueue.Dequeue();
            priorityQueue.Dequeue();
            Console.WriteLine($"Priority Queue after two dequeues: {priorityQueue}");
            Console.WriteLine($"Peek: {priorityQueue.Peek()}");
            Console.WriteLine($"Priority Queue: {priorityQueue}");
            Console.WriteLine();

            //task3
            Console.WriteLine("Task3:");
            var circularQueue = new CircularQueue<int>(5);
            circularQueue.Enqueue(1);
            circularQueue.Enqueue(2);
            circularQueue.Enqueue(3);
            Console.WriteLine($"Circular Queue: {circularQueue}");
            circularQueue.Dequeue();
            Console.WriteLine($"Circular Queue after one dequeue: {circularQueue}");
            circularQueue.Enqueue(4);
            circularQueue.Enqueue(5);
            Console.WriteLine($"Circular Queue after enqueuing 4 and 5: {circularQueue}");
            Console.WriteLine($"Peek: {circularQueue.Peek()}");
            Console.WriteLine();


            //task4
            Console.WriteLine("Task3:");
            var singlyLinkedList = new SinglyLinkedList<int>();
            singlyLinkedList.AddLast(1);
            singlyLinkedList.AddLast(2);
            singlyLinkedList.AddFirst(0);
            Console.WriteLine($"Singly Linked List Count: {singlyLinkedList.Count}");
            Console.WriteLine($"Singly Linked List Contains 2: {singlyLinkedList.Contains(2)}");
            singlyLinkedList.RemoveFirst();
            Console.WriteLine($"Singly Linked List Count after removing first: {singlyLinkedList.Count}");
            Console.WriteLine();
            
            //task5
            Console.WriteLine("Task4:");
            var doubleList = new SinglyLinkedList<double>();
            doubleList.AddLast(1.1);
            doubleList.AddLast(2.2);
            doubleList.AddFirst(0.0);
            Console.WriteLine($"Singly Linked List Count: {doubleList.Count}");
            Console.WriteLine($"Singly Linked List Contains 2.2: {doubleList.Contains(2.2)}");
            doubleList.RemoveFirst();
            Console.WriteLine($"Singly Linked List Count after removing first: {doubleList.Count}");
            Console.WriteLine();
            //task5
            Console.WriteLine("Task5:");


            //task6
            Console.WriteLine("Task6:");
            var numbers1 = new List<int> { 5, 2, 9, 1, 6 };
            Console.WriteLine($"Collections: [{string.Join(", ", numbers1)}]");
            Console.WriteLine($"Mediana: {new MedianFinder().FindMedian(numbers1)}");
            Console.WriteLine();

            var strings1 = new List<string> { "apple", "banana", "cherry", "date", "fig" };
            Console.WriteLine($"Collections: [{string.Join(", ", strings1)}]");
            Console.WriteLine($"Mediana: {new MedianFinder().FindMedian(strings1)}");
            Console.WriteLine();

            var numbers2 = new List<double> { 4, 1, 7, 9, 3, 8 };
            Console.WriteLine($"Collections: [{string.Join(", ", numbers2)}]");
            Console.WriteLine($"Mediana: {new MedianFinder().FindMedian(numbers2)}");
            Console.WriteLine();

            var strings2 = new List<string> { "apple", "banana", "cherry", "date" };
            Console.WriteLine($"Collections: [{string.Join(", ", strings2)}]");
            Console.WriteLine($"Mediana: {new MedianFinder().FindMedian(strings2)}");
            Console.WriteLine();
        }
    }
}
