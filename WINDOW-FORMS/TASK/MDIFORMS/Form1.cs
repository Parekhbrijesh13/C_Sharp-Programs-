namespace MDIFORMS
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            this.BackColor = Color.FromArgb(255, 200, 178);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Form2 b = new Form2();
            this.Hide();
            b.Show();
        }
    }
}
