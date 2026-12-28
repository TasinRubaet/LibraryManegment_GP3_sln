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

namespace LibraryManegment_GP3
{
    public partial class MemberLoginForm : Form
    {
        public MemberLoginForm()
        {
            InitializeComponent();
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

        private void btnLogin_Click(object sender, EventArgs e)
        {
            lblerrorId.Text = lblerrorPass.Text = "";

            if (txtid.Text == "")
                lblerrorId.Text = "Please Enter Your ID";
            if (txtpass.Text == "")
                lblerrorPass.Text = "Please Enter Your Password";

            else
            {
                SqlConnection  conn = new SqlConnection(@"Data Source=FUAD_KHAN\SQLEXPRESS;Initial Catalog=Fuad;Integrated Security=True;");
                conn.Open();
                string query = "SELECT * FROM MEMBER1 WHERE InstitutionID = '" + txtid.Text + "' AND Password = '" + txtpass.Text + "'";
                SqlCommand cmd = new SqlCommand(query, conn);
                SqlDataAdapter adp = new SqlDataAdapter(cmd);
                DataSet ds = new DataSet();
                adp.Fill(ds);

                if(ds.Tables[0].Rows.Count > 0)
                {
                    string name = ds.Tables[0].Rows[0]["MemberName"].ToString();
                    string id = ds.Tables[0].Rows[0]["InstitutionID"].ToString();

                    MemberDashboardForm md = new MemberDashboardForm(name,id);
                    md.Show();
                    this.Hide();
                }
                else
                {
                    lblerrorId.Text = "Wrong ID!!";
                    lblerrorPass.Text = "Wrong Password!!";
                }
                conn.Close();
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            LoginForm lf = new LoginForm();
            lf.Show();
            this.Hide();

        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void MemberLoginForm_Load(object sender, EventArgs e)
        {

        }
    }
}
