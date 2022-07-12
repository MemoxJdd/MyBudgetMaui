using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Collections
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Console.WriteLine(cities[2]);
           // List();
           Dictionary<string, string> dictonary = new Dictionary<string, string>();
            dictonary.Add("book", "kitap");
            dictonary.Add("table", "tablo");
            dictonary.Add("computer", "bilgisayar");
           // Console.WriteLine(dictonary["table"]);
            //Console.WriteLine(dictonary["glass"]);
            foreach(var key in dictonary)
            {
                    Console.WriteLine(key);
            }
           Console.WriteLine( dictonary.ContainsKey("glass"));
            Console.WriteLine(dictonary.ContainsKey("table"));
            Console.ReadLine();
        }

        private static void List()
        {
            List<string> cities = new List<string>();
            cities.Add("Ankara");
            cities.Add("İstanbul");

            foreach (var city in cities)
            {
                Console.WriteLine(city);
            }
            // Console.ReadLine();

            //List<Customer> customers = new List<Customer>();
            //customers.Add(new Customer { Id = 1, FirstName = "Engin" });
            //customers.Add(new Customer { Id = 2, FirstName = "Derin" });


            List<Customer> customers = new List<Customer>
            {
                new Customer { Id = 1, FirstName = "Engin" },
                new Customer { Id = 2, FirstName = "Derin" }

            };

            var customer2 = new Customer()
            {
                Id = 3,
                FirstName = "Salih"

            };
            customers.Add(customer2);
            customers.AddRange(new Customer[2]
               { new Customer {Id=4,FirstName="Ali" },
                new Customer {Id=5,FirstName="Ayşe" }

                });
            //customers.Clear();
            Console.WriteLine(customers.Contains(customer2));
            customers.Add(customer2);
            var index2 = customers.LastIndexOf(customer2 as Customer);
            var index = customers.IndexOf(customer2);
            Console.WriteLine("Index {0}", index);
            customers.Insert(0, customer2);
            customers.Remove(customer2 as Customer);
            foreach (var customer in customers)

            {
                Console.WriteLine(customer.FirstName);
            }
            var count = customers.Count();
            Console.WriteLine("Count:{0}", count);
        }

        private static ArrayList ArrayList()
        {
            ArrayList cities = new ArrayList();
            cities.Add("Ankara");
            cities.Add("Adana");
            cities.Add("İstanbul");
            cities.Add('A');
            cities.Add(1);
            foreach (var city in cities)

            {
                Console.WriteLine(city);
            }

                return cities;
            
        }
    }
    class Customer
    {
        public string FirstName { get; set; }
        public int Id { get; set; }
    }
}
