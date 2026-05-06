using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace libb
{
    public partial class ReturnBookForm : Form
    {
        public ReturnBookForm()
        {
            InitializeComponent();
        }

        SqlConnection con = new SqlConnection(
        @"Data Source=DESKTOP-FIK5SPH;
          Initial Catalog=LibraryManagement;
          Integrated Security=True");

        private void LoadADDb()
        {
            try
            {
                con.Open();

                
                SqlDataAdapter da = new SqlDataAdapter(
                "SELECT IssueID FROM IssuedBooks WHERE Status='Issued'",
                con);

                DataTable dt = new DataTable();
                da.Fill(dt);

                comb.DataSource = dt;
                comb.DisplayMember = "IssueID";
                comb.ValueMember = "IssueID";

                comb.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                con.Close();
            }
        }

    
        private void ReturnBookForm_Load(object sender, EventArgs e)
        {
            LoadADDb();
        }


        private void comb_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if (comb.SelectedIndex == -1)
                    return;

                int issueID = Convert.ToInt32(comb.Text);

                con.Open();

                SqlCommand cmd = new SqlCommand(
                "SELECT IssueDate FROM IssuedBooks WHERE IssueID=@IssueID",
                con);

                cmd.Parameters.AddWithValue("@IssueID", issueID);

                object result = cmd.ExecuteScalar();

                if (result != null)
                {
                    DateTime issueDate = Convert.ToDateTime(result);

                    textBox1.Text = issueDate.ToShortDateString();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                con.Close();
            }
        }

   
        private void button2_Click(object sender, EventArgs e)
        {
            try
            {
                if (comb.SelectedIndex == -1)
                {
                    MessageBox.Show("Select Issue ID");
                    return;
                }

                int issueID = Convert.ToInt32(comb.Text);

                con.Open();

                SqlCommand cmd = new SqlCommand(
                "SELECT IssueDate FROM IssuedBooks WHERE IssueID=@IssueID",
                con);

                cmd.Parameters.AddWithValue("@IssueID", issueID);

                object result = cmd.ExecuteScalar();

                if (result == null)
                {
                    MessageBox.Show("Issue Date Not Found");
                    return;
                }

                DateTime issueDate = Convert.ToDateTime(result);

                DateTime dueDate = issueDate.AddDays(7);

                SqlCommand fineCmd = new SqlCommand(
                "SELECT dbo.CalculateFine(@DueDate,@ReturnDate)",
                con);

                fineCmd.Parameters.AddWithValue("@DueDate", dueDate);

                fineCmd.Parameters.AddWithValue("@ReturnDate",
                date.Value.Date);

                object fineResult = fineCmd.ExecuteScalar();

                int fine = 0;

                if (fineResult != null)
                {
                    fine = Convert.ToInt32(fineResult);
                }

                // Extra fines
                if (checkBox2.Checked)
                    fine += 100;

                if (checkBox3.Checked)
                    fine += 500;

                textBox2.Text = fine.ToString();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                con.Close();
            }
        }

        // ================= RETURN BOOK =================
        private void button3_Click(object sender, EventArgs e)
        {
            try
            {
                if (comb.SelectedIndex == -1)
                {
                    MessageBox.Show("Select Issue ID");
                    return;
                }

                int issueID = Convert.ToInt32(comb.Text);

                con.Open();

               
                SqlCommand cmd = new SqlCommand(
                "ReturnBook",
                con);

                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@IssueID", issueID);

                cmd.Parameters.AddWithValue("@ReturnDate",
                date.Value.Date);

                cmd.ExecuteNonQuery();

                MessageBox.Show("Book Returned Successfully");

              
                LoadADDb();

              
                textBox1.Clear();
                textBox2.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                con.Close();
            }
        }

       
        private void button1_Click(object sender, EventArgs e)
        {
            Admin a = new Admin();
            a.Show();
            this.Close();
        }
    }
}