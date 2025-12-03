using System;

	public class overload
	{
		int id,mrk;
		char grd;
		string nm;
		
		public void fun(int x , string name)
		{
			id = x;
			nm = name;
			
			Console.WriteLine("ID IS :"+id);
			Console.WriteLine("NAME IS :"+nm);
			
		}
		public void fun(int mark , char grade)
		{
			mrk = mark;
			grd = grade;
			
			Console.WriteLine("MARK IS :"+mrk);
			Console.WriteLine("GRADE IS :"+grade);
		}
	}
	
	public class method
	{
		public static void Main(String[] args)
		{
			overload o = new overload();
			o.fun(101,"BRIJESH");
			o.fun(88,'A');
		}
	}