using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClassLibrary.Inheritance
{
    public class Employee
    {
        public virtual void Print()
        {
            Console.WriteLine("Employee is working");
        }
    }

    public class Manager : Employee {
    
      public override void Print()
        {
            Console.WriteLine("Manager is managing");
        }
    }
}

