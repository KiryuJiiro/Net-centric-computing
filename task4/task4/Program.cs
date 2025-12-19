using System;

namespace task4
{
    public delegate void Parties();

    public class Publisher
    {
        public event Parties Party;

        public void StartParty()
        {
            Console.WriteLine("Birthday Party is starting...");
            Party?.Invoke();
        }
    }

    public class Subscriber
    {
        public void Friend1()
        {
            Console.WriteLine("Friend1 arrived at the party..");
        }
        public void Friend2()
        {
            Console.WriteLine("Friend2 arrived at the party..");
        }
        public void Friend3()
        {
            Console.WriteLine("Friend3 arrived at the party..");
        }
        public void Friend4()
        {
            Console.WriteLine("Friend4 arrived at the party..");
        }
        public void Friend5()
        {
            Console.WriteLine("Friend5 arrived at the party..");
        }
        public void Friend6()
        {
            Console.WriteLine("Friend6 arrived at the party..");
        }
        public void Friend7()
        {
            Console.WriteLine("Friend7 arrived at the party..");
        }
        public void Friend8()
        {
            Console.WriteLine("Friend8 arrived at the party..");
        }
        public void Friend9()
        {
            Console.WriteLine("Friend9 arrived at the party..");
        }
        public void Luz()
        {
            Console.WriteLine("Luz arrived at the party..");
        }
    }


    internal class Program
    {
        static void Main(string[] args)
        {
            Publisher publisher = new Publisher();
            Subscriber subscriber = new Subscriber();

            publisher.Party += subscriber.Luz;
            publisher.Party += subscriber.Friend1;
            publisher.Party += subscriber.Friend2;

            publisher.StartParty();
        }
    }
}
