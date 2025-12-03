using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
//using //System.Data;
using System.Data.SqlClient;

namespace DATABASE
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        SqlConnection con1;
        private void Form1_Load(object sender, EventArgs e)
        {
            con1 = new SqlConnection(@" Data Source=(LocalDB)\MSSQLLocalDB;
            AttachDbFilename=D:\WIN_FORMS\DATABASE\Database1.mdf;
            Integrated Security=True ");
        }

        private void button1_Click(object sender, EventArgs e)
        {
            con1.Open();

            SqlCommand cmd = new SqlCommand("insert into student1 values  " +
                "('" + textBox1.Text + "' , '" + textBox2.Text + "')", con1);

            /*SqlDataAdapter ad = new SqlDataAdapter("insert into student1 @NAME , @CITY values  " +
                "('" + textBox1.Text + "' , '" + textBox2.Text + "')", con1);

            DataSet ds = new DataSet(); 
            ad.Fill(ds);*/

            cmd.ExecuteNonQuery();
            con1.Close();

            MessageBox.Show("Record Insertwd");
        }

        private void button2_Click(object sender, EventArgs e)
        {
            con1.Open();

            SqlCommand cmd = new SqlCommand("UPDATE student1 SET NAME = '" + textBox1.Text + "' , CITY = '" + 
                textBox2.Text + "' where Id = '" + textBox3.Text + "'" ,con1);

            cmd.ExecuteNonQuery();
         
            con1.Close();

            MessageBox.Show("Record Updated");
        }

        private void button3_Click(object sender, EventArgs e)
        {
            con1.Open();

            SqlCommand cmd = new SqlCommand("DELETE FROM student1 where Id = '" + textBox3.Text + "'", con1);
            cmd.ExecuteNonQuery();

            con1.Close();

            MessageBox.Show("Record Deleted");
        }

        private void button4_Click(object sender, EventArgs e)
        {
            con1.Open();

            SqlCommand cmd = new SqlCommand("select *from student1", con1);

            SqlDataReader rdr = cmd.ExecuteReader();
            if (rdr.HasRows)
            {
                DataTable dt = new DataTable();
                dt.Load(rdr);
                dataGridView1.DataSource = dt;

                //MessageBox.Show("Data Found");
            }
            else
            {
                MessageBox.Show("Not found");
            }

            /*SqlDataAdapter ad = new SqlDataAdapter("SELECT *FROM student1 ", con1);
            DataSet ds = new DataSet();
            ad.Fill(ds);
            dataGridView1.DataSource.ds.Tables[0];*/

            con1.Close();

           

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            textBox1.Text = dataGridView1.SelectedRows[0].Cells[0].Value.ToString();
            textBox2.Text = dataGridView1.SelectedRows[0].Cells[1].Value.ToString();
            textBox3.Text = dataGridView1.SelectedRows[0].Cells[2].Value.ToString();
        }
    }
}


