using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace console
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int velikost = 5;
            Random random = new Random();
            int pocetMin = random.Next(1, velikost - 1);
            string[] pole = new string[velikost];
            for (int i = 0; i < velikost; i++)
            {
                if (i == pocetMin)
                {
                    pole[i] = pocetMin.ToString();
                } else
                {
                    pole[i] = "#";
                }
                

            }

            foreach (string a in pole){
                Console.Write(a);
            }
        }
    }
}
