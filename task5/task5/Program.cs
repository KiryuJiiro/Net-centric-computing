using System;
using System.Collections;
using System.Collections.Generic;

namespace task5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Stack<int> stack = new Stack<int>();
            Stack<string> stack1 = new Stack<string>();
            Stack<bool> stack2 = new Stack<bool>();
            stack.Push(3);
            stack.Push(2);
            stack.Push(1);
            stack1.Push("one");
            stack1.Push("two");
            stack1.Push("three");
            stack2.Push(true);
            stack2.Push(false);
            stack2.Push(true);

            Queue<int> queue = new Queue<int>();
            Queue<string> queue1 = new Queue<string>();
            Queue<bool> queue2 = new Queue<bool>();
            queue.Enqueue(4);
            queue.Enqueue(5);
            queue.Enqueue(6);
            queue1.Enqueue("one");
            queue1.Enqueue("two");
            queue1.Enqueue("three");
            queue2.Enqueue(true);
            queue2.Enqueue(false);
            queue2.Enqueue(true);

            List<int> list = new List<int>();
            List<string> list1 = new List<string>();
            List<bool> list2 = new List<bool>();
            list.Add(7);
            list.Add(8);
            list.Add(9);
            list1.Add("one");
            list1.Add("two");
            list1.Add("three");
            list2.Add(true);
            list2.Add(false);
            list2.Add(true);

            Console.WriteLine("\nStack:");
            while (stack.Count > 0) 
            {
                Console.WriteLine(stack.Pop());
                Console.WriteLine(stack1.Pop());
                Console.WriteLine(stack2.Pop());
            }

            Console.WriteLine("\nQueue:");
            while (queue.Count>0) 
            {
                Console.WriteLine(queue.Dequeue());
                Console.WriteLine(queue1.Dequeue());
                Console.WriteLine(queue2.Dequeue());
            }

            Console.WriteLine("\nList:");
            foreach (var items in list)
            {
                Console.WriteLine(items);
            }
            foreach (var items in list1)
            {
                Console.WriteLine(items);
            }
            foreach (var items in list2)
            {
                Console.WriteLine(items);
            }

        }
    }
}
