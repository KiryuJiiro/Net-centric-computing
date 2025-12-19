using System;

namespace encapsulation
{
    public class Person
    {
        private string name;

        public string Name
        {
            get
            {
                if (name == "Ram")
                {
                    return name;
                }
                else { return null; }
            }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    name = value;
                else
                    Console.WriteLine("Name cannot be empty");
            }
        }
       public int Age { get; set; }

    }

    public static class Program
    {
       static void Main()
        {
            Person person = new Person();
            person.Name = "Ram";
            Console.WriteLine($"Name:{ person.Name}");
            person.Age = 25;
            Console.WriteLine($"Age:{person.Age}");
            person.Name = "";
        }

    }

}

