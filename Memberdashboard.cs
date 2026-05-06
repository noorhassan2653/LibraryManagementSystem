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
    public partial class Memberdashboard : Form
    {
        public Memberdashboard()
        {
            InitializeComponent();
        }

        private void Form8_Load(object sender, EventArgs e)
        {
           
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Form9 r=new Form9();
            r.Show();
            this.Close();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            Form12 f = new Form12();
            f.Show();
            this.Close();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Editmember p=new Editmember();
            p.Show();
            this.Close();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            deletemember d = new deletemember();
            d.Show();
            this.Close();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            Admin a = new Admin();
            a.Show();
            this.Close();

        }
    }
}
