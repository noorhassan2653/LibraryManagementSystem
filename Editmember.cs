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
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace DBMS
{
    public partial class Editmember : Form
    {
        public Editmember()
        {
            InitializeComponent();
        }
        SqlConnection con = new SqlConnection(
             "Data Source=DESKTOP-FIK5SPH;Initial Catalog=LibraryManagement;Integrated Security=True"
         );
        private void button4_Click(object sender, EventArgs e)
        {

            con.Open();

            SqlCommand cmd = new SqlCommand("SELECT * FROM Members  WHERE MemberID=@id", con);
            cmd.Parameters.AddWithValue("@id", textBox6.Text);

            SqlDataReader dr = cmd.ExecuteReader();

            if (dr.Read())
            {
                textBox6.Text = dr["MemberID"].ToString();
                textBox1.Text = dr["Name"].ToString();
                textBox2.Text = dr["Phone"].ToString();
                textBox3.Text = dr["Email"].ToString();
                textBox4.Text = dr["Address"].ToString();
              

            }
            else
            {
                MessageBox.Show("Member not found!");
            }

            con.Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            con.Open();

            SqlCommand cmd = new SqlCommand(
                "UPDATE Members SET Name=@name, Phone=@phone, Email=@email, Address=@address WHERE MemberID=@id",
                con
            );

            cmd.Parameters.AddWithValue("@id", textBox6.Text);
            cmd.Parameters.AddWithValue("@name", textBox1.Text);
            cmd.Parameters.AddWithValue("@phone", textBox2.Text);
            cmd.Parameters.AddWithValue("@email", textBox3.Text);
            cmd.Parameters.AddWithValue("@address", textBox4.Text);
   

           


            int rows = cmd.ExecuteNonQuery();

            con.Close();

            if (rows > 0)
                MessageBox.Show("Member updated successfully!");
            else
                MessageBox.Show("Update failed!");
        }

        private void button2_Click(object sender, EventArgs e)
        {
            textBox1.Clear(); textBox3.Clear(); textBox4.Clear();
            textBox2.Clear();
            textBox6.Clear();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Memberdashboard m = new Memberdashboard();
            m.Show();
            this.Close();
        }
    }
}
