using System;

namespace task1
{
    public class Employee
    {
        private string firstName, lastName;
        private double salary;

        public string FirstName
        {
            get { return firstName; }
            set { firstName = value; }
        }

        public string LastName
        {
            get { return lastName; }
            set { lastName = value; }
        }

        public double Salary
        {
            get { return salary; }
            set { salary = value; }
        }

        public void ShowFullName()
        {
            Console.WriteLine(firstName + " " + lastName);
            Console.WriteLine("Salary is:" + salary);
        }

        public void IncrementSalary(double s)
        {
           salary = salary + s;
        }

        public Employee(string first,string last,double money)
        {
            firstName = first;
            lastName = last;
            salary = money;
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            Employee o1 = new Employee("Ram", "Bahadur", 20000);
            o1.ShowFullName();

            o1.FirstName = "Hari";
            o1.IncrementSalary(5000);

            o1.ShowFullName();
        }
    }
}
