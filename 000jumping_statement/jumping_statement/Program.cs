using System;

namespace jumping_statement
{
    internal class Program
    {
        static void Main()
        {
            Console.WriteLine("Starting main method");
            Console.WriteLine("\n Using goto statement:");
            UseGoto();

            Console.WriteLine("\n Using break statement:");
            UseBreak();

            Console.WriteLine("\n Using return statement:");
            UseReturn();
        }

        static void UseGoto()
        {
            int x = 5;
            if (x == 5)
            {
                goto skip;
            }
            Console.WriteLine("This will be skipped using goto as x = 5");
        skip:
            Console.WriteLine("Exited conditional statement using goto");
        }

        static void UseBreak()
        {
            int y = 5;
            switch(y)
            {
                case 1:
                    Console.WriteLine("y is 1");
                    break;
                case 2:
                    Console.WriteLine("y is 5");
                    break;
                default:
                    Console.WriteLine("y is neither 5 nor 1");
                    break;
            }
            Console.WriteLine("Exited the switch block using break");
        }

        static void UseReturn()
        {
            int z = 5;
            if(z == 5)
            {
                return;
            }
            Console.WriteLine("This will not be printed because z = 5");
        }
    }
}
