using System;

namespace task3
{
    public class Animal
    {
        private int legs;

        public int Legs
        {
            get { return legs; }
            set { legs = value; }
        }

       public void Sound()
        {
            Console.WriteLine("Animal makes a sound");
        }

        public Animal(int limbs)
        {
            legs = limbs;
        }
    }

    public class Dog : Animal
    {
        public Dog(int limbs) :base(limbs)
        {

        }

        public int height, width;

        public void Size(int height)
        {
            Console.WriteLine("Tall dawg");
        }
        public void Size(int height,int width)
        {
            Console.WriteLine("Tall and wide dawg");
        }
    }


    internal class Program
    {
        static void Main(string[] args)
        {
            Dog d1 = new Dog(4);

            d1.Size(6);
            d1.Size(6, 4);
        }
    }
}
