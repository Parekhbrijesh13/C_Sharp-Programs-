
// In This Program perpose was understand non static method and use object for every step.

using System;

	namespace prog
	{
		public class table
		{
			
			int id;
			string name,y;
			
			public void user(int a , string b)
			{
				id = a;
				name = b;
				
				Console.WriteLine("\nSTUDENT ID:"+id);
				Console.WriteLine("\nSTUDENT NAME:"+name);
			}
			
			public static void Main(String[] args)
			{
				
				table T = new table();
				
				do
				{
				
					Console.WriteLine("\nEnter a Student Id:");
					T.id = Convert.ToInt32(Console.ReadLine());
					
					Console.WriteLine("\nEnter a Student Name:");
					T.name = Console.ReadLine();
					
					T.user(T.id,T.name);
					
					Console.WriteLine("\n\nWant To Enter More:");
					T.y = Console.ReadLine();
					
				}while(T.y == "y");
			}
		}
	}