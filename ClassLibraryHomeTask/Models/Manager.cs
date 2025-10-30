using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Transactions;

namespace Models
{
    public class Manager : Employee
    {
        public Manager(string name, bool isSuccessfull, decimal salary) : base(name, isSuccessfull, salary) { }


        protected Employee GetPromotion(Employee employee)
        {
            employee.Salary += 100;
            return employee;
        }

        public Employee Promotion(Employee employee)
        {
            return GetPromotion(employee);

        }


    }
}

