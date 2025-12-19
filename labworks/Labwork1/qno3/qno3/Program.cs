using System;

namespace qno3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int i=1;
            Console.WriteLine("Multiplication table of 2:");
            while(i<=5)
            {
                Console.WriteLine($"2 x {i} = {i*2}");
                i++;
            }
            i = 1; 
            Console.WriteLine("Multiplication table of 3:");
            do
            {
                Console.WriteLine($"3 x {i} = {i*2}");
                i++;
            }while(i<=5);
        }
    }
}
