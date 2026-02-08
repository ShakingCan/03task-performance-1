using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Integrative_programming
{
    internal class Program
    {
        static void Main(string[] args)
        {

            int g1, g2, g3, g4, g5;
            Console.WriteLine("Enter 5 grades separated by new line");
            g1 = Convert.ToInt32(Console.ReadLine());
            g2 = Convert.ToInt32(Console.ReadLine());
            g3 = Convert.ToInt32(Console.ReadLine());
            g4 = Convert.ToInt32(Console.ReadLine());
            g5 = Convert.ToInt32(Console.ReadLine());
            int sum = g1 + g2 + g3 + g4 + g5;
            double average = sum / 5.0;
            int roundedAverage = (int)average;
            Console.WriteLine("The average is " + average + " and round off to " + roundedAverage);

        }
    }
}
