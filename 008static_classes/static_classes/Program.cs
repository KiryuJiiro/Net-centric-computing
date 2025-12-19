using System;

namespace static_classes
{

    internal class Program
    {
        static void Main(string[] args)
        {
            int sum = MathUtilities.Add(3, 5);
            int factorial = MathUtilities.Factorial(5);
            Console.WriteLine($"Sum:{sum}");
            Console.WriteLine($"Factorial of 5:{factorial}");
        }
    }

    public static class MathUtilities
    {
        public static int Add( int a, int b ) { return a + b; }

        public static int Factorial(int a)
        {
           if (a <= 1) return 1;
            return a * Factorial(a - 1);
        }
    }

}
