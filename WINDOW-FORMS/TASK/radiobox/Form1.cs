using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace radiobox
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if ( (radioButton1.Checked || radioButton2.Checked ||
                radioButton3.Checked) && (radioButton4.Checked || radioButton5.Checked))
            {

                if (radioButton1.Checked || radioButton2.Checked || radioButton3.Checked)
                {
                    MessageBox.Show("cources submit");
                }
                else if (radioButton4.Checked || radioButton5.Checked)
                {
                    MessageBox.Show("Gender submit");
                }
                else
                {
                    MessageBox.Show("error");
                }
                  

                MessageBox.Show("both Values is submitted");
            }
            else
            {
                MessageBox.Show("must be selecte both values");
                base.Close();
            }

            /*if (radioButton1.Checked)
            {
                MessageBox.Show("cources submit");
            }
            else if (radioButton2.Checked)
            {
                MessageBox.Show("cources submit");
            }
            else
            {
                MessageBox.Show("cources submit");
            }

            if (radioButton4.Checked)
            {
                MessageBox.Show("Gender submit");
            }
            else if (radioButton5.Checked)
            {
                MessageBox.Show("Gender submit");
            }*/


        }
    }
}
