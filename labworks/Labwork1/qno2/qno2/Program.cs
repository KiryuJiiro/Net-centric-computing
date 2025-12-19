using System;

namespace qno2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int number;
            Console.WriteLine("Enter number of data:");
            number = int.Parse(Console.ReadLine());
            string[] name = new string[number];

            Console.WriteLine("Enter names below:");
            for(int i = 0; i < number; i++)
            {
                Console.WriteLine($"Enter name {i+1}:");
                name[i] = Console.ReadLine();
            }
            Console.WriteLine("==============================================");
            Console.WriteLine("Displaying outputs");
            foreach(var items in name)
            {
                Console.WriteLine(items);
            }


        }
    }
}
