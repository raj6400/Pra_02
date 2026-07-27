using System;

namespace EmployeePayrollSystem
{
    // Interface
    interface IPayroll
    {
        double CalculateSalary();
        void Display();
    }

    // Base Class
    class Employee
    {
        public int EmpId;
        public string Name;

        public Employee(int id, string name)
        {
            EmpId = id;
            Name = name;
        }

        public virtual void ShowDetails()
        {
            Console.WriteLine("Employee ID : " + EmpId);
            Console.WriteLine("Employee Name : " + Name);
        }
    }

    // Derived Class (Inheritance)
    class FullTimeEmployee : Employee, IPayroll
    {
        private double BasicSalary;
        private double HRA;
        private double DA;

        public FullTimeEmployee(int id, string name, double basic)
            : base(id, name)
        {
            BasicSalary = basic;
            HRA = 0.20 * basic;
            DA = 0.10 * basic;
        }

        // Polymorphism (Method Overriding)
        public override void ShowDetails()
        {
            base.ShowDetails();
            Console.WriteLine("Employee Type : Full Time");
        }

        public double CalculateSalary()
        {
            return BasicSalary + HRA + DA;
        }

        public void Display()
        {
            ShowDetails();
            Console.WriteLine("Basic Salary : " + BasicSalary);
            Console.WriteLine("HRA          : " + HRA);
            Console.WriteLine("DA           : " + DA);
            Console.WriteLine("Net Salary   : " + CalculateSalary());
        }
    }

    // Another Derived Class
    class PartTimeEmployee : Employee, IPayroll
    {
        private int HoursWorked;
        private double RatePerHour;

        public PartTimeEmployee(int id, string name, int hours, double rate)
            : base(id, name)
        {
            HoursWorked = hours;
            RatePerHour = rate;
        }

        public override void ShowDetails()
        {
            base.ShowDetails();
            Console.WriteLine("Employee Type : Part Time");
        }

        public double CalculateSalary()
        {
            return HoursWorked * RatePerHour;
        }

        public void Display()
        {
            ShowDetails();
            Console.WriteLine("Hours Worked : " + HoursWorked);
            Console.WriteLine("Rate/Hour    : " + RatePerHour);
            Console.WriteLine("Net Salary   : " + CalculateSalary());
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("===== Employee Payroll System =====\n");

            IPayroll emp1 = new FullTimeEmployee(101, "Rahul", 50000);
            IPayroll emp2 = new PartTimeEmployee(102, "Priya", 80, 300);

            Console.WriteLine("Full Time Employee");
            emp1.Display();

            Console.WriteLine("\n---------------------------\n");

            Console.WriteLine("Part Time Employee");
            emp2.Display();

            Console.ReadKey();
        }
    }
}

