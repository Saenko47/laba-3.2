using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace laba_3._2
{
    internal class FirmMassive
    {
        private List<Task1> firms = new List<Task1>();
        public FirmMassive() { }
        public FirmMassive(List<Task1> firms)
        {
            this.firms = firms;
        }
        public void Show_All_Firms() 
        {
            firms.ForEach(el => Console.WriteLine(el.name));
            
        }
        public void Show_All_Firms_That_Contain_Food() 
        {
            List<Task1> foodFirm = firms.Where(n => n.name.Contains("Food")).ToList();
            foodFirm.ForEach(el => Console.WriteLine(el.name));

        }
        public void Show_All_Firms_With_Direction_Marketing() 
        {
            List<Task1> markFirm = firms.Where(n => n.direction == Task1.DirectionOfCompany.Marketing).ToList();
            markFirm.ForEach(el => Console.WriteLine(el.name));

        }
        public void Show_All_Firms_With_Direction_Marketing_Or_IT() 
        {
            List<Task1> markOrIT = firms.Where(n => n.direction == Task1.DirectionOfCompany.Marketing || n.direction == Task1.DirectionOfCompany.IT).ToList();
            markOrIT.ForEach(el => Console.WriteLine(el.name));
        }
        public void Show_All_Firms_Witth_Amount_More_100() 
        {
            List<Task1> overOneH = firms.Where(n => n.amountOfEmployee > 100).ToList();
            overOneH.ForEach(el => Console.WriteLine(el.name));

        }
        public void Show_All_Firms_Witth_Amount_Between_100_300()
        {
            List<Task1> overOneHOrLess3H = firms.Where(n => n.amountOfEmployee > 100 && n.amountOfEmployee < 300).ToList();
            overOneHOrLess3H.ForEach(el => Console.WriteLine(el.name));

        }
        public void Show_All_Firms_In_London() 
        {
            List<Task1> FirmsInLondon = firms.Where(n => Task1.Return_City(n) == "London").ToList();
            FirmsInLondon.ForEach(el => Console.WriteLine(el.name));
        }
        public void Show_All_Firms_With_Director_Last_Name_White() 
        {
            List<Task1> direcWhite = firms.Where(n => Task1.ReturnLastName(n) == "White").ToList();
            direcWhite.ForEach(el => Console.WriteLine(el.name));
        }
        public void Show_All_Firms_With_More_2_Years_Existence() 
        {
            List<Task1> firmsOver2Year = firms.Where(n => (DateTime.Now.Year - n.datheOfFoundation.Year) > 2).ToList();
            firmsOver2Year.ForEach(el => Console.WriteLine(el.name));

        }
        public void Show_All_Firms_Over150Days()
        {
            List<Task1> firmsOver150Days = firms
                .Where(n => (DateTime.Now - n.datheOfFoundation).TotalDays > 150).ToList();

            firmsOver150Days.ForEach(el => Console.WriteLine(el.name));
        }
        public void Show_All_Firms_With_Name_White_And_Directors_Black() 
        {
            List<Task1> firmsToLazyWriteThisShi = firms.Where(n => Task1.ReturnLastName(n) == "Black" && n.name.Contains("White")).ToList();
            firmsToLazyWriteThisShi.ForEach(el => Console.WriteLine(el.name));
        }



    }
}
