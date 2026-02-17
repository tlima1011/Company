using System;
using System.Collections.Generic;
using System.Diagnostics.Metrics;
using System.Globalization;

namespace Company
{
    internal class Program
    {
        static void Main(string[] args)
        {
              
            List<Employee> employees = new List<Employee>(); 
            Console.Write("How many employees will be registered? ");

            int n = int.Parse(Console.ReadLine()); 

            for(int i = 0; i < n; i++)
            {
                Console.WriteLine("Employee #" +(i + 1));
                //Employee #1:
                Console.Write("Id: ");
                int j = int.Parse(Console.ReadLine());
                //Id: 333
                Console.Write("Name: ");
                string nome = Console.ReadLine();
                //Maria Brown
                Console.Write("Salary: ");
                double s = double.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);
                //Salary: 4000.00
                employees.Add(new Employee { id = j, name = nome, salary = s});
                Console.WriteLine();
            }

            Console.Write("Enter the employee id that will have salary increase: ");
            int number = int.Parse(Console.ReadLine());
            //536
            Employee emp = employees.Find(x => x.id == number);
            //Console.WriteLine(pos);

            if (emp != null)
            {
                Console.Write("Enter the percentage: ");
                double p = double.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);
                emp.increaseSalary(p);  
            }
            else
            {
                Console.WriteLine("This id does not exist! ");
            }

            Console.WriteLine("\nUpdated list of employees: ");
            foreach(Employee epl in employees)
            {
                Console.WriteLine(epl);
            }

        }
    }
}