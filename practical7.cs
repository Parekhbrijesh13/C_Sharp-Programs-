using System;
namespace pro
{
    public class practical7
    {
        public static void Main(String[] args)
        {
            Console.WriteLine("Enter number of rows:");
            int row = Convert.ToInt32(Console.ReadLine());

            int[][] arr = new int[row][]; // Jagged array declaration

            // Input for each row
            for (int i = 0; i < row; i++)
            {
                Console.WriteLine("Enter number of columns for row {0}:", i);
                int col = Convert.ToInt32(Console.ReadLine());

                arr[i] = new int[col]; // Initializing each row with its column size

                for (int j = 0; j < col; j++)
                {
                    Console.Write("Enter value for arr[{0}][{1}]: ", i, j);
                    arr[i][j] = Convert.ToInt32(Console.ReadLine());
                }
            }

            // Display the matrix
            Console.WriteLine("\nMatrix Elements:");
            for (int i = 0; i < arr.Length; i++)
            {
                for (int j = 0; j < arr[i].Length; j++)
                {
                    Console.Write(" {0} ", arr[i][j]);
                }
                Console.WriteLine();
            }

            // Calculate and display sum of each row
            Console.WriteLine("\nSum of each row:");
            for (int i = 0; i < arr.Length; i++)
            {
                int sum = 0;
                for (int j = 0; j < arr[i].Length; j++)
                {
                    sum += arr[i][j];
                }
                Console.WriteLine("Sum of row {0}: {1}", i, sum);
            }
        }
    }
}
