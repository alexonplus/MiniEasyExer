using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiniEasyExer
{
    public static class Ex5
    {
        public static void Colors() { 
        
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("This is RED");

            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("This is YELLOW");

            Console.ResetColor();
            Console.WriteLine("Default color");
        }
    }
}
