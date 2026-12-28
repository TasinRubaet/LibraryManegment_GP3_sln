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
    public partial class BookBorrowForm : Form
    {
        string MemberName, MemberID, SelectedISBN = "";
        public BookBorrowForm(string name, string id)
        {
            InitializeComponent();

            MemberName = name;
            MemberID = id;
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
            MemberDashboardForm md = new MemberDashboardForm(MemberName,MemberID);
            md.Show();
            this.Hide();
        }

        private void btnBorrowBooks_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            SelectedISBN = "";
            lblBookFoundError.Text = "";

            if(txtBname.Text == "")
            {
                lblBookFoundError.Text = "Please Enter Book Name or ISBN";
                lblBookFoundError.ForeColor = Color.Red;
            }
            else
            {
                SqlConnection conn = new SqlConnection();
                conn.Open();
                string query = "SELECT * FROM BOOK2 WHERE Title = '"+txtBname.Text+"' OR ISBN = '"+txtBname.Text+"'";
                SqlCommand cmd = new SqlCommand(query, conn);
                SqlDataAdapter adp = new SqlDataAdapter(cmd);
                DataSet ds = new DataSet();
                adp.Fill(ds);

                if(ds.Tables[0].Rows.Count > 0 )
                {
                    int copies = Convert.ToInt32(ds.Tables[0].Rows[0]["AvailableCopies"]);

                    if(copies > 0)
                    {
                        SelectedISBN = ds.Tables[0].Rows[0]["ISBN"].ToString();
                        lblBookFoundError.Text = "Book Found";
                        lblBookFoundError.ForeColor = Color.Green;
                    }
                    else
                    {
                        lblBookFoundError.Text = "No Copies Available!";
                        lblBookFoundError.ForeColor = Color.Red;
                    }
                }

                else
                {
                    lblBookFoundError.Text = "Book Not Found!!";
                    lblBookFoundError.ForeColor= Color.Red;
                
                }

                conn.Close();
            }
        }

        private void txtBname_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
