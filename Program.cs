using System;

namespace MyApp
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Welcome to BMI Calculator");
            double height = GetHeight();
            double weight = GetWeight();
            double bmi = CalculateBMI(weight, height);
            Console.WriteLine($"Your BMI is: {bmi:F2}");

            // Display BMI category
            string category = GetBMICategory(bmi);
            Console.WriteLine($"Category: {category}");
        }

        static double GetHeight()
        {
            Console.WriteLine("Enter your height (cm): ");
            Console.Write("=> ");

            if (!double.TryParse(Console.ReadLine(), out double height) || height <= 0)
            {
                Console.WriteLine("Invalid height value, please enter a positive number:");
                return GetHeight();
            }
            return height;
        }

        static double GetWeight()
        {
            Console.WriteLine("Enter your weight (kg): ");
            Console.Write("=> ");

            if (!double.TryParse(Console.ReadLine(), out double weight) || weight <= 0)
            {
                Console.WriteLine("Invalid weight value, please enter a positive number:");
                return GetWeight();
            }
            return weight;
        }

        static double CalculateBMI(double weight, double height)
        {
            double heightInMeter = height / 100;
            double bmi = weight / (heightInMeter * heightInMeter);
            return bmi;
        }

        static string GetBMICategory(double bmi)
        {
            return bmi switch
            {
                < 18.5 => "Underweight",
                < 25 => "Normal weight",
                < 30 => "Overweight",
                _ => "Obese"
            };
        }
    }
}