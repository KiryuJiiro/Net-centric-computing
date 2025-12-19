using System;

namespace Constructor
{
    public class Person
    {
        public string Name;
        public int Age;
        public static string Category;

        public Person()
        {
            Name = "Unknown";
            Age = 20;

        }

        // parameterized Constructor
        public Person(string name, int age)
        {
            Name = name;
            Age = age;

        }

        //copy constructor
        public Person(Person person)
        {
            Name = person.Name;
            Age = person.Age;
        }

        //Static constructor
        static Person()
        {
            Category = "Human";
        }

        //Private constructor
        private Person(int age, string name)
        {
            Name = name;
            Age = age;
        }

        //Factory method to create an object using the private constructor
        public static Person CreateSpecialPerson(int age, string name)
        {
            return new Person(age, name);
        }

        public void DisplayInfo()
        {
            Console.WriteLine($"Name:{Name}, Age :{Age}, Category: {Category}");
        }

        ~Person()
        {
            Console.WriteLine("Hello Bye");
        }


    }
    public class Program
    {
        public static void Main()
        {
            //Default constructor
            Person p1 = new Person();
            p1.DisplayInfo();

            //parameterized constructor
            Person p2 = new Person("john", 30);
            p2.DisplayInfo();

            //copy constructor
            Person p3 = new Person(p2);
            p3.DisplayInfo();

            //static constructor 
            Console.WriteLine($"category from static constreuctor:{Person.Category}");

            //using factory method to set private values
            Person p4 = Person.CreateSpecialPerson(100, "Special");
            p4.DisplayInfo();

        }
    }
}