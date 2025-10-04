using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiniEasyExer
{
    public static class Ex3
    {
        public static void TypesOfDataInt()
        {
            Console.WriteLine("Print the integer number");
            int IntegerNumb = Convert.ToInt32(Console.ReadLine()!);
            Console.WriteLine($"You wrote {IntegerNumb}");
        }

        public static void TypeOfDataDouble()
        {
            Console.WriteLine("Print double number");
            double DoubleNumb = Convert.ToDouble(Console.ReadLine()!);
            Console.WriteLine($"You wrote {DoubleNumb}");

        }


        public static void TypeOfDataBool()
        {
            Console.WriteLine("Print true of false");
            bool TrueOrFalse = Convert.ToBoolean(Console.ReadLine()!);
            Console.WriteLine($"You choose {TrueOrFalse}");
        }
    }

}