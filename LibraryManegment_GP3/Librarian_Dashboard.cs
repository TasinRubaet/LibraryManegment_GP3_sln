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
    public partial class Librarian_Dashboard : Form
    {
        public Librarian_Dashboard()
        {
            InitializeComponent();
        }

        private void btn_exit_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Do you want to Exit","Exit",MessageBoxButtons.YesNo);
            if (result == DialogResult.Yes) {
                this.Close();
            }
            
        }

        private void btn_book_list_Click(object sender, EventArgs e)
        {

            this.Hide();
            using (Librarian_booklist ab= new Librarian_booklist())
            {
                ab.ShowDialog();
            }
            this.Show();
        }

        private void btn_add_book_Click(object sender, EventArgs e)
        {
            this.Hide();
            using(Add_books ab= new Add_books())
            {
                ab.ShowDialog();
            }
            this.Show();
        }

        private void btn_add_assist_Click(object sender, EventArgs e)
        {
            this.Hide();
            Add_assist aa = new Add_assist();
            aa.Show();
        }

        private void Librarian_Dashboard_Load(object sender, EventArgs e)
        {

        }
    }
}
