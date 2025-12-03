using System;

	namespace demo
	{
		public class construct
		{
			int a , b , sum ;

			public construct(int x , int y)
			{
				a=x;
				b=y;
			}
			
			public void sumf()
			{
				sum = a + b;
			}
			
			public static void Main(String[] args)
			{
				construct obj = new construct(22,6);
				obj.sumf();
				Console.WriteLine("Sum of {0}+{1}:{2}",obj.a,obj.b,obj.sum);
				Console.ReadLine();
			}
		}
	}