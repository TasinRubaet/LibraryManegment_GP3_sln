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
    public partial class Librarian_login : Form
    {
        public Librarian_login()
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
        public void validation_reset() { 
            lbl_pass_err.Visible = false;
            lbl_uname_err.Visible=false;
        }

        public void val(string un, string pas)
        {
         
            if (un == "")
            {
                lbl_uname_err.Visible=true;
            }
            if(pas == "")
            {
                lbl_pass_err.Visible=true;
            }
        }

        private void btn_login_Click(object sender, EventArgs e)
        {
            validation_reset();
            val(txt_uname.Text, txt_pass.Text);
            if(txt_uname.Text =="admin" &&  txt_pass.Text == "1234")
            {
                MessageBox.Show("Login successful");
                this.Hide();
                Librarian_Dashboard ld= new Librarian_Dashboard();
                ld.Show();
            }
            else
            {
                MessageBox.Show("Try again!!!");
            }
            
        }
    }
}
