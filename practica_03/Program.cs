using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace practica_03
{
    internal class Program
    {
        static void Main(string[] args)
        {
            double c1, c2, c3, prom;
            Console.WriteLine("ingrese 3 calificaciones");
            c1=double.Parse(Console.ReadLine());
            c2=double.Parse(Console.ReadLine());
            c3 = double.Parse(Console.ReadLine());
            prom = (c1 + c2 + c3) / 3;
            if ( prom >= 8)
            {
                Console.WriteLine("aprobaste tilin con:" + prom);
            }
            else
            { 
                Console.WriteLine("no aprobaste tilin con:" + prom);
            }
            Console.ReadKey();
        }
    }
}
