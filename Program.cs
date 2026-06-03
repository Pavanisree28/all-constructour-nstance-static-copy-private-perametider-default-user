using System;

namespace all_constructour_nstance_static_copy_private_perametider_default_user
{
    class Employee
    {
        static string collegename;

        int empid;
        string empname;

        // Parameterized Constructor
        public Employee(int id, string name, string cname)
        {
            empid = id;
            empname = name;
            collegename = cname;
        }

        // Copy Constructor
        public Employee(Employee other)
        {
            empid = other.empid;
            empname = other.empname;
        }

        // Default Constructor
        public Employee()
        {
            empid = 0;
            empname = "RAM";
            collegename = "VIGNAN";
        }
        //user defined constructor
        public Employee(int id, string name)
        {
            empid = id;
            empname = name;
        }

        public void Display()
        {
            Console.WriteLine("Employee Id : " + empid);
            Console.WriteLine("Employee Name : " + empname);
            Console.WriteLine("College Name : " + collegename);
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            Employee e1 = new Employee(101, "RAM", "VIGNAN");

            Employee e2 = new Employee(e1);   // Copy Constructor

            Employee e3 = new Employee();     // Default Constructor
            Employee e4 = new Employee(102, "RAJU"); // User Defined Constructor

            e1.Display();
            Console.WriteLine("parameterized constructor");

            e2.Display();
            Console.WriteLine("copy onctructor ");

            e3.Display();
            Console.WriteLine("default constructor ");

            e4.Display();
                Console.WriteLine("user defined constructor ");

            Console.ReadLine();
        }
    }
}