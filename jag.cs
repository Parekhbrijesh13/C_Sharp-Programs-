using System;

public class JaggedArray
{
    public void arr(ref int a)
    {
        int[][] ar = new int[a][];
        
        for (int i = 0; i < a; i++)
        {
            Console.WriteLine("Enter the number of columns for row {0}:", i);
            int col = Convert.ToInt32(Console.ReadLine());
            ar[i] = new int[col]; // Allocate memory for each row

            Console.WriteLine("Enter {0} elements for row {1}:", col, i);
            for (int j = 0; j < col; j++)
            {
                ar[i][j] = Convert.ToInt32(Console.ReadLine());
            }
        }

        Console.WriteLine("\nArray elements are:\n");
        for (int i = 0; i < a; i++)
        {
            for (int j = 0; j < ar[i].Length; j++) // Use ar[i].Length instead of col
            {
                Console.Write(ar[i][j] + " ");
            }
            Console.WriteLine();
        }
    }
}

public class MainClass
{
    public static void Main(String[] args)
    {
        JaggedArray j = new JaggedArray();
        int a;

        Console.WriteLine("Enter the number of rows:");
        a = Convert.ToInt32(Console.ReadLine());

        j.arr(ref a);
        Console.ReadLine();
    }
}
