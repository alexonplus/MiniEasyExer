using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiniEasyExer
{
    public static class Ex1
    {
        public  static void GreetUser() {
            Console.WriteLine("What is your name?");
           string UserName = Console.ReadLine()!;
            Console.WriteLine($"Your name is {UserName}");

            
             
        } 
    }
}

// Uppgift 1 – Säg hej!
//Instruktion:
//Be användaren skriva in sitt namn.
//Skriv sedan ut ett meddelande som säger "Hej [namn]!"
