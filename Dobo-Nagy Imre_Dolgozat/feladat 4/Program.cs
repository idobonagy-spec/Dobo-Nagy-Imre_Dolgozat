using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace feladat_4
{
    class Program
    {
        static void Main(string[] args)
        {
            
            List<int> szamok = new List<int>();
            Random r = new Random();
            for (int i = 0; i < 20; i++)
            {
                int vszam = r.Next(0, 101);
                szamok.Add(vszam);
            }

            Console.WriteLine($"Generalt szamok: {string.Join(" ", szamok)}");




            Console.ReadKey();
        }
    }
}
