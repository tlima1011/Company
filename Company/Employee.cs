using System;
using System.Collections.Generic;
using System.Globalization;

namespace Company
{
    internal class Employee
    {
        public int id { get; set; } 
        public string name { get; set; } 
        public double salary { get; set; }



        public void increaseSalary(double percentage)
        {
            //v = salary + (salary * percentage / 100);
            salary += salary * percentage / 100.0;
        }

        public override string ToString()
        {
            return id + ", " + name + ", " + salary.ToString("F2",CultureInfo.InvariantCulture);
        }

    }
}
