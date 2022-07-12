using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Conditionals
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var number = 120;
            // if (number==10)
            // {
            // Console.WriteLine("Number is 10");
            // }
            //else if (number==20)
            //{
            // Console.WriteLine("Number is 20");
            // }

            // else
            // {
            //  Console.WriteLine("Number is Not 10 or 20");
            // }
            //switch (number)
            //{
            //    case 10:
            //        Console.WriteLine("Number is 10");
            //        break;
            //    case 20:
            //        Console.WriteLine("Number is 20");
            //        break;

            //    default:
            //        Console.WriteLine("Number is Not 10 or 20");
            //        break;

            //}
            if (number >= 0 && number <= 100)
            {
                Console.WriteLine("number is between 0-100");
}
            else if (number >100 && number <= 200)
            {
                Console.WriteLine("number is between 100-200");
            }
            else if (number > 200|| number>0)
            {
                Console.WriteLine("number is les than zero or greater 200");
            }
            Console.ReadLine();
        }

    }
}
