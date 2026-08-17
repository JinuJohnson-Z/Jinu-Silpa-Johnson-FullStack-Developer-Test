using System;
using System.Collections.Generic;

namespace OOPTest1
{
    // Abstraction
    public abstract class Employee
    {
        // Encapsulation
        private decimal _salary;

        protected Employee(string name, decimal salary)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                throw new ArgumentException(
                    "Employee name is required.",
                    nameof(name));
            }

            Name = name;
            Salary = salary;
        }

        public string Name { get; }

        public decimal Salary
        {
            get => _salary;
            private set
            {
                if (value < 0)
                {
                    throw new ArgumentOutOfRangeException(
                        nameof(value),
                        "Salary cannot be negative.");
                }

                _salary = value;
            }
        }

        public abstract decimal CalculateBonus();

        public virtual void DisplayDetails()
        {
            Console.WriteLine(
                $"{GetType().Name}: {Name}, " +
                $"Salary: {Salary:C}, " +
                $"Bonus: {CalculateBonus():C}");
        }
    }

    // Inheritance
    public sealed class Developer : Employee
    {
        public Developer(string name, decimal salary)
            : base(name, salary)
        {
        }

        // Polymorphism
        public override decimal CalculateBonus()
        {
            return Salary * 0.10m;
        }
    }

    public sealed class Manager : Employee
    {
        public Manager(string name, decimal salary)
            : base(name, salary)
        {
        }

        public override decimal CalculateBonus()
        {
            return Salary * 0.15m;
        }
    }

    public static class Program
    {
        public static void Main()
        {
            // Runtime polymorphism
            var employees = new List<Employee>
            {
                new Developer("Jinu", 90_000m),
                new Manager("Alex", 110_000m)
            };

            foreach (Employee employee in employees)
            {
                employee.DisplayDetails();
            }
        }
    }
}