using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace laba_3._2
{
    internal class Task2
    {
        List<Phone> phones;
        public Task2() { }
        public Task2(List<Phone> phones)
        {
            this.phones = phones;
        }
        public void Get_Amount_Of_Phones()
        {
            int count = phones.Count();
            Console.WriteLine(count);
        }
        public void Get_Amount_Of_Phones_Over_100()
        {
            int count = phones.Count(n => n.price > 100);
            Console.WriteLine(count);
        }
        public void Get_Amount_Of_Phones_Beetwen_400_700()
        {
            int count = phones.Count(n => n.price > 400 && n.price < 700);
            Console.WriteLine(count);
        }
        public void Get_Amount_By_Producer(Phone.Producer producere)
        {
            int count = phones.Count(n => n.producer == producere);
            Console.WriteLine(count);
        }
        public void Get_Phone_With_Min_Price()
        {
            Phone phone = phones.OrderBy(n => n.price).First();
            Console.WriteLine(phone);
        }
        public void Get_Phones_With_Max_Price()
        {
            Phone phone = phones.OrderByDescending(n => n.price).First();
            Console.WriteLine(phone);
        }
        public void Get_Oldest_Phone()
        {
            Phone phone = phones.OrderBy(n => n.dateOfPublishing).First();
            Console.WriteLine(phone);
        }
        public void Get_Last_Phone()
        {
            Phone phone = phones.OrderByDescending(n => n.dateOfPublishing).First();
            Console.WriteLine(phone);
        }
        public void Get_Avarage_Price()
        {
            decimal avarage = phones.Average(n => n.price);
            Console.WriteLine(avarage);
        }
        public void Get_3_Oldest_Phones()
        {
            var phone = phones.OrderBy(n => n.dateOfPublishing).Take(3).ToList();
            phone.ForEach(phone => Console.WriteLine(phone.name));

        }
        public void Get_3_Lastest_Phones()
        {
            var phone = phones.OrderByDescending(n => n.dateOfPublishing).Take(3).ToList();
            phone.ForEach(phone => Console.WriteLine(phone.name));

        }
        public void Get_5_Most_Cheapest()
        {
            var phone = phones.OrderBy(n => n.price).Take(5).ToList();
            phone.ForEach(phone => Console.WriteLine(phone.name));
        }
        public void Get_5_Most_Expancive()
        {
            {
                var phone = phones.OrderByDescending(n => n.price).Take(5).ToList();
                phone.ForEach(phone => Console.WriteLine(phone.name));
            }
        }
        public void Get_Anallisys_For_Producer() 
        {
            var producers = phones.GroupBy(n => n.producer).ToList();
            producers.ForEach(prod => Console.WriteLine($"{prod.Key} - {prod.Count()}"));
        }
        public void Get_Analisys_By_Models() 
        {
            var modelAnalisys = phones.GroupBy(n => n.name).ToList();
            modelAnalisys.ForEach(model => Console.WriteLine($"{model.Key} - {model.Count()}"));
        }
        public void Get_Statistics_By_Year() 
        {
            var yearAnalys = phones.GroupBy(n => n.dateOfPublishing.Year).ToList();
            yearAnalys.ForEach(yearAnaly => Console.WriteLine($"{yearAnaly.Key}-{yearAnaly.Count()}"));
        }
    }
}
       

