using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace laba_3._2
{
    abstract internal class Person
    {
        public enum Status { 
        Worker,
        Employee,
        Manager,
        President,
        None
        }
        const string pattern = @"^[А-ЯІЇЄ][а-яіїє]+$";
       
        public string name { get; private set; }
        public string surName { get; private set; }
        public DateTime dateOfBirh { get; private set; }
        public int age => DateTime.Now.Year - dateOfBirh.Year ;
        public decimal salary { get; private set; }
        public int expirience { get; private set; }
        public bool isHaveUniversityDegree { get; private set; }
        public Status status { get; protected set; }
        public Person() { }
        public Person(string name, string surName, DateTime dateOfBirh, decimal salary,int expirience, bool isHaveUniversityDegree)
        {
            this.name = Regex.IsMatch(name, pattern) ? name : throw new Exception("Wrong name format");
            this.surName = Regex.IsMatch(surName, pattern) ? surName : throw new Exception("Wrong surName format");
            this.dateOfBirh = dateOfBirh;
            this.salary = salary > 0 ? salary : throw new Exception("Wrong salary format");
            this.expirience = expirience >= 0 ? expirience : throw new Exception("Wrong experience format");
            this.isHaveUniversityDegree = isHaveUniversityDegree;
           
        }
        public void Get_Raise_For_Volodimir() 
        {
            salary += salary / 3; 
        }
        private string Does_Have_Univercity_Degree() 
        {
            return isHaveUniversityDegree ? "Yes" : "No";
        }
        public override string ToString() 
        {
            return $"Name:{name} {surName}\n" +
                    $"Age: {age}\n" +
                    $"Date of birh:{dateOfBirh}\n" +
                    $"Salary:{salary}\n" +
                    $"Expirience:{expirience}\n" +
                    $"Does have Univercity degree: {Does_Have_Univercity_Degree()}\n" +
                    $"Status:{status}";
        }

      
    }
}
