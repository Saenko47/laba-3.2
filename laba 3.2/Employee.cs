using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace laba_3._2
{
    internal class Employee:Person
    {
        public Employee() { }
        public Employee(string name, string surName, DateTime dateOfBirh, decimal salary, int expirience, bool isHaveUniversityDegree, Status Status) : base(name, surName, dateOfBirh, salary, expirience, isHaveUniversityDegree)
        {
            this.status = Status.Employee;
        }
    }
}
