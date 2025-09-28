using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace laba_3._2
{
    internal class Phone
    {
        public enum Producer 
        { 
        Apple,
        Samsung,
        Nokia,
        Xiaomi,
        Google,
        Lenovo
        }
        public string name { get; private set; }
        public Producer producer { get; private set; }
        public decimal price { get; private set; }
        public DateTime dateOfPublishing { get; private set; }
        public Phone() { }
        public Phone(string name, Producer producer, decimal price, DateTime dateOfPublishing) {
        this.name = name;
        this.producer = producer;
        this.price = price;
        this.dateOfPublishing = dateOfPublishing;
        }
    }
}
