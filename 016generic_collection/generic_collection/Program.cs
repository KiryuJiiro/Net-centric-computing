using System;
using System.Collections.Generic;

namespace generic_collection
{
    class Box<T>
    {
        public T Value;
        
        public void Show()
        {
            Console.WriteLine("Value:" + Value);
        }

        public void Print<T>(T value)
        {
            Console.WriteLine("Extra:" + value);
        }
        public T PrintSecond<T>(T value)
        {
            Console.WriteLine("Extra:" + value);
            return (T)value;
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            Box<string> box1 = new Box<string>();
            box1.Value = "Hello";
            box1.Show();
            box1.Print<int>(123);
            box1.PrintSecond<int>(345);

            Box<int> box2 = new Box<int>();
            box2.Value = 90;
            box2.Show();
            box2.Print<string>("World");
            box2.PrintSecond<string>("HelloWorld");

            List<int> list = new List<int>();
            Queue<int> queue = new Queue<int>();
            Stack<int> stack = new Stack<int>();
        }
    }
}
