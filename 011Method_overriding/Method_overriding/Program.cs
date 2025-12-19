using System;

namespace Method_Overriding
{
    public class Animal
    {
        public virtual void Speak()
        {
            Console.WriteLine("Animal Speaks");
        }
    }
    public class Dog : Animal
    {
        public override void Speak()   //Override the base class
        {
            Console.WriteLine("Dog barks");
        }
    }
    public class Horse : Animal
    {
        public override void Speak()
        {
            Console.WriteLine("Horsh Neheh");
        }

        public class Program
        {
            public static void Main()
            {
                Animal myAnimal = new Animal();
                myAnimal.Speak();

                Animal myDog = new Dog();
                myDog.Speak();

                Dog myDog2 = new Dog();
                myDog2.Speak();

                Horse myHorse = new Horse();
                myHorse.Speak();
            }
        }
    }
}
