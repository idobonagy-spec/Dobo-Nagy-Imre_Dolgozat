using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _1.feladat
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Write("alma kg ara: ");
            int kg = int.Parse(Console.ReadLine());
            Console.Write("hany kg almat veszel: ");
            int kg2 = int.Parse(Console.ReadLine());

            int db = kg * kg2;
            Console.Write($"Ennyi az alma ara {db} korona");


            Console.ReadKey();

        }
    }
}
