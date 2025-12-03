using System;
using System.Collections;

	class collection
	{
		public static void Main(String [] args)
		{
				ArrayList al = new ArrayList();
				
				al.Add('k');
				al.Add('a');
				al.Add('f');
				al.Add('p');
				al.Add('m');
				
				Console.WriteLine( " Capacity of ArrayList before element " + al.Capacity  + "\n");
				
				if(al.Contains('o'))
				{
					Console.WriteLine("Already Exsits in Arraylist");
				}
				else
				{
					al.Add('o');
				}
				
				Console.Write("Valuesss:" + " ");
				
				foreach (object obj in al)
				{
					Console.Write("  " + obj + " ");
				}
				Console.WriteLine();
				
				al.TrimToSize();
				Console.WriteLine( " Capacity of ArrayList after element " + al.Capacity  + "\n" );
				
				al.Clear();
				
				Console.ReadKey();
				
		}
	}