using System;

	public class sett
	{
		private string nm;
		
		public string pr_nm 
		{
			set
			{
				nm = value;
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
			s.pr_nm = Console.ReadLine();;
			Console.WriteLine("Your name :" + s.pr_nm);
			
		}
	}