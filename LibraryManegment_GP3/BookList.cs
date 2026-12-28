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
    public partial class BookList : Form
    {
        string MemberName, MemberID;
        public BookList(string name, string id)
        {
            InitializeComponent();

            MemberName = name;
            MemberID = id; 

        }

        private void button1_Click(object sender, EventArgs e)
        {
            SqlConnection conn = new SqlConnection(@"Data Source=FUAD_KHAN\SQLEXPRESS;Initial Catalog=Fuad;Integrated Security=True;");
            conn.Open();
            string query = "SELECT Title, AuthorName, ISBN, Edition, AvailableCopies FROM BOOK2";
            SqlCommand cmd = new SqlCommand(query, conn);
            SqlDataAdapter adp = new SqlDataAdapter(cmd);
            DataSet ds = new DataSet();
            adp.Fill(ds);
            DataTable dt = ds.Tables[0];
            dataGridView1.DataSource = dt;
            dataGridView1.AutoGenerateColumns = true;
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            SqlConnection conn = new SqlConnection(@"Data Source=FUAD_KHAN\SQLEXPRESS;Initial Catalog=Fuad;Integrated Security=True;");
            conn.Open();
            string query = "SELECT Title, AuthorName, ISBN, Edition, AvailableCopies FROM BOOK2";
            SqlCommand cmd = new SqlCommand(query, conn);
            SqlDataAdapter adp = new SqlDataAdapter(cmd);
            DataSet ds = new DataSet();
            adp.Fill(ds);
            DataTable dt = ds.Tables[0];
            dataGridView1.DataSource = dt;
            dataGridView1.AutoGenerateColumns = true;
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Close();

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            MemberDashboardForm md = new MemberDashboardForm(MemberName, MemberID);
            md.Show();
            this.Hide();
        }
    }
}
