using Controller;
using Model.Author;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace MyView
{
    public partial class BookManagement : Form
    {
        private StaffDashboard dashboard;
        private BookController bookController = new BookController();
        private AuthorController authorController = new AuthorController();
        public BookManagement(StaffDashboard dashboardForm)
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

        private void BookManagement_Load(object sender, EventArgs e)
        {
            LoadAuthorsCombo();
           
        }

        private void comboBoxAuthor_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            String bookName = textBookName.Text.Trim();
  
        }

        private void LoadAuthorsCombo()
        {
            var authors = authorController.GetAuthor();

            comboBoxAuthors.DataSource = authors;
            comboBoxAuthors.DisplayMember = "AuthorName"; // what user sees
            comboBoxAuthors.ValueMember = "AID";          // the author id
        }

        private void textBox5_TextChanged(object sender, EventArgs e)
        {
            
            if (!string.IsNullOrWhiteSpace(textBox5.Text))
                textBox6.Enabled = false;
            else
                textBox6.Enabled = true;
        }

        private void textBox6_TextChanged(object sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(textBox6.Text))
                textBox5.Enabled = false;
            else
                textBox5.Enabled = true;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string value = null;

            if (!string.IsNullOrWhiteSpace(textBox5.Text))
            {
                value = textBox5.Text.Trim();
                //bookController.NewLanguage(value);

                MessageBox.Show("New language added: " + value);
                textBox5.Text = "";
            }
            else if (!string.IsNullOrWhiteSpace(textBox6.Text))
            {
                value = textBox6.Text.Trim();
                //bookController.NewCategory(value);

                MessageBox.Show("New category added: " + value);
                textBox6.Text = "";
            }

            if (value == null)
            {
                MessageBox.Show("Please enter a value.");
                return;
            }
        }
    }
}

