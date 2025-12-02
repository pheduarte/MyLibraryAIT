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
            // Trim inputs
            string isbn = textBox1.Text.Trim();
            string bookName = textBookName.Text.Trim();
            string publisher = textBox4.Text.Trim();
            bool isYearValid = int.TryParse(textBox3.Text.Trim(), out int publishYear);
            bool isPagesValid = int.TryParse(textBox2.Text.Trim(), out int pages);

            // Validation checklist
            if (string.IsNullOrEmpty(isbn))
            {
                MessageBox.Show("ISBN cannot be blank.");
                textBox1.Focus();
                return;
            }

            if (isbn.Length != 13)
            {
                MessageBox.Show("ISBN must be 13 digits.");
                textBox1.Focus();
                return;
            }

            if (string.IsNullOrEmpty(bookName))
            {
                MessageBox.Show("Book name is required.");
                textBookName.Focus();
                return;
            }

            if (comboBoxAuthors.SelectedValue == null)
            {
                MessageBox.Show("Please select an author.");
                comboBoxAuthors.Focus();
                return;
            }

            if (comboBoxCategory.SelectedValue == null)
            {
                MessageBox.Show("Please select a category.");
                comboBoxCategory.Focus();
                return;
            }

            if (comboBoxLanguage.SelectedValue == null)
            {
                MessageBox.Show("Please select a language.");
                comboBoxLanguage.Focus();
                return;
            }

            if (!isYearValid || publishYear < 1000 || publishYear > DateTime.Now.Year)
            {
                MessageBox.Show("Enter a valid publish year.");
                textBox3.Focus();
                return;
            }

            if (!isPagesValid || pages <= 0)
            {
                MessageBox.Show("Pages must be a positive number.");
                textBox2.Focus();
                return;
            }

            if (string.IsNullOrEmpty(publisher))
            {
                MessageBox.Show("Publisher cannot be blank.");
                textBox4.Focus();
                return;
            }

            // Gather IDs
            int author = (int)comboBoxAuthors.SelectedValue;
            int category = (int)comboBoxCategory.SelectedValue;
            int language = (int)comboBoxLanguage.SelectedValue;

            // Call Controller
            try
            {
                bookController.AddNewBook(isbn, bookName, author, category, language, publishYear, pages, publisher);

                MessageBox.Show("New book added: " + bookName);

                // Clear fields only after success
                textBox1.Clear();
                textBookName.Clear();
                textBox2.Clear();
                textBox3.Clear();
                textBox4.Clear();
                comboBoxAuthors.SelectedIndex = -1;
                comboBoxCategory.SelectedIndex = -1;
                comboBoxLanguage.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error adding book: " + ex.Message);
            }
        }


        private void LoadAuthorsCombo()
        {
            var authors = authorController.GetAuthor();
            comboBoxAuthors.DataSource = authors;
            comboBoxAuthors.DisplayMember = "AuthorName"; // what user sees
            comboBoxAuthors.ValueMember = "AID";          // the author id

            var categories = bookController.GetCategory();
            comboBoxCategory.DataSource = categories;
            comboBoxCategory.DisplayMember = "CategoryName";
            comboBoxCategory.ValueMember = "CID";

            var languages = bookController.GetLanguage();
            comboBoxLanguage.DataSource = languages;
            comboBoxLanguage.DisplayMember = "LanguageName";
            comboBoxLanguage.ValueMember = "LID";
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
                bookController.NewLanguage(value);

                MessageBox.Show("New language added: " + value);
                textBox5.Text = "";
            }
            else if (!string.IsNullOrWhiteSpace(textBox6.Text))
            {
                value = textBox6.Text.Trim();
                bookController.NewCategory(value);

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

