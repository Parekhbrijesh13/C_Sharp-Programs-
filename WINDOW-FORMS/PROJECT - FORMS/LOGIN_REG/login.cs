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
    public partial class login : Form
    {
        public login()
        {
            InitializeComponent();
        }
        SqlConnection conn;
        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            /* con.Open();

             string query = "insert into login (Username, Password) values('"+textBox1.Text+"','"+textBox2.Text+"')";

             SqlCommand cmd = new SqlCommand(query,con);

             cmd.ExecuteNonQuery();

             con.Close();

             MessageBox.Show("");

             registration rs = new registration();

             string usern= textBox1.Text;
             string pass= textBox2.Text;

             con.Open();

             string user = "select Password from register WHERE Username = '"+usern+"' "; 
             SqlCommand cmd = new SqlCommand(user,con);*/


            string username = textBox1.Text.Trim();
            string password = textBox2.Text.Trim();

                conn.Open();
                string query = "SELECT COUNT(*) FROM Register WHERE Username=@Username AND Password=@Password";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Username", username);
                    cmd.Parameters.AddWithValue("@Password", password);

                    int count = (int)cmd.ExecuteScalar();

                    if (count > 0)
                    {
                        MessageBox.Show("Login successful!");
                        this.Hide();
                        //new login().Show(); // or any dashboard form
                    }
                    else
                    {
                        MessageBox.Show("User not found. Redirecting to Sign Up...");
                        this.Hide();
                        new registration().Show(); // Open registration form
                    }
                }
            }

        

        private void Form1_Load(object sender, EventArgs e)
        {
            conn = new SqlConnection(@" Data Source=(LocalDB)\MSSQLLocalDB;
                        AttachDbFilename=D:\WIN_FORMS\LOGIN_REG\Database1.mdf;
                        Integrated Security=True ");
        }
    }
}
