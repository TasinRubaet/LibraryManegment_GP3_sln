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
    public partial class Assistant_Login : Form
    {
        public Assistant_Login()
        {
            InitializeComponent();
        }

        public void validation_reset()
        {
            lbl_pass_err.Visible = false;
            lbl_uname_err.Visible = false;
        }

        public void val(string un, string pas)
        {

            if (un == "")
            {
                lbl_uname_err.Visible = true;
            }
            if (pas == "")
            {
                lbl_pass_err.Visible = true;
            }
        }
        public bool valid(string un, string pas)
        {
            if (lbl_uname_err.Visible == false && lbl_pass_err.Visible == false) return true;
            else { return false; }//validation
        }
        private void btn_login_Click(object sender, EventArgs e)
        {
            validation_reset();
            string uname = txt_uname.Text;
            string pass = txt_pass.Text;
            if (valid(uname, pass)==true && uname=="asdf" && pass=="1234")
            {
                MessageBox.Show("Login Successful");
                this.Hide();
                Assistant_Dashboard ad = new Assistant_Dashboard();
                ad.Show();
            }

        }

        private void btn_back_Click(object sender, EventArgs e)
        {
            this.Hide();
            LoginForm lf = new LoginForm();
            lf.Show(); 
        }

        private void txt_uname_MouseClick(object sender, MouseEventArgs e)
        {
            txt_uname.Text = "";
        }

        private void txt_pass_MouseClick(object sender, MouseEventArgs e)
        {
            
        }

        private void txt_pass_MouseClick_1(object sender, MouseEventArgs e)
        {
            txt_pass.Text = "";
            txt_pass.PasswordChar = '*';
        }
    }
}
