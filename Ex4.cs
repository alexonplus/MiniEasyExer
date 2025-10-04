using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiniEasyExer
{
    public static class Ex4
    {
        public static void EasyMath()
        {
            {

                Console.WriteLine("Write first number");

                int FirstNumber = Convert.ToInt32(Console.ReadLine());

                Console.WriteLine("Write second number");

                int SecondNumber = Convert.ToInt32(Console.ReadLine());

                int Calc = FirstNumber + SecondNumber;

                Console.WriteLine($"The sum of two numbers {Calc}");
            }
        }

    }
}
   
    

