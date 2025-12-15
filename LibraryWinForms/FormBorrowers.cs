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

namespace LibraryWinForms
{
    public partial class FormBorrowers : Form
    {
        private string connectionString = @"Data Source=DESKTOP-KTVP4UP\SQLEXPRESS02;Initial Catalog=LibraryDB;Integrated Security=True";
        public FormBorrowers()
        {
            InitializeComponent();
            txtBorrowerID.ReadOnly = true;   // BorrowerID always readonly
            txtName.Enabled = false;
            txtContact.Enabled = false;
            LoadData();
        }

        private void FormBorrowers_Load(object sender, EventArgs e)
        {

        }
        private void LoadData(string keyword = "")
        {
            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                using (SqlDataAdapter da = new SqlDataAdapter(
                    "SELECT BorrowerID, Name, Contact FROM Borrowers WHERE Name LIKE @k OR Contact LIKE @k ORDER BY BorrowerID DESC", con))
                {
                    da.SelectCommand.Parameters.AddWithValue("@k", "%" + keyword + "%");
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dgvBorrowers.DataSource = dt;

                 
                    foreach (DataGridViewColumn col in dgvBorrowers.Columns)
                    {
                        col.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                    }

                    
                    dgvBorrowers.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;

                    dgvBorrowers.ClearSelection();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Load error: " + ex.Message);
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            txtBorrowerID.Clear();
            txtName.Clear();
            txtContact.Clear();

            txtName.Enabled = true;
            txtContact.Enabled = true;
            txtName.Focus();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Name is required.");
                return;
            }

            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                using (SqlCommand cmd = new SqlCommand(
                    "INSERT INTO Borrowers (Name, Contact) OUTPUT INSERTED.BorrowerID VALUES (@n,@c)", con))
                {
                    cmd.Parameters.AddWithValue("@n", txtName.Text.Trim());
                    cmd.Parameters.AddWithValue("@c",
                        string.IsNullOrWhiteSpace(txtContact.Text) ? (object)DBNull.Value : txtContact.Text.Trim());

                    con.Open();
                    int newID = (int)cmd.ExecuteScalar();
                    txtBorrowerID.Text = newID.ToString();
                }

                LoadData();
                MessageBox.Show("Borrower added!");

                txtName.Enabled = false;
                txtContact.Enabled = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Save error: " + ex.Message);
            }
        }

        private void dgvBorrowers_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
        private void dgvBorrowers_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            DataGridViewRow row = dgvBorrowers.Rows[e.RowIndex];

            txtBorrowerID.Text = row.Cells["BorrowerID"].Value.ToString();
            txtName.Text = row.Cells["Name"].Value.ToString();
            txtContact.Text = row.Cells["Contact"].Value?.ToString() ?? "";

            // allow editing when a row is selected
            txtName.Enabled = true;
            txtContact.Enabled = true;
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtBorrowerID.Text, out int id))
            {
                MessageBox.Show("Select a borrower first.");
                return;
            }

            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                using (SqlCommand cmd = new SqlCommand(
                    "UPDATE Borrowers SET Name=@n, Contact=@c WHERE BorrowerID=@id", con))
                {
                    cmd.Parameters.AddWithValue("@n", txtName.Text.Trim());
                    cmd.Parameters.AddWithValue("@c", txtContact.Text.Trim());
                    cmd.Parameters.AddWithValue("@id", id);

                    con.Open();
                    cmd.ExecuteNonQuery();
                }

                LoadData();
                MessageBox.Show("Borrower updated.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Update error: " + ex.Message);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtBorrowerID.Text, out int id))
            {
                MessageBox.Show("Select a borrower first.");
                return;
            }

            if (MessageBox.Show("Delete this borrower?", "Confirm", MessageBoxButtons.YesNo) != DialogResult.Yes)
                return;

            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                using (SqlCommand cmd = new SqlCommand("DELETE FROM Borrowers WHERE BorrowerID=@id", con))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    con.Open();
                    cmd.ExecuteNonQuery();
                }

                LoadData();
                MessageBox.Show("Borrower deleted.");

                txtBorrowerID.Clear();
                txtName.Clear();
                txtContact.Clear();
                txtName.Enabled = false;
                txtContact.Enabled = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Delete error: " + ex.Message);
            }
        }

        private void dgvBorrowers_CellClick_1(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            DataGridViewRow row = dgvBorrowers.Rows[e.RowIndex];

            txtBorrowerID.Text = row.Cells["BorrowerID"].Value.ToString();
            txtName.Text = row.Cells["Name"].Value.ToString();
            txtContact.Text = row.Cells["Contact"].Value?.ToString() ?? "";

            // allow editing when a row is selected
            txtName.Enabled = true;
            txtContact.Enabled = true;

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }
    }
}
