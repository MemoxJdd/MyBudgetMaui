using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Inheritance
{
    //Kalıtım,Miras
    internal class Program
    {
        static void Main(string[] args)
        {
            person[] persons = new person[3]
            {
               new Customer{FirstName="Engin" },
            new Student{FirstName="Derin" },
            new person{FirstName="Salih" }
            };
            foreach (var person in persons)
            {
                Console.WriteLine(person.FirstName);
            }
            Console.ReadLine();
        }
    }
    class person
    {
        public int Id { get; set; }
        public string FirstName { get; set; }    
       
        public string LastName { get; set; }    
    }
    class Student:person
    {
       public string Department { get; set; }

    }
    class Customer : person
    {
        public string city { get; set; }
    }
}
