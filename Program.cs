using System;

namespace Homework01
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Name: Reggie");
            Console.WriteLine("Favorite Color: Pink");
            Console.WriteLine("Current Year: 2026");
            Console.WriteLine();
            int age = 19;
            decimal heightInMeters = 1.6002;
            char favoriteLetter = 'R';
            bool likesProgramming = false;
            Console.WriteLine("Age: " + age);
            Console.WriteLine("Height in meters: " + heightInMeters);
            Console.WriteLine("Favorite letter: " + favoriteLetter);
            Console.WriteLine("Likes programming: " + likesProgramming);
            Console.WriteLine();
            const double PI = 3.14159;
            int radius = 5;
            double area = PI * radius * radius;
            Console.WriteLine("Area of circle w/radius 5: " + area);
            Console.WriteLine();
            string firstName = "Reggie";
            long population = 430000;
            double temperature = 23.5;
            bool isStudent = true;
            Console.WriteLine("First Name: " + firstName);
            Console.WriteLine("Population: " + population);
            Console.WriteLine("Temperature (Celsius): " + temperature);
            Console.WriteLine("Is Student: " + isStudent);
        }
    }
}
