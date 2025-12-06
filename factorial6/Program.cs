using System;

namespace factorial6
{
    class Program
    {
        static long Factorial(int n)
        {
            if (n <= 1)
                return 1;

            return n * Factorial(n - 1);
        }
        static void Main(string[] args)
        {
            int[] numbers = new int[6];

            Console.WriteLine("enter 6 number:");

            for (int i = 0; i < 6; i++)
            {
                numbers[i] = int.Parse(Console.ReadLine());
            }

            Console.WriteLine("\n result Factorials :");

            for (int i = 0; i < 6; i++)
            {
                Console.WriteLine($"Factorial {numbers[i]} = {Factorial(numbers[i])}");
            }

            Console.ReadKey();
        }
    }
}
