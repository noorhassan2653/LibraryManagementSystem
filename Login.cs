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
    public partial class Login : Form
    {
        public Login()
        {
            InitializeComponent();
        }
        private void button2_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(
    "Data Source=DESKTOP-FIK5SPH;Initial Catalog=LibraryManagement;Integrated Security=True");

           con.Open();

            string query = "SELECT COUNT(*) FROM Users WHERE Username=@u AND Password=@p";

            SqlCommand cmd = new SqlCommand(query, con);

            cmd.Parameters.AddWithValue("@u", txt.Text);
            cmd.Parameters.AddWithValue("@p", Password.Text);

            int count = (int)cmd.ExecuteScalar();

            if (count > 0)
            {
                MessageBox.Show("Login Successful");

                Admin d = new Admin();
                d.Show();

                this.Hide();
            }
            else
            {
                MessageBox.Show("Invalid Username or Password");
            }

            con.Close();
        }

       
    }
}
