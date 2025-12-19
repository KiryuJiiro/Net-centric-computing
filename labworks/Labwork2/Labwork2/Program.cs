using System;

namespace Labwork2
{

    public abstract class Animal//abstract class
    {
        public abstract void Sound();


    }

    public sealed class Mammoths : Animal//sealed class
    {
        public void Extinct()
        {
            Console.WriteLine("Already extinct");
        }
        public override void Sound()
        { }

    }

    public static class Operations//static class
    {
        public static int Addition(int a, int b)
        {
            return a + b;
        }
    }

    public partial class Bird//partial class
    {
        int legs;
    }

    public class Dog : Animal//default class
    {
        public override void Sound()
        {
            {
                Console.WriteLine("Woof woof");
            }
        }


        internal class Program
        {
            static void Main(string[] args)
            {
               // Animal animal = new Animal(); //cannot be done, abstract class object cannot be made

                Mammoths mammoths = new Mammoths();//sealed class
                mammoths.Extinct();

                Console.WriteLine($"sum is {Operations.Addition(5,4)}");//static class, doesnt need an object

                Bird bird = new Bird();//partial class implementation
                bird.Count();

                Dog dog = new Dog();//default class
                dog.Sound();
            }
        }
    }
}