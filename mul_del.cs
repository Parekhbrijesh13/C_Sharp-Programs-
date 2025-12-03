using System;

	namespace demo
	{
		public delegate void mul_del(int a , int b);
		
		public class cls_mul
		{
			
			public void sum (int a , int b)
			{
				Console.WriteLine("Sum of {0} + {1} = {2} " , a , b , (a+b) );
			}
			
			public void sub (int a , int b)
			{
				Console.WriteLine("Sum of {0} - {1} = {2} " , a , b , (a-b) );
			}
			
			public void mul (int a , int b)
			{
				Console.WriteLine("Sum of {0} * {1} = {2} " , a , b , (a*b) );
			}
			
		}
		
		public class main
		{
			
			public static void Main(String [] args)
			{
				
				cls_mul cls_obj = new cls_mul();
				mul_del mul_obj = new mul_del(cls_obj.sum);
				
				mul_obj += cls_obj.sub;
				mul_obj += cls_obj.mul;
				
				mul_obj(10,20);
				
				Console.ReadLine();

			}
		}
	}