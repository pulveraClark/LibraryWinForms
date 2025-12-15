using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace LibraryWinForms
{
    public partial class FormBooks : Form
    {
        private string connectionString = @"Data Source=DESKTOP-KTVP4UP\SQLEXPRESS02;Initial Catalog=LibraryDB;Integrated Security=True";
        // e.g. Data Source=.; or Data Source=.\SQLEXPRESS;

        public FormBooks()
        {
            InitializeComponent();
            txtBookID.ReadOnly = true;    // always readonly
            txtTitle.Enabled = false;
            txtAuthor.Enabled = false;
            LoadData();
        }
        private void LoadData(string keyword = "")
        {
            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                using (SqlDataAdapter da = new SqlDataAdapter(
                    "SELECT BookID, Title, Author FROM Books WHERE Title LIKE @k OR Author LIKE @k ORDER BY BookID DESC", con))
                {
                    da.SelectCommand.Parameters.AddWithValue("@k", "%" + keyword + "%");
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dgvBooks.DataSource = dt;

                    foreach (DataGridViewColumn col in dgvBooks.Columns)
                    {
                        col.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                    }

                  
                    dgvBooks.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;

                    dgvBooks.ClearSelection();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Load error: " + ex.Message);
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            txtBookID.Clear();
            txtTitle.Clear();
            txtAuthor.Clear();

            txtTitle.Enabled = true;
            txtAuthor.Enabled = true;
            txtTitle.Focus();
        }

        private void dgvBooks_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            DataGridViewRow row = dgvBooks.Rows[e.RowIndex];

            txtBookID.Text = row.Cells["BookID"].Value.ToString();
            txtTitle.Text = row.Cells["Title"].Value.ToString();
            txtAuthor.Text = row.Cells["Author"].Value?.ToString() ?? "";

            // allow editing when a row is selected
            txtTitle.Enabled = true;
            txtAuthor.Enabled = true;
        }
        private void dgvBooks_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            DataGridViewRow row = dgvBooks.Rows[e.RowIndex];

            txtBookID.Text = row.Cells["BookID"].Value.ToString();
            txtTitle.Text = row.Cells["Title"].Value.ToString();
            txtAuthor.Text = row.Cells["Author"].Value?.ToString() ?? "";

            // allow editing when a row is selected
            txtTitle.Enabled = true;
            txtAuthor.Enabled = true;
        }
        private void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTitle.Text))
            {
                MessageBox.Show("Title is required.");
                return;
            }

            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                using (SqlCommand cmd = new SqlCommand(
                    "INSERT INTO Books (Title, Author) OUTPUT INSERTED.BookID VALUES (@title,@auth)", con))
                {
                    cmd.Parameters.AddWithValue("@title", txtTitle.Text.Trim());
                    cmd.Parameters.AddWithValue("@auth",
                        string.IsNullOrWhiteSpace(txtAuthor.Text) ? (object)DBNull.Value : txtAuthor.Text.Trim());

                    con.Open();
                    int newID = (int)cmd.ExecuteScalar();
                    txtBookID.Text = newID.ToString();
                }

                LoadData();
                MessageBox.Show("Book added with ID: " + txtBookID.Text);

                // lock textboxes again
                txtTitle.Enabled = false;
                txtAuthor.Enabled = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Save error: " + ex.Message);
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
           
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtBookID.Text, out int id))
            {
                MessageBox.Show("Select a book from the list first.");
                return;
            }

            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                using (SqlCommand cmd = new SqlCommand(
                    "UPDATE Books SET Title=@title, Author=@auth WHERE BookID=@id", con))
                {
                    cmd.Parameters.AddWithValue("@title", txtTitle.Text.Trim());
                    cmd.Parameters.AddWithValue("@auth",
                        string.IsNullOrWhiteSpace(txtAuthor.Text) ? (object)DBNull.Value : txtAuthor.Text.Trim());
                    cmd.Parameters.AddWithValue("@id", id);

                    con.Open();
                    cmd.ExecuteNonQuery();
                }

                LoadData();
                MessageBox.Show("Book updated.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Update error: " + ex.Message);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtBookID.Text, out int id))
            {
                MessageBox.Show("Select a book from the list first.");
                return;
            }

            if (MessageBox.Show("Delete this book?", "Confirm", MessageBoxButtons.YesNo) != DialogResult.Yes)
                return;

            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                using (SqlCommand cmd = new SqlCommand("DELETE FROM Books WHERE BookID=@id", con))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    con.Open();
                    cmd.ExecuteNonQuery();
                }

                LoadData();
                MessageBox.Show("Book deleted.");

                // clear + lock textboxes
                txtBookID.Clear();
                txtTitle.Clear();
                txtAuthor.Clear();
                txtTitle.Enabled = false;
                txtAuthor.Enabled = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Delete error: " + ex.Message);
            }
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            LoadData(txtSearch.Text.Trim());    
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}
