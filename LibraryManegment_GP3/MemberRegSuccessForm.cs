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
    public partial class MemberRegSuccessForm : Form
    {
        public MemberRegSuccessForm()
        {
            InitializeComponent();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void btnGoLogin_Click(object sender, EventArgs e)
        {
            MemberLoginForm ml = new MemberLoginForm();
            ml.Show();
            this.Hide();
        }
    }
}
