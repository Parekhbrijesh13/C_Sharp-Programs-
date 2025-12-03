using System;

namespace prog
{
    public class practical8
    {
        public static void Main(String[] args)
        {
            Console.WriteLine("Enter the number of strings:");
            int size = Convert.ToInt32(Console.ReadLine());

            string[] arr = new string[size]; 

            
            for (int i = 0; i < size; i++)
            {
                Console.Write("Enter string {0}: ", i + 1 );
                arr[i] = Console.ReadLine();
            }

            Console.WriteLine("\nEntered Strings:");
            foreach (string str in arr)
            {
                Console.WriteLine(str);
            }
        }
    }
}

	
