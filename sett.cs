using System;

	public class sett
	{
		private string nm;
		
		public string pr_nm(string a) 
		{
			set
			{
				a = nm;
			}
			get
			{
				return nm;
			}
		}
	}
	
	public class main
	{
		public static void Main(String[] args)
		{
			
			sett s = new sett();
			
			string a = Console.ReadLine();
			s.pr_nm(a);
			Console.WriteLine("Your name :" + s.pr_nm);
			
		}
	}