using System;

public class number
{
	public static void Main()
	{
		int i;
		Console.Write("1 To 10 Using For loop\n");
		for(i=1; i<=10; i++)
		{
			Console.Write("\n"+i);
		}
		Console.Write("\n10 To 1 Using while loop\n");
		while(i>1)
		{
			i--;
			Console.Write("\n"+i);
		}
	}
}