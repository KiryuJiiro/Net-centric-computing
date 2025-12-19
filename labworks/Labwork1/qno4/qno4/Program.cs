using System;

namespace qno4
{
    internal class Program
    {
        public class Add
        {
            public void Sum(int a,int b) 
            {
                Console.WriteLine($"Sum of your numbers are:{a+b}");
            }
            public void Sum(double a,double b) 
            {
                Console.WriteLine($"Sum of your numbers are:{a + b}");
            }
        }

        static void Main(string[] args)
        {
            Add add = new Add();
            int int1,int2;
            Console.WriteLine("Enter two integers:");
            int1 = int.Parse(Console.ReadLine());
            int2 = int.Parse(Console.ReadLine());
            add.Sum(int1, int2);
            Console.WriteLine("================================================");
            double dbl1,dbl2;
            Console.WriteLine("Enter two decimal numbers:");
            dbl1 = double.Parse(Console.ReadLine());
            dbl2 = double.Parse(Console.ReadLine());
            add.Sum(dbl1, dbl2);
        }
    }
}
