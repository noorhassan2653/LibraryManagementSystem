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
    public partial class ViewBook : Form
    {
        public ViewBook()
        {
            InitializeComponent();
        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        

        public void button1_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(
@"Data Source=DESKTOP-FIK5SPH;
    Initial Catalog=LibraryManagement;
    Integrated Security=True");

            con.Open();

            SqlDataAdapter da = new SqlDataAdapter(
            "SELECT * FROM Books WHERE BookID=@id", con);

            da.SelectCommand.Parameters.AddWithValue(
            "@id", textBox1.Text);

            DataTable dt = new DataTable();

            da.Fill(dt);

            dataGridView1.DataSource = dt;

            con.Close();

        }
        private void LoadBooks()
        {
            SqlConnection con = new SqlConnection(
            @"Data Source=DESKTOP-FIK5SPH;
    Initial Catalog=LibraryManagement;
    Integrated Security=True");

            con.Open();

            SqlDataAdapter da = new SqlDataAdapter(
            "SELECT * FROM Books", con);

            DataTable dt = new DataTable();

            da.Fill(dt);

            dataGridView1.DataSource = dt;

            con.Close();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            LoadBooks();
        }

        private void button3_Click(object sender, EventArgs e)
        {
          Bookdashboard d=new Bookdashboard();
            d.Show();
            this.Close();

        }
    }
}
