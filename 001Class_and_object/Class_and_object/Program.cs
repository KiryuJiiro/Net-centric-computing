using System;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;

namespace Class_and_object
{
    internal class Program
    {
        static void Main(string[] args)
        {
            testclass obj = new testclass();
            obj.testfunc();
            int sum = obj.add(10, 12);
            Console.WriteLine("Sum is:" + sum);
        }
    }

    public class testclass
    {
        public int a = 10;
        public int b = 20;

        public void testfunc()
        {
            Console.WriteLine("Value of a:" + a);
            Console.WriteLine("Value of b:" + b);
        }

        public int add(int x , int y)
        {
            return x + y;
        }
    }
}
