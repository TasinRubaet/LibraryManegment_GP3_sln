using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LibraryManegment_GP3
{
    public partial class Admin_login : Form
    {
        public Admin_login()
        {
            InitializeComponent();
        }

        private void txt_uname_MouseEnter(object sender, EventArgs e)
        {
            
        }

        private void txt_uname_MouseClick(object sender, MouseEventArgs e)
        {
            txt_uname.Text = "";
        }

        private void txt_pass_MouseClick(object sender, MouseEventArgs e)
        {
            txt_pass.Text = "";
            txt_pass.PasswordChar = '*';
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void btn_back_Click(object sender, EventArgs e)
        {
            this.Hide();
            frm_Login lg= new frm_Login();
            lg.Show();
        }
    }
}
