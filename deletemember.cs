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
    public partial class deletemember : Form
    {
        public deletemember()
        {
            InitializeComponent();
        }
        SqlConnection conn = new SqlConnection(
          "Data Source =DESKTOP-FIK5SPH;Initial Catalog=LibraryManagement;Integrated Security=true");

        private void button1_Click(object sender, EventArgs e)
        {
            conn.Open();
            SqlCommand cmd = new SqlCommand("Select * from Members where MemberID = @id", conn);
            cmd.Parameters.AddWithValue("@id", textBox1.Text);
            SqlDataReader dr = cmd.ExecuteReader();
            if (dr.Read())
            {

                textBox4.Text = dr["Name"].ToString();
                
                textBox2.Text = dr["Phone"].ToString();
                textBox3.Text = dr["Email"].ToString();
            }
            else
            {
                MessageBox.Show("Unable to Delete");
            }
            conn.Close();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            conn.Open();

            SqlCommand cmd = new SqlCommand(
                "DELETE FROM Members WHERE MemberID=@id", conn);

            cmd.Parameters.AddWithValue("@id", textBox1.Text);

            int c = cmd.ExecuteNonQuery();

            if (c > 0)
            {
                MessageBox.Show("Member deleted successfully");
            }
            else
            {
                MessageBox.Show("Member not found");
            }

            conn.Close();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            Memberdashboard d = new Memberdashboard();
            d.Show();
            this.Close();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            textBox2.Clear();
            textBox4.Clear();
            textBox3.Clear();

        }
    }
}
