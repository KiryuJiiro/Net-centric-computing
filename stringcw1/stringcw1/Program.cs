using System;

namespace stringcw1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter your first name:");
            string first_name = Console.ReadLine();
            Console.WriteLine("Enter your last name:");
            string second_name = Console.ReadLine();
            Console.WriteLine("Enter your balance:");
            float amount = float.Parse(Console.ReadLine());

            Console.WriteLine(first_name + " " + second_name);
            Console.WriteLine($"Your name is {first_name} {second_name} and your amount is {amount}");
        }
    }
}
