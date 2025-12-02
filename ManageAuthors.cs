using Controller;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MyView
{
    public partial class ManageAuthors : Form
    {
        private StaffDashboard dashboard;
        AuthorController authorController = new AuthorController();

        public ManageAuthors(StaffDashboard dashboardForm)
        {
            InitializeComponent();
            dashboard = dashboardForm;
            this.FormClosing += ManageAuthors_FormClosing;
        }

        private void ManageAuthors_FormClosing(object sender, FormClosingEventArgs e)
        {
            // Check if the user clicked the "X" button
            if (e.CloseReason == CloseReason.UserClosing)
            {
                // Cancel the close
                e.Cancel = true;

                // Hide this form
                this.Hide();

             
                dashboard.Show();
            }
        }

        private void ManageAuthors_Load(object sender, EventArgs e)
        {
            RefreshAuthors();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            string author = textAddNew.Text.Trim();
            if (!string.IsNullOrEmpty(author))
            {
                authorController.CreateAuthor(author);
                MessageBox.Show("Author added successfully!");
                RefreshAuthors();
                textAddNew.Text = "";
            }
            else
            {
                MessageBox.Show("Please enter an author name.");
            }
        }

        private void RefreshAuthors()
        {
            dataGridViewAuthors.DataSource = authorController.GetAuthor();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dataGridViewAuthors.SelectedRows.Count > 0)
            {
                int authorID = Convert.ToInt32(dataGridViewAuthors.SelectedRows[0].Cells["AID"].Value);
                authorController.DeleteAuthor(authorID);
                MessageBox.Show("Author deleted successfully.");
                RefreshAuthors();
            }
            else
            {
                MessageBox.Show("Please select an author to delete.");
            }
        }

        private void dataGridViewAuthors_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            String author = textBox1.Text.Trim();

            if (dataGridViewAuthors.SelectedRows.Count > 0)
            {
                int authorID = Convert.ToInt32(dataGridViewAuthors.SelectedRows[0].Cells["AID"].Value);
                authorController.UpdateAuthor(authorID, author);
                MessageBox.Show("Author edited successfully.");
                textBox1.Text = "";
                RefreshAuthors();
            }
            else
            {
                MessageBox.Show("Please select an author to edit.");
            }
        }
    }
}
