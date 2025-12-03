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

namespace LOGIN_REG
{
    public partial class registration : Form
    {
        public registration()
        {
            InitializeComponent();
        }
        SqlConnection con;
        private void button1_Click(object sender, EventArgs e)
        {
            con.Open();

            string genderv = "";
            if(radioButton1.Checked)
            {
                genderv = radioButton1.Text;
            }
            else
            {
                genderv = radioButton2.Text;
            }

            string query = "insert into register (username, password, gender, city) values" +
                "('" + textBox1.Text + "','" + textBox2.Text + "', '"+ genderv +"' ,'"+ comboBox1.Text +"'  )";

            SqlCommand cmd = new SqlCommand(query, con);

            cmd.ExecuteNonQuery();

            con.Close();

            MessageBox.Show("Successfully signup..");
        }

        private void registration_Load(object sender, EventArgs e)
        {
            con = new SqlConnection(@" Data Source=(LocalDB)\MSSQLLocalDB;
                        AttachDbFilename=D:\WIN_FORMS\LOGIN_REG\Database1.mdf;
                        Integrated Security=True ");
        }
    }
}
