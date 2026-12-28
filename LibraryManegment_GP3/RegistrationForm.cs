using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace LibraryManegment_GP3
{
    public partial class RegistrationForm : Form
    {
        string name, id, member, dept, degree, pass; 
        public RegistrationForm()
        {
            InitializeComponent();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            WelcomeForm wf = new WelcomeForm();
            wf.Show();
            this.Hide();
        }

        private void contextMenuStrip1_Opening(object sender, CancelEventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            lblerrorname.Text = lblerrormember.Text = lblerrorid.Text = lblerrordept.Text = lblerrordegree.Text = lblerrorpass.Text = "";

            if (txtname.Text == "")
                lblerrorname.Text = "Please Enter Name";

            else if (comboBox1.Text == "")
                lblerrormember.Text = "Please Select Member Type";

            else if (txtid.Text == "")
                lblerrorid.Text = "Please Enter Institution ID";

            else if (comboBox2.Text == "")
                lblerrordept.Text = "Please Select Department";

            else if (cbBSc.Checked == false && cbMSc.Checked == false && cbPhD.Checked == false)
                lblerrordegree.Text = "Please Select Degree";

            else if (txtpass.Text == "")
                lblerrorpass.Text = "Please Enter Password";
                

            else
            {
                name = txtname.Text;
                member = comboBox1.Text;
                id = txtid.Text;
                dept = comboBox2.Text;
                if (cbBSc.Checked)
                    degree = "BSc";
                if (cbMSc.Checked)
                    degree += ", MSc";
                if (cbPhD.Checked)
                    degree += ", PhD";
                pass = txtpass.Text;

                SqlConnection conn = new SqlConnection(@"Data Source=FUAD_KHAN\SQLEXPRESS;Initial Catalog=Fuad;Integrated Security=True;");
                conn.Open();
                string query = "INSERT INTO MEMBER1(MemberName,MemberType,InstitutionID,Department,Degree,Password) VALUES('"+name+"','"+member+"','"+id+"','"+dept+"','"+degree+"','"+pass+"')";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.ExecuteNonQuery();

                MemberRegSuccessForm m = new MemberRegSuccessForm();
                m.Show();
                this.Hide();

                
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void cbShowPass_CheckedChanged(object sender, EventArgs e)
        {
            if (cbShowPass.Checked)
            {
                txtpass.PasswordChar = '\0';
            }
            else
            {
                txtpass.PasswordChar = '*';
            }
        }

        private void txtname_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
