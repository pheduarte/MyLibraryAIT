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
    public partial class StudentDashboard : Form
    {
        BookController bookController = new BookController();
        private LoginController loginController = new LoginController();

        public StudentDashboard()
        {
            InitializeComponent();
            ExploreBooks();

        }

        private void StudentDashboard_Load(object sender, EventArgs e)
        {
        }


        public void LoadBooks()
        {
            string keyword = textBoxKeyword.Text.Trim();
            string author = textBoxAuthor.Text.Trim();
            string category = textBoxCategory.Text.Trim();

            dataGridViewBooks.DataSource = null;

            var books = bookController.SearchBookByKeyword(keyword, author, category);
            dataGridViewBooks.DataSource = books;
        }



        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click_1(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            LoadBooks();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {

        }

        private void dataGridViewBooks_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {


        }

        private void btnExplorer_Click(object sender, EventArgs e)
        {
            ExploreBooks();
        }

        private void btnLogout_Click_1(object sender, EventArgs e)
        {
            //this.Close();
            //Login loginForm = new Login();
            //loginForm.Show();
            //Session.Clear();
            UserSession.Clear();
            this.Hide();

            Login loginForm = new Login();
            loginForm.FormClosed += (s, args) => this.Close(); // Ensure proper exit when Login closes
            loginForm.Show();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Cursor.Current = Cursors.WaitCursor;

            BorrowScreen borrowScreen = new BorrowScreen(this);
            borrowScreen.Show();
            this.Hide();

            Cursor.Current = Cursors.Default;
        }

        private void textBoxCategory_TextChanged(object sender, EventArgs e)
        {

        }

        private void ExploreBooks()
        {
            dataGridViewBooks.DataSource = bookController.GetAllBooks();

            if (dataGridViewBooks.Columns.Contains("ISBN"))
                dataGridViewBooks.Columns["ISBN"].Visible = false;

            if (dataGridViewBooks.Columns.Contains("Author"))
                dataGridViewBooks.Columns["Author"].Visible = false; // If still exists somewhere

            if (dataGridViewBooks.Columns.Contains("AuthorName"))
                dataGridViewBooks.Columns["AuthorName"].Visible = true;

            if (dataGridViewBooks.Columns.Contains("CategoryName"))
                dataGridViewBooks.Columns["CategoryName"].Visible = true;

            if (dataGridViewBooks.Columns.Contains("LanguageName"))
                dataGridViewBooks.Columns["LanguageName"].Visible = true;

        }

        private void btnReserve_Click(object sender, EventArgs e)
        {

            ReservationController reservationController = new ReservationController();

            if (UserSession.CurrentUserID <= 0)
            {
                MessageBox.Show("Error: No user logged in.");
                return;
            }

            String todayDate = DateTime.Now.ToString("yyyy-MM-dd");
            int uid = UserSession.CurrentUserID;
            String ISBN = "";

            try
            {
                ISBN = dataGridViewBooks.SelectedRows[0].Cells["ISBN"].Value.ToString();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Please select a book to reserve.");
                return;
            }
            MessageBox.Show("Reserving book with ISBN: " + ISBN + " for user ID: " + uid);
            reservationController.ReserveBook(uid, ISBN, todayDate);
            MessageBox.Show("Book reserved successfully!");
        }

        private void dataGridViewBooks_CellContentClick_1(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void lableBookSearch_Click(object sender, EventArgs e)
        {

        }

        private void textBoxAuthor_TextChanged(object sender, EventArgs e)
        {

        }
    }
}


