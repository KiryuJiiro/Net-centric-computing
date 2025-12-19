using System;

namespace qno5
{
    internal class Program
    {
        public class Parent
        {
            public virtual void Greet() 
            {
                Console.WriteLine("Base class greet method called");
            }
        }

        public class Child : Parent
        {
            public override void Greet()
            {
                Console.WriteLine("Child class greet method called");
            }
        }

        static void Main(string[] args)
        {
            Parent parent = new Parent();
            Child c1 = new Child();
            Parent p1 = new Child();

            c1.Greet();
            parent.Greet();
            p1.Greet();
        }
    }
}
