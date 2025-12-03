using System;
namespace pro
{
    public class practical6
    {
        public static void Main(String[] args)
        {
            Console.WriteLine("Enter a row:");
            int row = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("Enter a col:");
            int col = Convert.ToInt32(Console.ReadLine());

            int[,] arr = new int[row, col];

            for (int i = 0; i < arr.GetLength(0); i++)
            {
                for (int j = 0; j < arr.GetLength(1); j++)
                {
                    Console.WriteLine("Enter a value for arr[{0},{1}]:", i, j);
                    arr[i, j] = Convert.ToInt32(Console.ReadLine());
                }
            }

            Console.WriteLine("\nMatrix Elements:");
            for (int i = 0; i < arr.GetLength(0); i++)
            {
                for (int j = 0; j < arr.GetLength(1); j++)
                {
                    Console.Write(" {0} ", arr[i, j]);
                }
                Console.WriteLine();
            }


            Console.WriteLine("\nSum of each row:");
            for (int i = 0; i < arr.GetLength(0); i++)
            {
                int sum = 0; 
                for (int j = 0; j < arr.GetLength(1); j++)
                {
                    sum += arr[i, j];
                }
                Console.WriteLine("Sum of row {0}: {1}", i, sum);
            }
        }
    }
}
