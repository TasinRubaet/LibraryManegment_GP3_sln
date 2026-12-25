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
    public partial class Add_books : Form
    {
        public Add_books()
        {
            InitializeComponent();
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void txt_titel_MouseClick(object sender, MouseEventArgs e)
        {
            txt_titel.Text = "";
        }

        private void txt_aut_name_MouseClick(object sender, MouseEventArgs e)
        {
            txt_aut_name.Text = "";
        }

        private void txt_isbn_MouseClick(object sender, MouseEventArgs e)
        {
            txt_isbn.Text = "";
        }

        private void txt_edition_MouseClick(object sender, MouseEventArgs e)
        {
            txt_edition.Text = "";
        }

        private void txt_addby_MouseClick(object sender, MouseEventArgs e)
        {
            txt_addby.Text = "";
        }

        public void err_reset() {
            lbl_title.Visible = false;
            lbl_aut_name.Visible = false;
            lbl_isbn.Visible = false;
            lbl_edition.Visible = false;
            lbl_addby.Visible = false;
        }
        public bool valid(string t, string aut, string isbn, string ed, string ad) {
        if(lbl_title.Visible == false && lbl_aut_name.Visible == false && lbl_isbn.Visible == false && lbl_edition.Visible == false && lbl_addby.Visible == false) return true;
        else{ return false;}
        }
    }
}
