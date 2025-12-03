// Static

using System;

	public class swastik
	{
		public static void Main(String [] args)
		{
			
			Console.WriteLine("Enter a number of row:");
			int row = Convert.ToInt32(Console.ReadLine());
			
			if(row %2 == 0)
			{
				row++;
				Console.WriteLine("Swastik Row Is:"+row);
				Console.WriteLine("Convert In Even Number");
			}
			else
			{
				Console.WriteLine("Swastik Row Is:"+row);
			}
			
			Console.WriteLine();
			Console.WriteLine();
			
				for (int i = 1; i <= row; i++)
				{
					for (int j = 1; j <= row; j++)
					{
						if( j==5 || i==5 || j==6&&i==1 || j==7&&i==1 || j==8&&i==1 || j==9&&i==1 || 
						i==9&&j==1 || i==9&&j==2 || i==9&&j==3 || i==9&&j==4 || i==1&&j==1 || 
						i==2&&j==1 || i==3&&j==1 || i==4&&j==1 || i==6&&j==9 || i==7&&j==9 ||
						i==8&&j==9 || i==9&&j==9)
						{
							Console.Write(" *");
						}
						else
						{
							Console.Write("  ");
						}
						
					}
					Console.WriteLine();
				}
		}
	}