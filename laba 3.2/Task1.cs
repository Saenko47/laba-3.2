using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace laba_3._2
{
   
    internal class Task1
    {
       public enum DirectionOfCompany{ 
       IT,
       Marketing,
       Finance,
       Secvice,
       Food
        }
        private string RegexForName = @"[A-Z][a-z]+\s[A-Z][a-z]+";
        private string RegexForAdress = @"^\d+\s[\w\s.-]+,\s*[\w\s.-]+,\s*[A-Z]{2}\s*\d{5},\s*[A-Z\s]+$";
        public string name { get; private set; }
        public DateTime datheOfFoundation { get; private set; }
        public DirectionOfCompany direction { get; private set; }
        public string nameOfDirector { get; private set; }
        public int amountOfEmployee { get; private set; }
        public string adress { get; private set; }
        

        public Task1() { }
        public Task1(string name, DateTime datheOfFoundation, DirectionOfCompany direction, string nameOfDirector, int amountOfEmployee, string adress)
        {
            this.name = name;
            this.datheOfFoundation = datheOfFoundation;
            this.direction = direction;
            this.nameOfDirector = Regex.IsMatch(nameOfDirector, RegexForName)? nameOfDirector: "No Name";
            this.amountOfEmployee = amountOfEmployee;
            this.adress = Regex.IsMatch(adress,RegexForAdress)? adress: "No adress";
        }
        static public string Return_City(Task1 t) 
        { 
            string info = t.adress.Split(',')[1].Trim(); ;
            return info;
        }
        static public string ReturnLastName(Task1 t) 
        { 
            string lastName = t.nameOfDirector.Split(" ")[1].Trim();
            return lastName;    
        }
        public override string ToString() {
            return $"Name of organization: {name} \n " +
                    $"Date of foundation: {datheOfFoundation}\n " +
                    $"Direction of company:{direction}\n " +
                    $"Name of director:{nameOfDirector}\n " +
                    $"amunt of employees:{amountOfEmployee}\n" +
                    $"Adress: {adress} ";
        }
    }
}
