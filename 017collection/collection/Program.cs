using System;
using System.Collections;

namespace collection
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Queue queue =  new Queue(); 
            queue.Enqueue("First");
            queue.Enqueue(2);
            queue.Enqueue("Third");

            Stack stack = new Stack();
            stack.Push(1);
            stack.Push(2);
            stack.Push(3);

            ArrayList arrayList = new ArrayList();
            arrayList.Add("Apple");
            arrayList.Add(23);
            arrayList.Add("Orange");

            Console.WriteLine("\nQueue:");
            while (queue.Count > 0)
            {
                Console.WriteLine(queue.Dequeue());
            }

            Console.WriteLine("\nStack:");
            while (stack.Count > 0)
            {
                Console.WriteLine(stack.Pop());
            }

            Console.WriteLine("\nArrayList:");
            foreach (var item in arrayList) 
            {
                Console.WriteLine(item);
            }
        }
    }
}
