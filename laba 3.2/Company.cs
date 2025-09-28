using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace laba_3._2
{
    internal class Company
    {
       public President president { get;  private set; }
        public List<Employee> employees { get; private set; }
        public List<Manager> managers { get; private set; }
        public List<Worker> workers{ get;  private set; }

        public Company() { }

        public Company(President president, List<Employee> employees, List<Manager> managers, List<Worker> workers)
        {
            this.president = president;
            this.employees = employees;
            this.managers = managers;
            this.workers = workers;
        }

        public void Find_Count_Of_All_Employee() 
        {
            int employeeCount = employees.Count();
            int managerCount = managers.Count();
            int workerCount = workers.Count();
            Console.WriteLine($"All employee is {employeeCount + managerCount + workerCount}");
        }
        public void Get_Entire_Salary_For_Compant() 
        {
            decimal employeesSalary = employees.Sum(n => n.salary);
            decimal managerSalary = managers.Sum(n => n.salary);
            decimal workerSalary = workers.Sum(n => n.salary);
            Console.WriteLine($"Entire salary is:{employeesSalary + managerSalary + workerSalary}");
        }
        public void Get_Most_Exp_Employees() 
        {
            var allEmployees = employees.Cast<Person>().Concat(workers.Cast<Person>()).Concat(managers.Cast<Person>());
            var employeeWithMostExp = allEmployees.OrderBy(n => n.expirience).Take(10).ToList();
            employeeWithMostExp.ForEach(n => Console.WriteLine(n));
        }
        public void Most_Young_Manager_And_Most_Old() 
        {
            var mostYoungManager = managers.OrderBy(n => n.age).Take(1);
            var mostOldManager = managers.OrderByDescending(n => n.age).Take(1);
            Console.WriteLine($"Most young:{mostYoungManager} \n Most old: {mostOldManager}");
        }
        public void Get_All_Who_Was_Born_In_October() 
        {
            var allEmployees = employees.Cast<Person>().Concat(workers.Cast<Person>()).Concat(managers.Cast<Person>());
            var whoBornInOctober = allEmployees.Where(n => n.dateOfBirh.Month == 10).ToList();
            whoBornInOctober.ForEach(n => Console.WriteLine(n));
        }
        public void Get_Raise_For_Most_Young_Volodimir() 
        {
            var allEmployees = employees.Cast<Person>().Concat(workers.Cast<Person>()).Concat(managers.Cast<Person>());
            var allVolodimir = allEmployees.Where(n => n.name == "Володимир");
            var mostYoungVolodimir = allVolodimir.OrderBy(n => n.age).First();
            mostYoungVolodimir.Get_Raise_For_Volodimir();
           
         
        }
    }
}
