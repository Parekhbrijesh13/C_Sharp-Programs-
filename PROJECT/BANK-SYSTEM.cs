using System;
namespace pro
{

	public class bank
	{
		private decimal balance;
		
		public void deposite(decimal amount)
		{
			if(amount > 0){
				balance += amount;
			
				Console.WriteLine("\tDeposite Amount Successfull:"+amount);
				Console.WriteLine("\n\tNew Balance:"+balance);
			}
			else{
				Console.WriteLine("\nAmount must be in Positive:");
			}
		}
		
		public void Withdraw(decimal amount)
		{
			if(amount > 0 && amount <= balance){
				balance -= amount;
				
				Console.WriteLine("\nWithdraw Amount Successfull:"+amount);
				Console.WriteLine("\nNew Balance:"+balance);
			}
			
			else if(balance < 0){
				Console.WriteLine("\nInsufficient balance");
			}
			
			else{
				Console.WriteLine("\nAmount must be in Positive:");
			}
		}
		
		public void showbalance()
		{
			Console.WriteLine("\nYour Current Balance:"+balance);
		}
		
	}
	
	public class program
	{
		public static void Main(String[] args)
		{
			bank acc = new bank();
			string usery; // a variable for continue or not.
			
				Console.WriteLine("\n1. Deposite");
				Console.WriteLine("2. Withdraw");
				Console.WriteLine("3. Showbalance");
				Console.WriteLine("4. Exit\n");
			
			do
			{
				Console.WriteLine("Enter Your Choice:");
				int choice = Convert.ToInt32(Console.ReadLine());
			
				switch(choice)
				{
					case 1:
						Console.WriteLine("Enter Deposite Amount:\n");
						int depositeamnt = Convert.ToInt32(Console.ReadLine());
						acc.deposite(depositeamnt);
						break;
						
					case 2:
						Console.WriteLine("Enter Withdraw Amount:\n");
						int withdrawamnt = Convert.ToInt32(Console.ReadLine());
						acc.Withdraw(withdrawamnt);
						break;

					case 3:
						acc.showbalance();
						break;

					case 4:
						Console.WriteLine("Exiting.....Thankk Yoouuuu.\n");
						break;

					default:
						Console.WriteLine("Sorryy, Invalid Choice! Try Again..\n");
						break;
				}
				
				Console.WriteLine("Do You Want To Continue (yes / no):\n");
				usery = Console.ReadLine();
				
			}while( usery == "yes" );
		}
	}
}	