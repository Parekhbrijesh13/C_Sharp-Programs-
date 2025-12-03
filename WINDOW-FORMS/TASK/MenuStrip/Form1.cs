namespace MenuStrip
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            this.BackColor = Color.AliceBlue;
        }

        private void oPENToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show("File Opened.");
        }

        private void toolStripButton1_Click(object sender, EventArgs e)
        {

        }

        private void toolStripComboBox1_Click(object sender, EventArgs e)
        {
            toolStripComboBox1.Items.Add("OPEN");
        }
    }
}
