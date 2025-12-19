using System;

namespace labwork1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int number;
            Console.WriteLine("Enter a number:");
            number = int.Parse(Console.ReadLine());

            if (number % 2 == 0)
            {
                Console.WriteLine("Your number is an Even number");
            }
            else
            {
                Console.WriteLine("Your number is a Odd number");
            }    
        }
    }
}
