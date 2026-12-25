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
    public partial class Add_assist : Form
    {
        public Add_assist()
        {
            InitializeComponent();
        }

        private void btn_back_Click(object sender, EventArgs e)
        {
            this.Hide();
            Librarian_Dashboard ld = new Librarian_Dashboard();
            ld.Show();
        }
        public void validation_reset()
        {
            lbl_pass_err.Visible = false;
            lbl_uname_err.Visible = false;
            lbl_id_err.Visible = false;
        }

        public void val(string un, string pas, string id)
        {

            if (un == "")
            {
                lbl_uname_err.Visible = true;
            }
            if (pas == "")
            {
                lbl_pass_err.Visible = true;
            }
            if (txt_id_ass.Text == "")
            {
                lbl_id_err.Visible = true;
            }
        }
        public bool valid(string un, string pas, string id)
        {
            if (lbl_uname_err.Visible == false && lbl_pass_err.Visible == false && lbl_id_err.Visible == false) return true;
            else { return false; }
        }


        private void btn_add_Click(object sender, EventArgs e)
        {
        string uname = txt_uname_ass.Text;
        string pass = txt_pass_ass.Text;
        string id = txt_id_ass.Text;
            validation_reset();
            val(uname, pass, id);
            if(valid(uname, pass, id)==true)
            {
                MessageBox.Show("Assistant Added Successfully");
            }

        }

        private void txt_uname_ass_MouseClick(object sender, MouseEventArgs e)
        {
            txt_uname_ass.Text = "";
        }

        private void txt_id_ass_MouseClick(object sender, MouseEventArgs e)
        {
            txt_id_ass.Text = "";
        }

        private void txt_pass_ass_MouseClick(object sender, MouseEventArgs e)
        {
            txt_pass_ass.Text = "";
        }
    }
}
