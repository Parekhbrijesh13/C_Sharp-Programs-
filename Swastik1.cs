// Dynamically

using System;

public class Swastik1
{
    public static void Main(string[] args)
    {
        Console.WriteLine("Enter an odd number of rows:");
        int row = Convert.ToInt32(Console.ReadLine());

        if (row % 2 == 0)
        {
            row++;
            Console.WriteLine("Convert Into Odd number: " + row);
        }

        int mid = row / 2 + 1;

        for (int i = 1; i <= row; i++)
        {
            for (int j = 1; j <= row; j++)
            {
                if (
                    ( i == 1 && j >= mid ) ||                       // Top horizontal line
                    ( i == row && j <= mid ) ||                     // Bottom horizontal line
                    ( j == 1 && i <= mid ) ||                       // Left vertical line
                    ( j == row && i >= mid ) ||                     // Right vertical line
                    ( i == mid || j == mid )                        // Middle cross
                )
                {
                    Console.Write(" *");
                }
                else
                {
                    Console.Write("  ");
                }
            }
            Console.WriteLine();
        }
    }
}
