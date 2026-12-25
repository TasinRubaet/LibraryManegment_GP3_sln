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
    public partial class Assistant_Dashboard : Form
    {
        public Assistant_Dashboard()
        {
            InitializeComponent();
        }

        private void btn_add_book_Click(object sender, EventArgs e)
        {
            this.Hide();
            using(Add_books ab = new Add_books())
            {
                ab.ShowDialog();
            }
            this.Show();
        }
    }
}
