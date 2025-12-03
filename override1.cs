using System;

	class basec
	{
		public virtual void fun()
		{
			Console.WriteLine("Fun1");
		}
	}
	class child : basec
	{
		public override void fun()
		{
			Console.WriteLine("Fun2");
		}
	}
	class subchild : basec
	{
		public override void fun()
		{
			Console.WriteLine("Fun3");
		}
	}
	
	public class pro
	{
		public static void Main(String [] args)
		{
			child c1 = new child();
			subchild s1 = new subchild();
			
			c1.fun();
			s1.fun();
		}
	}