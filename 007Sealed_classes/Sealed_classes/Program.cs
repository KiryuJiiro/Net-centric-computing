using System;

namespace Sealed_classes
{
    public sealed class MySealedClass
    {
        private readonly string message = "Hello, i am sealed class";

        public void DisplayMessage()
        {
            Console.WriteLine($"Message from sealed class :{message}");
        }
    }

    //public class AnotherClass:MySealedClass
    //{

    //}

    internal class Program
    {
        static void Main(string[] args)
        {
            MySealedClass sealedInstance= new MySealedClass();
            sealedInstance.DisplayMessage();
            //AnotherClass anotherInstance = new AnotherClass();
        }
    }
}
