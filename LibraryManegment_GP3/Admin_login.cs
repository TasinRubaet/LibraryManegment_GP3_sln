using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace LibraryManegment_GP3
{
    public partial class Librarian_login : Form
    {
        public Librarian_login()
        {
            InitializeComponent();
        }

        private void txt_uname_MouseEnter(object sender, EventArgs e)
        {
            
        }

        private void txt_uname_MouseClick(object sender, MouseEventArgs e)
        {
            txt_uname.Text = "";
        }

        private void txt_pass_MouseClick(object sender, MouseEventArgs e)
        {
            txt_pass.Text = "";
            txt_pass.PasswordChar = '*';
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void btn_back_Click(object sender, EventArgs e)
        {
            this.Hide();
            LoginForm lf = new LoginForm();
            lf.Show();
        }
        public void validation_reset() { 
            lbl_pass_err.Visible = false;
            lbl_uname_err.Visible=false;
        }

        public void val(string un, string pas)
        {
         
            if (un == "")
            {
                lbl_uname_err.Visible=true;
            }
            if(pas == "")
            {
                lbl_pass_err.Visible=true;
            }
        }
        public bool valid(string un, string pas)
        {
            if (lbl_uname_err.Visible == false && lbl_pass_err.Visible == false) return true;
            else { return false; }//validation
        }

        private void btn_login_Click(object sender, EventArgs e)
        {
            validation_reset();
            string uname = txt_uname.Text;
            string pass = txt_pass.Text;
            val(uname, pass);
            /*SqlConnection con = new SqlConnection();
            con.ConnectionString = "Data Source=FUAD_KHAN\\SQLEXPRESS;Initial Catalog=Fuad;Integrated Security=True;";
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = con;
            cmd.CommandText = "select * from LIBRARIAN1 where LibrarianName='" + uname + "' and Password='" + pass + "'";
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataSet ds= new DataSet();
            da.Fill(ds);
            if (ds.Tables[0].Rows.Count != 0)*/
            if(valid(uname, pass) == true && uname == "asdf" && pass == "1234")
            {
                MessageBox.Show("Login successful");
                this.Hide();
                Librarian_Dashboard ld= new Librarian_Dashboard();
                ld.Show();
            }
            else
            {
                MessageBox.Show("Try again!!!");
            }
            
        }

        private void Librarian_login_Load(object sender, EventArgs e)
        {

        }
    }
}
