using System;

	class basec
	{
	
		public static void display()
		{
			Console.WriteLine("Static Fun Call");
		}
		public void abc()
		{
			Console.WriteLine("Normal Fun Call");
			display();
		}
	}
	
	class derived : basec
	{
		public int x;
		
		public void fun()
		{
			Console.WriteLine("Derived class Fun Call");
		}
	}
	
	class demo
	{
		public static void Main(String[] args)
		{
			derived pb = new derived();
			pb.abc();
			pb.fun();
			Console.Write("Enter value of X:");
			pb.x = Convert.ToInt32(Console.ReadLine());
			Console.WriteLine("Value of X is :"+pb.x);
		}
	}