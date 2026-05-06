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
    public partial class Editbook : Form
    {
        public Editbook()
        {
            InitializeComponent();
        }
        SqlConnection con = new SqlConnection(
               "Data Source=DESKTOP-FIK5SPH;Initial Catalog=LibraryManagement;Integrated Security=True"
           );
        

        private void button4_Click(object sender, EventArgs e)
        {

            con.Open();

            SqlCommand cmd = new SqlCommand("SELECT * FROM Books WHERE BOOKID=@id", con);
            cmd.Parameters.AddWithValue("@id", textBox6.Text);

            SqlDataReader dr = cmd.ExecuteReader();

            if (dr.Read())
            {
                textBox6.Text = dr["BookID"].ToString();
                textBox1.Text = dr["Title"].ToString();
                textBox2.Text = dr["Author"].ToString();
                textBox3.Text = dr["Publisher"].ToString();
                textBox4.Text = dr["Year"].ToString();
                textBox5.Text = dr["Quantity"].ToString();
               
            }
            else
            {
                MessageBox.Show("Book not found!");
            }

            con.Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            con.Open();

            SqlCommand cmd = new SqlCommand(
                "UPDATE Books SET Title=@name, Publisher=@publisher, Year=@year, Quantity=@qty, Author=@author WHERE BookID=@id",
                con
            );

            cmd.Parameters.AddWithValue("@id", textBox6.Text);
            cmd.Parameters.AddWithValue("@name", textBox1.Text);
            cmd.Parameters.AddWithValue("@publisher", textBox3.Text);
            cmd.Parameters.AddWithValue("@year", textBox4.Text);
            cmd.Parameters.AddWithValue("@qty", textBox5.Text);
            cmd.Parameters.AddWithValue("@author", textBox2.Text);

            int rows = cmd.ExecuteNonQuery();

            con.Close();

            if (rows > 0)
                MessageBox.Show("Book updated successfully!");
            else
                MessageBox.Show("Update failed!");
        }

        private void button2_Click(object sender, EventArgs e)
        {
            textBox6.Clear();
            textBox1.Clear();
            textBox2.Clear();
            textBox3.Clear();
            textBox4.Clear();
            textBox5.Clear();
            
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Bookdashboard d = new Bookdashboard();
            d.Show();
            this.Close();
        }
    }
}
