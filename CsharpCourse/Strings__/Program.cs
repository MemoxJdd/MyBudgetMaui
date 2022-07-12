using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Strings__
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Intro();

            string sentence = "My name is Mehmet Çeken";
            var result = sentence.Length;
            var result2=sentence.Clone();
            bool result3 = sentence.EndsWith("n");
            bool result4 = sentence.StartsWith("m");
            var result5 = sentence.IndexOf("name");
            var result6 = sentence.IndexOf(" ");//cumledeki ilk boşluğu bulur
            var result7 = sentence.LastIndexOf(" ");//cumledeki son boşluğu bulur
            var result8 = sentence.Insert(0, "Hello,");//cumlenın 0. karakterine hello yazar
            var result9=sentence.Substring(3,4);//cumlenin 3 karekterden saonr 4 karakteri alır
            var result10=sentence.ToLower();//kucuk harfe cevirir
            var result11=sentence.ToUpper();//buyuk harfe cevirir
            var result12=sentence.Replace(" ","-");
            //cumledeki boşlukları tire ile değiştirir
            var result13 = sentence.Remove(2,5);//cumlede 2. karakterden sonraki 5 karakteri çıkarır
            Console.WriteLine(result13);

            Console.ReadLine();

        }

        private static void Intro()
        {
            string city = "Ankara";
            // Console.WriteLine(city[0]);
            foreach (var item in city)
            {
                Console.WriteLine(item);

            }
            string city2 = "istanbul";
            //string result = city + city2;
            //Console.WriteLine(result);
            Console.WriteLine(String.Format("{0} {1}", city, city2));
        }
    }
}
