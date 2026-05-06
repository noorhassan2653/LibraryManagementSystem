using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace DBMS
{
    public partial class Delete : Form
    {
        public Delete()
        {
            InitializeComponent();
        }
        SqlConnection conn = new SqlConnection(
           "Data Source =DESKTOP-FIK5SPH;Initial Catalog=LibraryManagement;Integrated Security=true");

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button4_Click(object sender, EventArgs e)
        {
            Bookdashboard c = new Bookdashboard();
            c.Show();
            this.Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            conn.Open();
            SqlCommand cmd = new SqlCommand("Select * from Books where BookID = @id", conn);
            cmd.Parameters.AddWithValue("@id", textBox1.Text);
            SqlDataReader dr = cmd.ExecuteReader();
            if (dr.Read())
            {

                textBox4.Text = dr["Title"].ToString();
                textBox2.Text = dr["Author"].ToString();
                textBox3.Text = dr["Publisher"].ToString();
            }
            else
            {
                MessageBox.Show("Unable to Delete");
            }
            conn.Close();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            conn.Open();
            SqlCommand s = new SqlCommand("Select count(*) from IssuedBooks where BookID=@id", conn);
            s.Parameters.AddWithValue("@id", textBox1.Text);
            int c = (int)s.ExecuteScalar();
            if (c > 0)
            {
                MessageBox.Show("Book is issued already..Not deleted");
            }


            else
            {
                SqlCommand v = new SqlCommand("Delete from IssuedBooks where BookID=@id", conn);
                v.Parameters.AddWithValue("@id", textBox1.Text);

                int rows = v.ExecuteNonQuery();
                MessageBox.Show(rows > 0 ? "Deleted successfully!" : "Book not found!");
            }


        }

        private void button3_Click(object sender, EventArgs e)
        {
            textBox1.Clear();
            textBox2.Clear();
            textBox3.Clear();
        }
    }
}
