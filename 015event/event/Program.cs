using System;

namespace event_usage
{
    //define a delegate
    public delegate void SimpleEventHandler();

    public class Publisher
    {
        //declare event using delegate
        public event SimpleEventHandler SimpleEvent;

        //method to raise event
        public void RaiseEvent()
        {
            Console.WriteLine("Publisher is raising an event.");
            SimpleEvent?.Invoke();
        }
    }
    
    //make a subscriber class   
    public class Subscriber
    {
        public void OnEvent()
        {
            Console.WriteLine("Subscriber received the event.");
        }
    }


    internal class Program
    {
        static void Main(string[] args)
        {
            //create instance of publisher and subscriber
            Publisher publisher = new Publisher();
            Subscriber subscriber = new Subscriber();


            //subscribe to the event
            publisher.SimpleEvent += subscriber.OnEvent;

            //trigger the event
            publisher.RaiseEvent();
        }
    }
}
