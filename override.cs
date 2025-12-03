using System;

	class parent
	{
		
		public void fun()
		{
			Console.WriteLine("Parent class called");	
		}
	}
	
	class child : parent
	{
		public void fun()
		{
			Console.WriteLine("Child class called");	
		}
	}
	
	public class method
	{
		public static void Main(String[] args)
		{
			child o = new child();
			o.fun();
		}
	}