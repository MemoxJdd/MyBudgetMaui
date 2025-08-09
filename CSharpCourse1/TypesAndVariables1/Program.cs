using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TypesAndVariables1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Value Types

            // Console.WriteLine("Hello World");
            char character = 'A';
            bool condition=false;
            int number1 = 2147483647;
            long number2 = 9223372036854775807;
            short number3 = -32768;
            byte number4 = 255;
            Console.WriteLine("Number1 is {0}",number1);//32 bit
            Console.WriteLine("Number2 is {0}",number2);//64 bit
            Console.WriteLine("Number3 is {0}", number3);
            Console.WriteLine("Number4 is {0}", number4);
            Console.WriteLine(condition);
            Console.ReadLine();
        }
    }
}
