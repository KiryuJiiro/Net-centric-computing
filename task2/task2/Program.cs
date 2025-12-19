using System;

namespace task2
{
    public class Gladstone
    {
        public string teacher, class_monitor, best_friend;

        public Gladstone(string teach,string mon,string friend)
            {
                teacher = teach;
                class_monitor = mon;
                best_friend = friend;
            }

        public void Displayteacher()
        {
            Console.WriteLine("Teachers name is:" + teacher);
        }
        public void Displaymonitor()
        {
            Console.WriteLine("Monitors name is:" + class_monitor);
        }
        public void Displayfriend()
        {
            Console.WriteLine("Friends name is:" + best_friend);
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            string teacher, monitor, friend;
            Console.WriteLine("Enter teachers name:");
            teacher = Console.ReadLine();
            Console.WriteLine("Enter monitors name:");
            monitor = Console.ReadLine();
            Console.WriteLine("Enter bestfriends name:");
            friend = Console.ReadLine();

            Gladstone g1 = new Gladstone(teacher, monitor, friend);
            g1.Displayfriend();
            g1.Displayteacher();
            g1.Displaymonitor();
        }
    }
}
