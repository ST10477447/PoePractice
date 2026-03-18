using System;
using System.Xml.Schema;
using static System.Console;


namespace PoePractice
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Validation valid = new Validation();

            string[] keywords = { "software", "web", "array", "oop", "debugging" };

            string[] response = { "Software development is the process of designing, building, testing, and maintaining software applications.",
            "Web development focuses on building websites and wed applications using technologies like HTML, CSS, JavaScript, and backend languages.",
            "An array is a data structure that stores multiple values of the same type in a single variable.", 
            "OOP stands for Object-Oriented Programming. It uses concepts like classes, inheritence, polymorphism, abstraction, and encapsulation.", 
            "Debugging is the process of identifying and fixing errors or bugs in the program."};

            while (true)
            {
                WriteLine("Ask any question related to Software Development");
                string questions = ReadLine().ToLower();

                if (questions == "exit")
                {
                    WriteLine("Thank you for your service");
                    break;
                }

                string[] spited = questions.Split(' ');

                bool found = false;

                foreach (string s in spited)
                {
                    for (int i = 0; i < keywords.Length; i++)
                    {
                        if (s == keywords[i])
                        {
                            WriteLine($"Chatbot: {response[i]}");
                        }
                    }
                    if (!found)
                    {
                        WriteLine("Please enter Software Related questions");
                    }      
                }
            }
            
        }
    }
}
