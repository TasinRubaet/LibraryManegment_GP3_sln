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
    public partial class frm_Login : Form
    {
        public frm_Login()
        {
            InitializeComponent();
        }

        private void btn_admin_login_Click(object sender, EventArgs e)
        {
            this.Hide();
            Librarian_login ad= new Librarian_login();
            ad.Show();

        }

        private void btn_librarian_login_Click(object sender, EventArgs e)
        {
            this.Hide();
            Assistant_Login al = new Assistant_Login();
            al.Show();
        }
    }
}
