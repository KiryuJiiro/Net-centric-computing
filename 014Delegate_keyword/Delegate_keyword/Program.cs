using System;

namespace Delegate_keyword
{
    public delegate void Contractor(string message);

    //the signature of delegate and method assigned should be same
    public class Workers
    {
        public void WallBuilder(string task)
        {
            Console.WriteLine("Building walls:" + task);
        }

        public void Painter(string task)
        {
            Console.WriteLine("Painting House:" + task);
        }

        public void Electrician(string task)
        {
            Console.WriteLine("Installing electricity:" + task);
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            Workers workers = new Workers();
            Contractor contractor = workers.WallBuilder;
            contractor("Bed Room");

            //multicast delegate
            //multicast delegate calls all the methods passed in it 
            //in order they were passed
            contractor += workers.Painter;
            contractor += workers.Electrician;
            //contractor -= workers.Painter;
            contractor("Living room");
        }
    }
}
