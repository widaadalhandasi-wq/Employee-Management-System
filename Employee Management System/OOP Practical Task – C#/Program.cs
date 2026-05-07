using System;
using System.Collections.Generic;

namespace EmployeeManagementSystem
{
    // 1. Base Class demonstrating Encapsulation
    public class Employee
    {
        private int _id;
        private double _salary;

        public string Name { get; set; }
        public string Department { get; set; }

        public int Id
        {
            get => _id;
            set
            {
                if (value > 0) _id = value;
                else Console.WriteLine("Error: ID must be greater than 0.");
            }
        }

        public double Salary
        {
            get => _salary;
            set
            {
                if (value >= 0) _salary = value;
                else Console.WriteLine("Error: Salary cannot be negative.");
            }
        }

        public Employee(int id, string name, string dept, double salary)
        {
            Id = id;
            Name = name;
            Department = dept;
            Salary = salary;
        }

        // Virtual method for Polymorphism
        public virtual void Work()
        {
            Console.WriteLine("Employee is working.");
        }

        public virtual void DisplayInfo()
        {
            Console.WriteLine($"ID: {Id} | Name: {Name} | Dept: {Department} | Salary: ${Salary}");
        }
    }

    // 2. Derived Classes demonstrating Inheritance
    public class Developer : Employee
    {
        public string ProgrammingLanguage { get; set; }

        public Developer(int id, string name, string dept, double salary, string lang)
            : base(id, name, dept, salary)
        {
            ProgrammingLanguage = lang;
        }

        public override void Work()
        {
            Console.WriteLine($"{Name} (Developer) is writing code in {ProgrammingLanguage}.");
        }
    }

    public class Designer : Employee
    {
        public string DesignTool { get; set; }

        public Designer(int id, string name, string dept, double salary, string tool)
            : base(id, name, dept, salary)
        {
            DesignTool = tool;
        }

        public override void Work()
        {
            Console.WriteLine($"{Name} (Designer) is creating UI designs using {DesignTool}.");
        }
    }

    // 3. Execution demonstrating Polymorphism
    class Program
    {
        static void Main(string[] args)
        {
            List<Employee> employees = new List<Employee>();

            employees.Add(new Developer(101, "Alice", "IT", 5000, "C#"));
            employees.Add(new Designer(102, "Bob", "Design", 4500, "Figma"));

            Console.WriteLine("--- Employee Management System ---");

            foreach (var emp in employees)
            {
                emp.DisplayInfo();
                emp.Work(); // Polymorphic call
                Console.WriteLine("-----------------------------------");
            }

            // 4. Testing Encapsulation Validation
            Console.WriteLine("\nTesting Validation:");
            Developer testEmp = new Developer(-5, "John", "IT", -100, "Java");
        }
    }
}