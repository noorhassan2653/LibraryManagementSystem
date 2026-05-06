using libb;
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
using System.Xml.Linq;

namespace DBMS
{
    public partial class Form9 : Form
    {
        public Form9()
        {
            InitializeComponent();
        }

        private void Form9_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(
   "Data Source=DESKTOP-FIK5SPH;Initial Catalog=LibraryManagement;Integrated Security=True");

            con.Open();

            SqlCommand cmd = new SqlCommand("AddMember", con);

            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@Name", textBox2.Text);
            cmd.Parameters.AddWithValue("@Email", textBox3.Text);
            cmd.Parameters.AddWithValue("@Phone", textBox4.Text);
            cmd.Parameters.AddWithValue("@Address", textBox5.Text);

            cmd.ExecuteNonQuery();

            MessageBox.Show("Member Added");

            con.Close();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            textBox1.Clear();
            textBox2.Clear();
            textBox3.Clear();
            textBox4.Clear();
         textBox5.Clear();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Memberdashboard a=new Memberdashboard();
            a.Show();
            this.Close();
        }
    }
}
