using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InterfacesDemo1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            IWorker[] workers = new IWorker[3]
            {
                new Manager(),
               new Worker(),
               new Robot()
            };
            foreach (var worker in workers)
            {
                worker.Work();
            }
            IEat[] eats = new IEat[2]
            {
                new Worker(),
                new Manager(),

            };
            foreach (var eat in eats)
            {
                eat.Eat();
            }
            Console.ReadLine();
        }

        interface IWorker
        {
            void Work();

        }
        interface IEat
        {
            void Eat();
        }

        interface ISalary
        {
            void GetSalary();
        }
        class Manager : IWorker, IEat, ISalary
        {
            public void Eat()
            {
                Console.WriteLine("Manegers  lunch Time");
            }

            public void GetSalary()
            {
                Console.WriteLine("Managers Salary Time");
            }

            public void Work()
            {
                Console.WriteLine("Managers Work Time");
            }
        }
        class Worker : IWorker, IEat, ISalary
            {
                public void Eat()
                {
                     Console.WriteLine("Workers  lunch Time");
                }

                public void GetSalary()
                {
                    Console.WriteLine("Workers Salary Time");
                }

                public void Work()
                {
                     Console.WriteLine("Workers Work Time");
                }
            }
            class Robot : IWorker
            {
                public void Work()
                {
                     Console.WriteLine("Robots Work Time");
                }
            }
       
    }
}    

