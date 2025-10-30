using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Models
{
    public class Assistant : Manager
    {
        public Assistant(string name, bool isSuccessfull, decimal salary) : base(name, isSuccessfull, salary) { }


        public void GetFeedBack(Employee employee)
        {
            if (employee.IsSuccessfull)
            {
                Console.WriteLine(Promotion(employee));
            }
            else
            {
                Console.WriteLine("Unsuccesssfull");
            }


        }


    }
}
