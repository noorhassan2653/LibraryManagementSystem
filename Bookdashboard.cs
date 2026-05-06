
using libb;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DBMS
{
    public partial class Bookdashboard : Form
    {
        public Bookdashboard()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            Addb a = new Addb();
            a.Show();
            this.Close();

        }

        private void button4_Click(object sender, EventArgs e)
        {
            
            Admin a=new Admin();
            a.Show();
            this.Close();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            ViewBook q=new ViewBook();
            q.Show();
            this.Close();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Editbook m = new Editbook();
            m.Show();
            this.Close();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Delete d=new Delete();
            d.Show();
            this.Close();
        }
    }
}
