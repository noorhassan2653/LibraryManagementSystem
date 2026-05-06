using System;
using System.Windows.Forms;

namespace Librarymanagemnt
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }


        private void button3_Click(object sender, EventArgs e)
        {
           Register r=new Register();
            r.Show();
         
        }

        private void Login_Click(object sender, EventArgs e)
        {
            Admin a = new Admin();
            a.Show();
       
            
        }
    }
}
