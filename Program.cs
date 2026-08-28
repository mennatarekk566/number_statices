using System;
using System.Collections.Generic;

namespace depi2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("How many numbers do you want to enter? ");
            string countInput = Console.ReadLine();
            bool isCountValid = int.TryParse(countInput, out int count);

            if (!isCountValid || count <= 0)
            {
                Console.WriteLine("Invalid input! Please enter a valid positive integer.");
                return;
            }

            List<int> numbers = new List<int>();

            for (int i = 1; i <= count; i++)
            {
                Console.Write($"Enter number {i}: ");
                string input = Console.ReadLine();
                bool isValid = int.TryParse(input, out int number);

                if (isValid)
                {
                    numbers.Add(number);
                }
                else
                {
                    Console.WriteLine("Invalid number! Please enter a valid integer.");
                    i--;
                }
            }

            int sum = 0;
            int max = numbers[0];
            int min = numbers[0];

            foreach (int number in numbers)
            {
                sum += number;

                if (number > max)
                {
                    max = number;
                }

                if (number < min)
                {
                    min = number;
                }
            }

            double average = (double)sum / numbers.Count;

            Console.WriteLine($"\nTotal Sum: {sum}");
            Console.WriteLine($"Average: {average}");
            Console.WriteLine($"Maximum Number: {max}");
            Console.WriteLine($"Minimum Number: {min}");

            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }
    }
}