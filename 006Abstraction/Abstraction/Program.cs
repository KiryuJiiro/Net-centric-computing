using System;

namespace Abstract
{

    public abstract class Animal
    {
        public abstract void MakeSound();
        public void sleep()
        {
            Console.WriteLine("Zzzz....");
        }
    }


    public class Dog : Animal
    {
        public override void MakeSound()
        {
            Console.WriteLine("Woof! Woof!");
        }

    }

    internal class Program
    {
        static void Main()
        {
            Dog myDog = new Dog();
            myDog.MakeSound();
            myDog.sleep();

        }
    }
}