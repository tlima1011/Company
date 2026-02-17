using System;
using System.Globalization;
using System.Collections.Generic;

namespace Company
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Employee> employees = new List<Employee>(); 
            Console.WriteLine("How many employees will be registered? ");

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



            Console.WriteLine("\nUpdated list of employees: ");
            foreach(Employee e in employees)
            {
                Console.WriteLine(e);
            }

        }
    }
}