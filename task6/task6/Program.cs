using System;
using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;


namespace task6
{
    internal class Mother
    {
        static async Task Main(string[] args)
        {
            Console.WriteLine("Preparing to cook rice:");

            ////calling all synchronously
            Stopwatch startwatch = Stopwatch.StartNew();
            Console.WriteLine("Synchronous method starts:");
            var firstchild = Child1();
            Console.WriteLine(firstchild);
            var secondchild = Child2();
            Console.WriteLine(secondchild);
            var thirdchild = Child3();
            Console.WriteLine(thirdchild);
            startwatch.Stop();
            Console.WriteLine($"Task completed in {startwatch.Elapsed.TotalSeconds}");
            Console.WriteLine();
            
            ////calling all asynchronously
            Stopwatch sw = Stopwatch.StartNew();
            Console.WriteLine("Asynchronous method starts:");
            Task task1 = Task.Run(() => { Console.WriteLine(Child1()); });
            Task task2 = Task.Run(() => { Console.WriteLine(Child2()); });
            Task task3 = Task.Run(() => { Console.WriteLine(Child3()); });
            Task.WaitAll(task1, task2, task3);
            sw.Stop();
            Console.WriteLine($"Task completed in {sw.Elapsed.TotalSeconds}");
            Console.WriteLine();

            //calling with await
            Stopwatch stw = Stopwatch.StartNew();
            Console.WriteLine("Asynchronous method with Async/Await starts");
            await Task.Run(() => { Console.WriteLine(Child1()); });
            Task work2 = Task.Run(() => { Console.WriteLine(Child2()); });
            Task work3 = Task.Run(() => { Console.WriteLine(Child3()); });
            Task.WaitAll(work2,work3);
            stw.Stop();
            Console.WriteLine($"Task completed in {stw.Elapsed.TotalSeconds}");
        }

        public static string Child1()
        {
            Console.WriteLine("Child1-");
            Console.WriteLine("Searching for water...");
            Thread.Sleep(6000);
            Console.WriteLine("Water found");
            return "Came back with Water";
        }
        public static string Child2()
        {
            Console.WriteLine("Child2-");
            Console.WriteLine("Searching for Rice...");
            Thread.Sleep(4000);
            Console.WriteLine("Rice found");
            return "Came back with Rice";
        }
        public static string Child3()
        {
            Console.WriteLine("Child3-");
            Console.WriteLine("Searching for Utensils...");
            Thread.Sleep(8000);
            Console.WriteLine("Utensils found");
            return "Came back with Utensils";
        }
    }
}
