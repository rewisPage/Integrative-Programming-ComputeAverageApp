using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ComputeAverageApp
{
    internal class ComputeAverageProgram
    {
        static void Main(string[] args)
        {
            // Input count
            int count = 5;

            // Sum of all grade values
            double sum = 0;

            Console.WriteLine("Enter 5 Grades: ");

            // For Loop
            for (int i = 0; i < count; i++)
            {
                // User input
                Console.Write($"Enter value {i + 1}: ");
                double value = Convert.ToDouble(Console.ReadLine());

                // Add-assignment operator
                sum += value;
            }

            // Get the average
            double average = sum / count;

            // Round off the average
            double roundedAverage = Math.Round(average);

            // Display the average
            Console.WriteLine("The average is: " + average + " and round off to " + roundedAverage);
            Console.WriteLine("Press any key to exit...");
            Console.ReadKey();
        }
    }
}
