namespace REGISTRATION
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            comboBox1.Items.Add("GUJARAT");
            comboBox1.Items.Add("MAHARASHTRA");
            comboBox1.Items.Add("RAJASTHAN");
            comboBox1.Items.Add("UTTARPRADESH");
        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {

            label8.Text = textBox1.Text;
            label9.Text = textBox2.Text;
            label10.Text = textBox3.Text;

            if (radioButton1.Checked)
            {
                label11.Text = radioButton1.Text;
            }
            else
            {
                label11.Text = radioButton2.Text;
            }
            
        }
    }
}