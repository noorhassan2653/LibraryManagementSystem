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
    public partial class IssueBookForm : Form
    {
        public IssueBookForm()
        {
            InitializeComponent();
        }
        

        private void button2_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(
     "Data Source=DESKTOP-FIK5SPH;Initial Catalog=LibraryManagement;Integrated Security=True");

            con.Open();

            SqlCommand cmd = new SqlCommand("IssueBook", con);

            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@BookID", cmbBooks.SelectedValue);

            cmd.Parameters.AddWithValue("@MemberID", cmbMembers.SelectedValue);

            cmd.Parameters.AddWithValue("@IssueDate", idate.Value);

            cmd.Parameters.AddWithValue("@DueDate", rdate.Value);

            cmd.ExecuteNonQuery();

            MessageBox.Show("Book Issued Successfully");

            con.Close();

        }
        private void LoadADDb()
        {
            SqlConnection con = new SqlConnection(
            "Data Source=DESKTOP-FIK5SPH;Initial Catalog=LibraryManagement;Integrated Security=True");

            con.Open();

            SqlDataAdapter da = new SqlDataAdapter(
            "SELECT BookID, Title FROM Books", con);

            DataTable dt = new DataTable();

            da.Fill(dt);

            cmbBooks.DataSource = dt;

            cmbBooks.DisplayMember = "Title";

            cmbBooks.ValueMember = "BookID";

            con.Close();
        }
        private void Loadmem()
        {
            SqlConnection con = new SqlConnection(
            "Data Source=DESKTOP-FIK5SPH;Initial Catalog=LibraryManagement;Integrated Security=True");

            con.Open();

            SqlDataAdapter da = new SqlDataAdapter(
            "SELECT MemberID, Name FROM Members", con);

            DataTable dt = new DataTable();

            da.Fill(dt);

            cmbMembers.DataSource = dt;

            cmbMembers.DisplayMember = "Name";

            cmbMembers.ValueMember = "MemberID";

            con.Close();
        }
        private void IssueBookForm_Load(object sender, EventArgs e)
        {
            LoadADDb();
            Loadmem();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Admin a = new Admin();
            a.Show();
            this.Close();
        }

        private void cmbBooks_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
