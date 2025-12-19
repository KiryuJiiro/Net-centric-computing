using System;

namespace strings
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string s = "Hello";
            Console.WriteLine(s[0]);

            string str1 = "Hello";
            string str2 = "World";

            string result = str1 + " " + str2;
            Console.WriteLine(result);

            string result2 = string.Concat(str1, " " , str2);
            Console.WriteLine(result2);


            //string interpolation
            string name = "Zero";
            int age = 22;
            string message = $"My name is {name} and i am {age} years old";
            string st = $"Dear {name} your account is limited by {age}";
            Console.WriteLine(message);
            Console.WriteLine(st);
        }
    }
}
