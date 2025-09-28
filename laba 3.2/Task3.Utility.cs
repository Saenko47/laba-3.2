using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static laba_3._2.Person;

namespace laba_3._2
{
    internal class Task3
    {
      
        static Random rnd = new Random();

        
        static string[] firstNames = { "Олексій", "Володимир", "Ірина", "Софія", "Марія", "Петро", "Андрій", "Євген", "Ігор", "Тетяна" };
        static string[] lastNames = { "Шевченко", "Франко", "Коцюбинський", "Лисенко", "Кравчук", "Гончаренко", "Коваленко", "Мельник", "Сидоренко", "Данилюк" };

        private static DateTime GetRandomDate()
        {
            int year = rnd.Next(1960, 2005); 
            int month = rnd.Next(1, 13);
            int day = rnd.Next(1, DateTime.DaysInMonth(year, month) + 1);
            return new DateTime(year, month, day);
        }

        public static List<Person> CreatePeople(int count, Status status_m )
        {
            List<Person> people = new List<Person>(count);
           
            string s = status_m.ToString();

            for (int i = 0; i < count; i++)
            {
                string name = firstNames[rnd.Next(firstNames.Length)];
                string surname = lastNames[rnd.Next(lastNames.Length)];
                DateTime birth = GetRandomDate();
                decimal salary = rnd.Next(8000, 50001); 
                int experience = rnd.Next(0, 41);       
                bool hasDegree = rnd.Next(2) == 0;


                Person.Status status = status_m;


                Person person;

                switch (status_m)
                {
                    case Person.Status.Worker:
                        person = new Worker(name, surname, birth, salary, experience, hasDegree, status);
                        break;
                    case Person.Status.Employee:
                        person = new Employee(name, surname, birth, salary, experience, hasDegree, status);
                        break;
                    case Person.Status.Manager:
                        person = new Manager(name, surname, birth, salary, experience, hasDegree, status);
                        break;
                    default:
                        throw new Exception("Invalid status");
                }

                people.Add(person);
            }

            return people;
        }
    }
}
