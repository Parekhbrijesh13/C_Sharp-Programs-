using System;

	namespace demo
	{
		public delegate void sin_del(int a , int b);
		
		public class cls_del
		{
			public void sum (int a , int b)
			{
				Console.WriteLine("Sum of {0} + {1} = {2} " , a , b , (a+b) );
			}
		}
		
		public class main
		{
			public static void Main(String [] args)
			{
				cls_del cls_obj = new cls_del();
				sin_del sin_obj = new sin_del(cls_obj.sum);
				
				sin_obj(10,20);
				
				Console.ReadLine();
			}
		}
	}