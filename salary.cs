using System;

namespace collect
{
    public class Salary
    {
        public void GrossSal(ref int bsal, out int TA, out int DA, out int HRA, 
														out double PF, out double GSAL)
        {
            Console.WriteLine("Your Basic Salary Is: " + bsal);

            if (bsal >= 35000 && bsal <= 45000)
            {
                TA = (bsal * 5 / 100);
                DA = (bsal * 5 / 100);
                HRA = (bsal * 15 / 100);
                PF = (bsal * 8.5 / 100);
                GSAL = bsal + TA + DA + HRA - PF;
            }
            else if (bsal < 35000)
            {
                TA = (bsal * 9 / 100);
                DA = (bsal * 12 / 100);
                HRA = (bsal * 20 / 100);
                PF = (bsal * 8.5 / 100);
                GSAL = bsal + TA + DA + HRA - PF;
            }
            else
            {
                Console.WriteLine("Enter Valid Salary..");
                TA = DA = HRA = 0;
                PF = GSAL = 0;
            }
        }
    }

    public class Program
    {
        public static void Main(string[] args)
        {
            int TA, DA, HRA;
            double PF, GSAL;

            Salary s1 = new Salary();

            Console.WriteLine("Enter Basic Salary:");
            int bsal = Convert.ToInt32(Console.ReadLine());

            s1.GrossSal(ref bsal, out TA, out DA, out HRA, out PF, out GSAL);

            if (GSAL > 0)
            {
                Console.WriteLine("Employee Gross Salary Is: " + GSAL);
            }
        }
    }
}
