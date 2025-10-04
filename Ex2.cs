using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiniEasyExer
{
    public static class Ex2
    {
        public static void UserAge() {

            Console.WriteLine("How old are you?");
            int age = int.Parse(Console.ReadLine()!);

            Console.WriteLine($"How old are you {age}");
        }

    }
}

// Uppgift 2 – När är du född?
//Instruktion:
//Be användaren skriva hur gammal de är.
//Beräkna sedan vilket år de är födda.
//Använd en const variabel för innevarande år.
