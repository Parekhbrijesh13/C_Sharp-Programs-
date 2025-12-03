using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Library
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        SqlConnection con;
        private void Form1_Load(object sender, EventArgs e)
        {
            //this.BackColor = Color.FromArgb(90,71,0);

            con = new SqlConnection(@" Data Source=(LocalDB)\MSSQLLocalDB;
                       AttachDbFilename=D:\WIN_FORMS\Library\Database1.mdf;
                                                Integrated Security=True ");
        }

        private void button1_Click(object sender, EventArgs e)
        {
            con.Open();

            
            string query = ("INSERT INTO student values ( '" + textBox2.Text + "' , '" + comboBox1.Text + "' , '" + comboBox2.Text + "' , '" + comboBox3.Text + "' ) ");

            SqlCommand cmd = new SqlCommand(query,con);
            cmd.ExecuteNonQuery();

            con.Close();

            MessageBox.Show("Record Successfully Inserted......");
        }

        private void radioButton3_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            /*comboBox1.Items.Add("The Journey");
            comboBox1.Items.Add("The TRAVEl");
            comboBox1.Items.Add("The JOKES");
            comboBox1.Items.Add("The MOTIVATION");
            comboBox1.Items.Add("The FITNESS");*/
        }

        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {
            /*comboBox2.Items.Add("Journey");
            comboBox2.Items.Add("TRAVEl");
            comboBox2.Items.Add("JOKES");
            comboBox2.Items.Add("MOTIVATION");
            comboBox2.Items.Add("FITNESS");*/
        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {
            con.Open();

            string query1 = "Select *from student where Id = '"+ textBox3.Text +"' ";
            SqlCommand cmd = new SqlCommand(query1,con);
            cmd.ExecuteNonQuery();

            SqlDataReader rd = cmd.ExecuteReader();
            if(rd.HasRows)
            {
                DataTable dt = new DataTable();
                dt.Load(rd);
                dataGridView1.DataSource = dt;
            }

            con.Close();

        }
    }
}
