using System;

	public class array
	{
		public static void Main(string[] args)
		{
			Console.WriteLine("Enter a array element");
			int size = Convert.ToInt32(Console.ReadLine());
			
			int[] arr = new int[size];
			
			for(int i=0 ; i<arr.Length ; i++)
			{
				Console.WriteLine("Enter A value of arr:[{0}]:",i);
				arr[i] = Convert.ToInt32(Console.ReadLine());
			}	

			for(int i=0 ; i<arr.Length ; i++)
			{
				Console.WriteLine("value of arr:[{0}]:",i,arr[i]);
			}	
		}
	}