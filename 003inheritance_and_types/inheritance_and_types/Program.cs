using System;

namespace inheritance_and_types
{
    public static class Program
    {
        static void Main(string[] args)
        {
            DerivedClass derivedClass = new DerivedClass();
            derivedClass.BaseMethod();
            derivedClass.DerivedMethod();

            MultipleInheritance multipleinheritance = new MultipleInheritance();
            multipleinheritance.FirstMethod();
            multipleinheritance.SecondMethod();
            multipleinheritance.ThirdClass();

            //DerivedClass1 derivedclass1 = new DerivedClass1();
            //derivedclass1.Basemethod();
            //derivedclass1.intermediatemethod();
            //derivedclass1.derivedmethod();

            //Derivedclass2 derivedclass2 = new Derivedclass2();
            //derivedclass2.Basemethod();
            //derivedclass2.firstmethod();
            //derivedclass2.secondmethod();

        }
    }

    class BaseClass
    {
        public void BaseMethod()
        {
            Console.WriteLine("Base method");
        }
    }

    class DerivedClass : BaseClass
    {
        public void DerivedMethod()
        {
            Console.WriteLine("Derived Method");
        }
    }

    public interface IFirst
    {
        void FirstMethod();
    }
    public interface ISecond
    {
        void SecondMethod();
    }

    public class BaseClass3
    { 
        public void ThirdClass()
        {
            Console.WriteLine("Third Method Called");
        }
    }


    class MultipleInheritance :BaseClass3,IFirst,ISecond
    {
        public void FirstMethod()
        {
            Console.WriteLine("First Method");
        }
        public void SecondMethod()
        {
            Console.WriteLine("Second Method");
        }
    }
}
