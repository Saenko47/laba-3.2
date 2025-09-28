using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading.Tasks;
using static laba_3._2.Task1;

namespace laba_3._2
{
    internal class Task1Utility
    {
        static Random rnd = new Random();
        static string[] names = new string[]
{
    "John Smith",
    "Alice Brown",
    "David Johnson",
    "Emma Wilson",
    "Michael Taylor",
    "Laura Miller",
    "Robert Davis",
    "Sophia Moore",
    "Daniel White",
    "Olivia Harris"
};
     static string[] addresses = new string[]
{
    "123 Main Street, Springfield, CA 90210, UNITED STATES",
    "456 Elm Rd., Denver, CO 80203, UNITED STATES",
    "789 Maple Avenue, Boston, MA 02118, UNITED STATES",
    "1600 Pennsylvania Ave., Washington, DC 20500, UNITED STATES",
    "742 Evergreen Terrace, Springfield, IL 62704, UNITED STATES",
    "10 Downing St., London, NY 10001, UNITED STATES",
    "555 Oak Blvd., Austin, TX 73301, UNITED STATES",
    "321 Pine Street, Seattle, WA 98101, UNITED STATES",
    "88 Sunset Dr., Miami, FL 33101, UNITED STATES",
    "202 Birch Lane, Phoenix, AZ 85001, UNITED STATES"
};
      static  string[] prefixes = { "Tech", "Global", "Prime", "Green", "Next", "Smart", "Blue", "Future", "First", "Silver" };
       static string[] suffixes = { "Solutions", "Systems", "Industries", "Group", "Labs", "Enterprises", "Partners", "Networks", "Holdings", "Studios" };

        static private DateTime Get_Random_Date()
        {
            int year = rnd.Next(1950, 2025);
            int month = rnd.Next(1, 13);
            int daysInMonth = DateTime.DaysInMonth(year, month);
            int day = rnd.Next(1, daysInMonth + 1);
            DateTime date_Of_using = new DateTime(year, month, day);
            return date_Of_using;
        }
        public static List<Task1> CreacteFirms(int count) 
        { 
            List<Task1> task1s = new List<Task1>(count);
            var directions = Enum.GetValues(typeof(DirectionOfCompany));
            for (int k = 0; k < count; ++k) 
            {
                string name = prefixes[rnd.Next(0, prefixes.Length)] +" "+ suffixes[rnd.Next(0, suffixes.Length)];
                DateTime dateOfFoundation = Get_Random_Date();
                DirectionOfCompany directionOfCompany = (DirectionOfCompany)directions.GetValue(rnd.Next(directions.Length));
                string nameOfDirector = names[rnd.Next(0, names.Length)];
                int amountOfEmployee = rnd.Next(50, 1001);
                string adress = addresses[rnd.Next(0, addresses.Length)];
                Task1 task1 = new Task1(name,dateOfFoundation,directionOfCompany,nameOfDirector,amountOfEmployee,adress);
                task1s.Add(task1);

            }

        return task1s;
        }
    }
}
