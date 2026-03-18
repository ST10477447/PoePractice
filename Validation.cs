using System;
using static System.Console;
using System.Text.RegularExpressions;

namespace PoePractice
{
    internal class Validation
    {
        public Validation()
        {
            WriteLine("Please enter your name");
            string name = Console.ReadLine();

            while (true)
            {
                if (String.IsNullOrWhiteSpace(name))
                {
                    WriteLine("The field for the username cannot be empty");
                    name = Console.ReadLine();
                    continue;
                }
                if (name.Length < 2)
                {
                    WriteLine("Name shoule be more than two characters long");
                    name = Console.ReadLine();
                    continue;
                }
                if (!Regex.IsMatch(name, @"^[a-zA-Z]+$"))
                {
                    WriteLine("Name should only be alphabets");
                    name = Console.ReadLine();
                    continue;
                }
                break;
            }
            WriteLine($"Good afternoon {name}");
        }
    }
}