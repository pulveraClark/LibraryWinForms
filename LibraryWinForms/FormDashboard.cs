using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LibraryWinForms
{
    public partial class FormDashboard : Form
    {
        public FormDashboard()
        {
            InitializeComponent();
        }

        private void booksToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormBooks fb = new FormBooks();
            fb.ShowDialog();
        }

        private void borrowersToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormBorrowers br = new FormBorrowers();
            br.ShowDialog();
        }

        private void recordsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormRecords fr = new FormRecords();
            fr.ShowDialog();
        }

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void menuStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
        private void OpenFormInPanel(Form childForm)
        {
            if (panelContainer == null) return;

            // Remove previous form
            panelContainer.Controls.Clear();

            // Embed the form
            childForm.TopLevel = false;
            childForm.FormBorderStyle = FormBorderStyle.None; // remove window borders
            childForm.Dock = DockStyle.Fill;

            // Add to panel and show
            panelContainer.Controls.Add(childForm);
            panelContainer.Tag = childForm;
            childForm.Show();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            DialogResult check = MessageBox.Show("Are you sure you want to exit?", "Confirmation Message", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
           
            if(check == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        private void btnBooks_Click(object sender, EventArgs e)
        {
            OpenFormInPanel(new FormBooks());
        }

        private void btnBorrowers_Click(object sender, EventArgs e)
        {
            OpenFormInPanel(new FormBorrowers());
        }

        private void btnRecords_Click(object sender, EventArgs e)
        {
            OpenFormInPanel(new FormRecords());
        }

        private void panelContainer_Paint(object sender, PaintEventArgs e)
        {

        }

        private void pictureBox1_Click_1(object sender, EventArgs e)
        {

        }
    }
}
