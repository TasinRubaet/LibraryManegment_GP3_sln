using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;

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

        public void val()
        {
            if (txt_titel.Text == "")
            {
                lbl_title.Visible = true;
            }
            if (txt_aut_name.Text == "")
            {
                lbl_aut_name.Visible = true;
            }
            if (txt_isbn.Text == "")
            {
                lbl_isbn.Visible = true;
            }
            if (txt_edition.Text == "")
            {
                lbl_edition.Visible = true;
            }
            if (txt_addby.Text == "")
            {
                lbl_addby.Visible = true;
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            err_reset();
            val();
            string t,isbn, aut, ed;
            int ad;
            t=txt_titel.Text;
            isbn = txt_isbn.Text;
            aut=txt_aut_name.Text;
            ad = Convert.ToInt32(txt_addby.Text);
            ed=txt_edition.Text;
            double nm= Convert.ToDouble(num_ava_copy.Text);

            if(valid(t,isbn, aut, ed, ad) == true && rb_lib.Checked)
            {
                SqlConnection conn = new SqlConnection(@"Data Source=FUAD_KHAN\SQLEXPRESS;Initial Catalog=Fuad;Integrated Security=True;");
                conn.Open();
                string query = "INSERT INTO BOOK2(Title, AuthorName, ISBN, Edition, AvailableCopies, AddedByLID)  VALUES('" + t + "','" + aut + "','" + isbn + "','" + ed + "','" + nm + "','" + ad + "')";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.ExecuteNonQuery();

                MessageBox.Show($"Book Title:{t}\nISBN:{isbn}");//add to database
            }
            else if(valid(t,isbn, aut, ed,ad) == true && rb_ass.Checked)
            {
                SqlConnection conn = new SqlConnection(@"Data Source=FUAD_KHAN\SQLEXPRESS;Initial Catalog=Fuad;Integrated Security=True;");
                conn.Open();
                string query = "INSERT INTO BOOK2(Title, AuthorName, ISBN, Edition, AvailableCopies, AddedByAID)  VALUES('" + t + "','" + aut + "','" + isbn + "','" + ed + "','" + nm + "','" + ad + "')";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.ExecuteNonQuery();
                MessageBox.Show($"Book Title:{t}\nISBN:{isbn}");//add to database
            }
            else
            {
                MessageBox.Show("Please Fill All The Fields");
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void txt_addby_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
