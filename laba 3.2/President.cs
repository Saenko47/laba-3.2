using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace laba_3._2
{
    internal class President
    {
        const string pattern = @"^[А-ЯІЇЄ][а-яіїє]+$";
        public string name { get; private set; }
        public string surName { get; private set; }
        public Person.Status status { get; private set; }

        public President() { }
        public President(string name, string surName, Person.Status status)
        {
            this.name = Regex.IsMatch(name, pattern) ? name : throw new Exception("Wrong name format");
            this.surName = Regex.IsMatch(surName, pattern) ? surName : throw new Exception("Wrong surName format");
            this.status = Person.Status.President;
        }

    }
}
