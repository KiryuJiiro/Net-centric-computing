using System;

namespace firstC_app
{
    public class Program
    {
        public static void Main()
        {
            Console.WriteLine("Enter your age:");
            int age = int.Parse(Console.ReadLine());
            if(age >= 16)
            {
                Console.WriteLine("File access granted!");
            }
            else
            {
                Console.WriteLine("File access denied!");
            }
        }
    }
}
