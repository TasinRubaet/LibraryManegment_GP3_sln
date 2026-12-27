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
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
        }

        private void LoginForm_Load(object sender, EventArgs e)
        {

        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            WelcomeForm wf = new WelcomeForm();
            wf.Show();
            this.Hide();

        }

        private void btnLoginMember_Click(object sender, EventArgs e)
        {
            MemberLoginForm mlf = new MemberLoginForm();
            mlf.Show();
            this.Hide();
        }

        private void btnLoginLibrarian_Click(object sender, EventArgs e)
        {
            Librarian_login ll = new Librarian_login();
            ll.Show();
            this.Hide();
        }

        private void btnLoginAssistant_Click(object sender, EventArgs e)
        {
            Assistant_Login al = new Assistant_Login();
            al.Show();
            this.Hide();
        }
    }
}
