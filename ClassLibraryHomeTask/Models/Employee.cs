using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Models
{
    public class Employee
    {
        public string Name { get; set; }
        public bool IsSuccessfull { get; set; }
        internal protected decimal Salary { get; set; }



        public Employee(string name, bool isSuccessfull, decimal salary)

        {
            Name = name;
            IsSuccessfull = isSuccessfull;
            Salary = salary;
        }
        public override string ToString()
        {
            return $"Name:{Name}\nSalary:{Salary}";

        }
    }
}
