using System;

namespace Project
{
    class Program
    {
        static int sumOfDia(int[,] matrix)
        {
            int sum = 0;

            for (int i = 1; i < matrix.GetLength(0); i++)
            {
                for (int j = matrix.GetLength(1) - i; j < matrix.GetLength(1); j++)
                {
                    sum += matrix[i, j];
                }
            }
            return sum;
        }
        static void Main(string[] args)
        {
            Console.WriteLine("Enter the number n:");
            int n = int.Parse(Console.ReadLine());

            int[,] matrix = new int[n, n];
            Random random = new Random();

            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < n; j++)
                {
                    matrix[i, j] = random.Next(1, 10);
                }
            }

            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < n; j++)
                {
                    Console.Write(matrix[i, j] + " ");
                }
                Console.WriteLine();
            }

            int sum = sumOfDia(matrix);

            Console.WriteLine($"Sum: {sum}");
        }
    }
}