using System;

namespace qno6
{
    internal class Program
    {
        public class Animal
        {
            public void Sleep()
            {
                Console.WriteLine("ZZzzzzzz");
            }
        }

        public class Dog : Animal
        {
            public void Sound()
            {
                Console.WriteLine("Woof woof");
            }
        }


        static void Main(string[] args)
        {
            Dog dog = new Dog();
            Console.WriteLine("Parents method called using childs object");
            dog.Sleep();
            Console.WriteLine("Childs method called using childs object");
            dog.Sound();
        }
    }
}
