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

namespace libb
{
    public partial class ReportsForm : Form
    {
        public ReportsForm()
        {
            InitializeComponent();
        }
        SqlConnection con = new SqlConnection(
"Data Source=DESKTOP-FIK5SPH;Initial Catalog=LibraryManagement;Integrated Security=True");
        private void button1_Click(object sender, EventArgs e)
        {
        
            con.Open();

            SqlDataAdapter da = new SqlDataAdapter("Select * from Books"
, con);
            DataTable dt = new DataTable();
            da.Fill(dt);

            dataGridView1.DataSource = dt;

            con.Close();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            con.Open();

            SqlDataAdapter da = new SqlDataAdapter(
            "SELECT I.IssueID, I.BookID, B.Title, I.IssueDate " +
            "FROM IssuedBooks I " +
            "JOIN Books B ON I.BookID = B.BookID " +
            "WHERE I.Status = 'Issued' OR I.ReturnDate IS NULL", con);

            DataTable dt = new DataTable();
            da.Fill(dt);

            dataGridView1.DataSource = dt;

            con.Close();
        }

       
            private void btnReturnedBooks_Click(object sender, EventArgs e)
        {
           
        }

        private void button3_Click(object sender, EventArgs e)
        {
            con.Open();

            SqlDataAdapter da = new SqlDataAdapter(
            "SELECT I.IssueID, I.BookID, B.Title, I.ReturnDate " +
            "FROM IssuedBooks I " +
            "JOIN Books B ON I.BookID = B.BookID " +
            "WHERE I.Status = 'Returned'", con);

            DataTable dt = new DataTable();
            da.Fill(dt);

            dataGridView1.DataSource = dt;

            con.Close();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            Admin q = new Admin();
            q.Show();
            this.Close();

        }
    }
    }
    
    
 
