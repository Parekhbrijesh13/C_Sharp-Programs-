// STUDENT MANAGEMENT SYSTEM...

	using System;
	using System.Collections.Generic;
	
	public class student
	{
		public int id;
		public string name;
		public int age;
		

		public void display()
		{			
			Console.WriteLine(" "+ id + "\t" + name + "\t" + age);
		}
	}
	
	public class mainn
	{
		static List<student> stl = new List<student>();
		
		public static void Main(String[] args)
		{	
			
			Console.WriteLine("1. Add New Student.");
			Console.WriteLine("2. Display All Student.");
			Console.WriteLine("3. Search Student By ID.");
			Console.WriteLine("4. Delete Student By ID.");
			Console.WriteLine("5. Update Student Information.");
			Console.WriteLine("6. Exiting.\n\n");
			
			string repeat;
			do{
					
				Console.WriteLine("You Can Peak One At a Time:\n");
				int choice = Convert.ToInt32(Console.ReadLine());
				
				switch(choice)
				{
						case 1:
						Addstudent();
						break;
						
						case 2:
						Viewstudent();
						break;
						
						case 3:
						Searchstudent();
						break;
						
						case 4:
						Deletestudent();
						break;
						
						case 5:
						Updatestudent();
						break;
						
						case 6:
						Console.WriteLine("\nThank Yoouuu - You're Exiting Now!");
						break;
						
						default:
						Console.WriteLine("\nSomething Went Wrong! - Please Choose Coorect Option..");
						break;
				}
				
				Console.WriteLine("\nPlease Respond - Do You Want To Continue!");
				Console.WriteLine("Simplyy Enter Either, Yes or No:");
				repeat = Console.ReadLine();
				
			} while(repeat == "Yes");
		}
		
		static void Addstudent()
		{
			
			student st = new student();
			
			Console.WriteLine("\nEnter Student Id:");
			st.id = Convert.ToInt32(Console.ReadLine());
			
			Console.WriteLine("\nEnter Student Name:");
			st.name = Console.ReadLine();
			
			Console.WriteLine("\nEnter Student Age:");
			st.age = Convert.ToInt32(Console.ReadLine());
			
			stl.Add(st);
			
			Console.WriteLine("\nStudent Added Successfulyy..");
			
		}
		
		static void Viewstudent()
		{
			//student st = new student();
			
			if(stl.Count == 0)
			{
				Console.WriteLine("\nList Is Empty!");
			}
			else
			{
				Console.WriteLine("\n ID \t NAME \t AGE ");
				foreach(student st in stl)
				{
					st.display();
				}
			}
		}
		
		static void Searchstudent()
		{
			//student st = new student();
			
			Console.WriteLine("\nEnter Id For Search  Student:");
			int idchoice = Convert.ToInt32(Console.ReadLine());
			
				foreach(student st in stl)
				{
					if(st.id == idchoice)
					{
						Console.WriteLine("\nStudent Id is:" + st.id);
						Console.WriteLine("Student Name is:" + st.name);
						Console.WriteLine("Student Age is:" + st.age);
						break;
					}
					else
					{
						Console.WriteLine("\nPlease Enter a valid ID number!!");
					}
				}
		}
		
		static void Deletestudent()
		{
			Console.WriteLine("\nEnter Id For Delete Student:");
			int idchoice2 = Convert.ToInt32(Console.ReadLine());
			
			student toRemove = null;
			
			foreach(student st in stl)
			{
				if(st.id == idchoice2)
				{
					toRemove = st; 
					break;
				}
			}
			if(toRemove != null)
			{
				stl.Remove(toRemove);
				Console.WriteLine("Data Removed Successfulyy!");
				Viewstudent();
			}
			else
			{
				Console.WriteLine("Please Enter Valid Id.");
			}
			
		}
		static void Updatestudent()
		{
			Console.WriteLine("\nEnter Id For Update Student:");
			int idchoice1 = Convert.ToInt32(Console.ReadLine());
			
				foreach(student st in stl)
				{
					if(st.id == idchoice1)
					{
						Console.WriteLine("\nPlease Enter a New Name For id:"+st.id);
						st.name = Console.ReadLine();
						
						Console.WriteLine("\nPlease Enter a New Age For id:"+st.id);
						st.age = Convert.ToInt32(Console.ReadLine());
						
						Viewstudent();
						break;
					}
					else
					{
						Console.WriteLine("\nSorry could not Update your data!");
						Console.WriteLine("\nPlease enter a valid Id number:");
					}
				}
				
				Console.WriteLine("Data Updated Successfulyy!");
		}
	}