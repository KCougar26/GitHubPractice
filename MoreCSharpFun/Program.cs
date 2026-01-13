using System;

namespace MoreCSharpFun // Use your project's name here
{
    internal class Program
    {
        private static void Main(string[] args)
        {
            PrintStuff ps = new PrintStuff("PT");
            string name = "";
            
            Console.WriteLine("Please enter your name.");
            name = Console.ReadLine();
            ps.PrintName(name);
        }

        
    }
}