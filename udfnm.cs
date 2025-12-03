using System;

	public class udfnm
	{
		int id;
		string nm;
		
		public void display()
		{
			Console.WriteLine("Student id Is:" + id);
			Console.WriteLine("Student Name Is:" + nm);
		}
		
		public static void Main(String[] args)
		{
			
			udfnm obj = new udfnm();
			//udfnm obj1 = new udfnm();
			
			obj.id = 11;
			obj.nm = "Brijesh";
			obj.display();
		
		}
	}