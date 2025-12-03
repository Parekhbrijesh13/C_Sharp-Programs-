using System;

public class jag
{
    public static void Main(string[] args)
    {
        Console.WriteLine("Enter number of rows:");
        int row = Convert.ToInt32(Console.ReadLine());

        int[][] arr = new int[row][];
        int col;

        // Taking input for jagged array
        for (int i = 0; i < row; i++)
        {
            Console.WriteLine("Enter number of columns for row {0}:", i);
            col = Convert.ToInt32(Console.ReadLine());

            arr[i] = new int[col];

            for (int j = 0; j < col; j++)
            {
                Console.WriteLine("Enter element for arr[{0}][{1}]:", i, j);
                arr[i][j] = Convert.ToInt32(Console.ReadLine());
            }
        }

        // Displaying jagged array
        Console.WriteLine("\nThe jagged array is:");
        for (int i = 0; i < arr.Length; i++)
        {
            for (int j = 0; j < arr[i].Length; j++)
            {
                Console.Write(arr[i][j] + " ");
            }
            Console.WriteLine();
        }

        Console.ReadLine();
    }
}
