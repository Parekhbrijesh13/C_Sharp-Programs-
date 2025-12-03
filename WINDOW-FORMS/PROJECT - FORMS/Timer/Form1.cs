namespace Timer
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        int t1 = 0;
        int t2 = 0;
        int t3 = 0;
        private void timer1_Tick(object sender, EventArgs e)
        {
            label1.Text = t1++.ToString();
        }

        private void timer2_Tick(object sender, EventArgs e)
        {
            label2.Text = t2++.ToString();
            if (t2 > 60)
            {
                t2 = 0;
                timer1.Start();
            }
        }

        private void timer3_Tick(object sender, EventArgs e)
        {
            label3.Text = t3++.ToString();
            if (t3 > 1000)
            {
                t3 = 0;
                timer1.Start();
            }
        }
        private void button1_Click(object sender, EventArgs e)
        {
            timer1.Start();
            timer2.Start();
            timer3.Start();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            timer1.Stop();
            timer2.Stop();
            timer3.Stop();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            t1 = 0;
            t2 = 0;
            t3 = 0;
            timer1.Start();
            timer2.Start();
            timer3.Start();
        }

      
    }
}
