using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ejer_pj
{
    internal class Program
    {
        static void Main(string[] args)
        {
            double num;
            Console.WriteLine("Ingrese un numero decimal: ");
            string deci = Console.ReadLine().Trim();
            if (deci.Contains("."))
            {
                string[] x = deci.Split('.');//antes del punto es indice 0 y el otro lado es 1 osea que si hubiera otro punto y otro numero despues seria otro indice
                if (x[0].Length == 1 && x[1].Length == 2)
                {
                    num = double.Parse(deci);
                    Console.WriteLine("Decimal: " + num);
                }
                else Console.WriteLine("Solo se permiten 1 entero y 2 decimales");
            }
            else Console.WriteLine("Solo se permite decimales");
        }
    }
}
