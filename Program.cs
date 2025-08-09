using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ARRAY_9
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] numbers = new int[3];

            Console.WriteLine("Enter 3 numbers");

            for (int i = 0; i < 3; i++)
            {
                Console.Write($"Number {i + 1}: ");
                while (!int.TryParse(Console.ReadLine(), out numbers[i]))
                {
                    Console.WriteLine("Invalid input.");
                    Console.Write($"Number {i + 1}: ");
                }
            }
            Console.WriteLine("\nMultiplication Tables:");
            foreach (int number in numbers)
            {
                Console.WriteLine($"\nMultiplication Table for {number}:");
                for (int i = 1; i <= 10; i++)
                {
                    int result = number * i;
                    Console.WriteLine($"{number} x {i} = {result}");
                }
            }
        }
    }
}
                    
                
            