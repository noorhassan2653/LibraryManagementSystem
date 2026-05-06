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
    public partial class Form12 : Form
    {
        public Form12()
        {
            InitializeComponent();
        }

        private void Form12_Load(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(
@"Data Source=DESKTOP-FIK5SPH;
    Initial Catalog=LibraryManagement;
    Integrated Security=True");

            con.Open();

            SqlDataAdapter da = new SqlDataAdapter(
            "SELECT * FROM Members WHERE MemberID=@id", con);

            da.SelectCommand.Parameters.AddWithValue(
            "@id", textBox1.Text);

            DataTable dt = new DataTable();

            da.Fill(dt);

            dataGridView1.DataSource = dt;

            con.Close();

        }
        private void LoadMember()
        {
            SqlConnection con = new SqlConnection(
            @"Data Source=DESKTOP-FIK5SPH;
    Initial Catalog=LibraryManagement;
    Integrated Security=True");

            con.Open();

            SqlDataAdapter da = new SqlDataAdapter(
            "SELECT * FROM Members", con);

            DataTable dt = new DataTable();

            da.Fill(dt);

            dataGridView1.DataSource = dt;

            con.Close();
        }
        

        private void button1_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(
@"Data Source=DESKTOP-FIK5SPH;
    Initial Catalog=LibraryManagement;
    Integrated Security=True");

            con.Open();

            SqlDataAdapter da = new SqlDataAdapter(
            "SELECT * FROM Members WHERE MemberID=@id", con);

            da.SelectCommand.Parameters.AddWithValue(
            "@id", textBox1.Text);

            DataTable dt = new DataTable();

            da.Fill(dt);

            dataGridView1.DataSource = dt;

            con.Close();

        }

        private void button2_Click(object sender, EventArgs e)
        {
            LoadMember();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Memberdashboard m = new Memberdashboard();
            m.Show();
            this.Close();
        }
    }
}
