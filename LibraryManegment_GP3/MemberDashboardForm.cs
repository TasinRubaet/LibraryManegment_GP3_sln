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
    public partial class MemberDashboardForm : Form
    {
        string MemberName, MemberID;
        public MemberDashboardForm(string name , string id)
        {
            InitializeComponent();

            lblName.Text = name;
            MemberName = name; 
            MemberID = id;

        }

        private void MemberDashboardForm_Load(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void lblName_Click(object sender, EventArgs e)
        {

        }

        private void btnBorrowBooks_Click(object sender, EventArgs e)
        {
            BookBorrowForm bb = new BookBorrowForm(MemberName, MemberID);
            bb.Show();
            this.Hide();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void btnBookList_Click(object sender, EventArgs e)
        {
            this.Hide();
            using (Add_books ab = new Add_books())
            {
                ab.ShowDialog();
            }
            this.Show();
        }
    }
}
