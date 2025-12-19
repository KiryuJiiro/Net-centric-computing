using System;
namespace method_overloading_and_overriding
{
    public class Calculator
    {
        public int add(int a, int b)
        { return a + b; }

        public int add(float a, float b) { return Convert.ToInt32(a + b); }

        public float add(int a, int b, int c)
        { return a + b + c; }

        public double add(double a, double b)
        { return a + b; }
    }

    public class Program
    {
        static void Main()
        {
            Calculator calculat = new Calculator();
            Console.WriteLine("Add(int, int):" + calculat.add(5, 10));
            Console.WriteLine("Add(int, int, int):" + calculat.add(5, 10, 15));
            Console.WriteLine("Add(double, double):" + calculat.add(5.5, 10.3));

        }
    }
}