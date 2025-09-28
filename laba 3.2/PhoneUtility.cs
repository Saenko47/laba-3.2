using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace laba_3._2
{
    internal class PhoneUtility
    {
        static Random rnd = new Random();

        static string[] phoneNames = new string[]
        {
        "Galaxy S", "iPhone", "Pixel", "Redmi", "Moto", "ThinkPhone", "Nokia Lumia"
        };

        static private DateTime GetRandomDate()
        {
            int year = rnd.Next(2005, 2025);      
            int month = rnd.Next(1, 13);
            int day = rnd.Next(1, DateTime.DaysInMonth(year, month) + 1);
            return new DateTime(year, month, day);
        }

        public static List<Phone> CreatePhones(int count)
        {
            List<Phone> phones = new List<Phone>(count);
            var producers = Enum.GetValues(typeof(Phone.Producer));

            for (int i = 0; i < count; i++)
            {
                
                Phone.Producer producer = (Phone.Producer)producers.GetValue(rnd.Next(producers.Length));

               
                string model = phoneNames[rnd.Next(phoneNames.Length)];
                string name = $"{producer} {model} {rnd.Next(1, 21)}"; 

             
                decimal price = rnd.Next(200, 2001) * 10; 

              
                DateTime dateOfPublishing = GetRandomDate();

                Phone phone = new Phone(name, producer, price, dateOfPublishing);
                phones.Add(phone);
            }

            return phones;
        }
    }
}
