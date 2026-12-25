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
    }
}
