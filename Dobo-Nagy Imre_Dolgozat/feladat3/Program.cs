using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace feladat3
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Write("add meg a nevedet: ");
            string nev = Console.ReadLine();
            Console.Write("add meg a korodat: ");
            int kor = int.Parse(Console.ReadLine());

            if (kor>=18)
            {
                Console.WriteLine($"{nev} nagykoru");
            }

            else
            {
                Console.WriteLine($"{nev} kiskoru");
            }


            Console.ReadKey();
        }
    }
}
