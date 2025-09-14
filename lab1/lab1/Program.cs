using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            double r, h, result;
            Console.WriteLine("введите высоту ");
            h = Convert.ToDouble(Console.ReadLine());
            Console.WriteLine("введите радиус ");
            r = Convert.ToDouble(Console.ReadLine());
            result = Math.PI * r * h;
            Console.WriteLine("ответ " + result);







        }
    }
}
