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
    public partial class BookBorrowForm : Form
    {
        string MemberName;
        public BookBorrowForm(string name)
        {
            InitializeComponent();

            MemberName = name;
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void BookBorrowForm_Load(object sender, EventArgs e)
        {

        }

        private void lblBookFoundError_Click(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            MemberDashboardForm md = new MemberDashboardForm(MemberName);
            md.Show();
            this.Hide();
        }

        private void txtBname_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
