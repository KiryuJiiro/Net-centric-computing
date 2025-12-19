using System;

namespace basekeyword
{
    public class ParentClass
    {
        public string Message { get; set; }

        public ParentClass(string message)
        {
            Message = message;
        }

        public void DisplayMessage()
        {
            Console.WriteLine(Message);
            Console.WriteLine("MEssage from parent class");
        }

        public virtual void test()
        {
            Console.WriteLine("This is message from parent class");
        }
    }

    public class ChildClass : ParentClass
    {
        public ChildClass(string message) : base(message)
        {

        }

        public void DisplayChildMessage()
        {
            base.DisplayMessage();
            Console.WriteLine("Message from childclass");
            base.test();
        }

        public override void test()
        {
            Console.WriteLine("This message is from child class");
        }

    }

    internal class Program
    {
        static void Main(string[] args)
        {
            string message = "Hello from main";
            ChildClass child = new ChildClass(message);

            child.DisplayChildMessage();
            child.DisplayMessage(); 
        }
    }
}
