using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Arrays
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //tek boyutlu dizi
            //string[] students = new string[3] { "Engin", "Derin", "Salih" };             

            //string[] students2 = { "Engin", "Derin", "Salih" };
            
            //foreach (var student in students2) 
            //{ 
            //Console.WriteLine(student);
            //}
            //Console.WriteLine();
            //Console.ReadLine();
            //çok boyutlu dizi

            string[,] regions = new string[7, 3]
              {
                  {"istanbul","Yalova","tekirdağ" },
                  {"izmir","aydın","muğla" },
                  {"antalya","mersin","adana" },
                 {"mardin","diyarbakır","urfa" },
                 {"kars","van","siirt" },
                 {"trabzon","rize","samsun" },
                 {"ankara","nevşehir","konya" }
               };
            for (int i = 0; i <= regions.GetUpperBound(0); i++)
             {
                  for (int j = 0; j <= regions.GetUpperBound(1); j++)
                    {
                    Console.WriteLine(regions[i,j]);
                   
                  }

               Console.WriteLine("***********");
             }
            
            Console.ReadLine();
        }
    }
}
