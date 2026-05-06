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

namespace DBMS
{
    public partial class Addb : Form
    {
        public Addb()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void Form2_Load(object sender, EventArgs e)
        {


        }

        private void button1_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(
"Data Source=DESKTOP-FIK5SPH;Initial Catalog=LibraryManagement;Integrated Security=True");

            con.Open();

            SqlCommand cmd = new SqlCommand("AddBook", con);

            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@Title", title.Text);
            cmd.Parameters.AddWithValue("@Author", author.Text);
            cmd.Parameters.AddWithValue("@Publisher", publisher.Text);
            cmd.Parameters.AddWithValue("@Year", int.Parse(year.Text));
            cmd.Parameters.AddWithValue("@Quantity", int.Parse(quantity.Text));

            cmd.ExecuteNonQuery();

            MessageBox.Show("Book Added Successfully");

            con.Close();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Admin a = new Admin();
            a.Show();
            this.Close();
        }
    }
}
