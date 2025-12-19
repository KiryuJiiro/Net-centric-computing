using System;

namespace encapsulationassign
{
    public class checkvalid
    {
        private int age;

        public int Age
        {
            get
            {
                return age;
            }
            set
            {
                age = value;
                if(age <= 18)
                {
                    Console.WriteLine("Age not reached pls try after few years");
                }
                else
                {
                    Console.WriteLine("Elligible");
                }
            }
        }
    }
    public class Program
    {
        static void Main(string[] args)
        {
            checkvalid person1 = new checkvalid();
            Console.WriteLine("Enter your age below:");
            person1.Age = int.Parse(Console.ReadLine());
            Console.WriteLine("Age:"+person1.Age);

        }
    }
}
