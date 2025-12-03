using System;
namespace demo
{
	public class fibon
	{
		public static void Main()
		{
			Console.Write("Fibonacci series:");
			
			int a=0;
			int b=1;
			int c;
			
			int user = int.Parse(Console.ReadLine());
			
			Console.Write("\n\n"+a);
			Console.Write("\t"+b);
			
			//int user = int.Parse(Console.ReadLine());
			
			for(int i=2 ; i<=user ; i++)
			{
				c=a+b;
					Console.Write("\t"+c);
				a=b;
				b=c;
			}
		}
	}
}