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

namespace LibraryWinForms
{
    public partial class FormRecords : Form
    {
        private string connectionString = @"Data Source=DESKTOP-KTVP4UP\SQLEXPRESS02;Initial Catalog=LibraryDB;Integrated Security=True";
        public FormRecords()
        {
            InitializeComponent();
            LoadDropdowns();
            LoadData();
        }
        private void LoadDropdowns()
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();
                SqlDataAdapter daBooks = new SqlDataAdapter("SELECT BookID, Title FROM Books", con);
                DataTable dtBooks = new DataTable();
                daBooks.Fill(dtBooks);
                cmbBooks.DataSource = dtBooks;
                cmbBooks.DisplayMember = "Title";
                cmbBooks.ValueMember = "BookID";

                SqlDataAdapter daBorrowers = new SqlDataAdapter("SELECT BorrowerID, Name FROM Borrowers", con);
                DataTable dtBorrowers = new DataTable();
                daBorrowers.Fill(dtBorrowers);
                cmbBorrowers.DataSource = dtBorrowers;
                cmbBorrowers.DisplayMember = "Name";
                cmbBorrowers.ValueMember = "BorrowerID";
            }
        }

        private void LoadData()
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            using (SqlDataAdapter da = new SqlDataAdapter(
                @"SELECT r.RecordID, b.Title, br.Name, r.BorrowDate, r.ReturnDate, r.Returned
              FROM Records r
              JOIN Books b ON r.BookID = b.BookID
              JOIN Borrowers br ON r.BorrowerID = br.BorrowerID", con))
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvRecords.DataSource = dt;
            }
        }
        private void FormRecords_Load(object sender, EventArgs e)
        {

        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void btnBorrow_Click(object sender, EventArgs e)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(
                "INSERT INTO Records (BookID, BorrowerID, BorrowDate) VALUES (@b,@br,@d)", con))
            {
                cmd.Parameters.AddWithValue("@b", (int)cmbBooks.SelectedValue);
                cmd.Parameters.AddWithValue("@br", (int)cmbBorrowers.SelectedValue);
                cmd.Parameters.AddWithValue("@d", dtBorrowDate.Value.Date);
                con.Open();
                cmd.ExecuteNonQuery();
            }
            LoadData();
            MessageBox.Show("Book borrowed!");
        }

        private void btnReturn_Click(object sender, EventArgs e)
        {
            if (dgvRecords.SelectedRows.Count == 0) return;
            int recordID = Convert.ToInt32(dgvRecords.SelectedRows[0].Cells["RecordID"].Value);

            using (SqlConnection con = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(
                "UPDATE Records SET ReturnDate=@rd, Returned=1 WHERE RecordID=@id", con))
            {
                cmd.Parameters.AddWithValue("@rd", dtReturnDate.Value.Date);
                cmd.Parameters.AddWithValue("@id", recordID);
                con.Open();
                cmd.ExecuteNonQuery();
            }
            LoadData();
            MessageBox.Show("Book returned!");
        }

        private void label3_Click_1(object sender, EventArgs e)
        {

        }
    }
}
