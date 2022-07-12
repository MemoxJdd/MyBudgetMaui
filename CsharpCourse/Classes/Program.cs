using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Classes
{
    internal class Program
    {
        static void Main(string[] args)
        {
            CustomerManager customerManager = new CustomerManager();
            customerManager.Add();
            customerManager.Update();
            ProductManager productManager = new ProductManager();
            productManager.Add();
            productManager.Update();
            Customer customer = new Customer();
            customer.Name = "Metin Gul";
            customer.Id = 1;
            customer.Address = "Ataturk cad. No:255";
            Customer customer2 = new Customer {
            Id = 2,Name="Metin Gul",Address= "Ataturk cad. No:255"

            };
            Console.WriteLine(customer2.Name);                        
            

            Console.ReadLine();
        }
    }
   
    
}
