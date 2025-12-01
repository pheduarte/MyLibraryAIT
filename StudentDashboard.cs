using Controller;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Model;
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

            List<Books> book = bookController.SearchBookByKeyword(keyword, author, category);
            dataGridViewBooks.DataSource = null;
            dataGridViewBooks.DataSource = book;

            // Hide unnecessary columns
            if (dataGridViewBooks.Columns["BookID"] != null)
                dataGridViewBooks.Columns["BookID"].Visible = true;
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
            Session.Clear();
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

            // Hide unnecessary columns
            dataGridViewBooks.Columns["ISBN"].Visible = false;
            dataGridViewBooks.Columns["Author"].Visible = false;
            dataGridViewBooks.Columns["Category"].Visible = false;
            dataGridViewBooks.Columns["Language"].Visible = false;
        }

        private void btnReserve_Click(object sender, EventArgs e)
        {
            ReservationController reservationController = new ReservationController();

            if (Session.CurrentUserID <= 0)
            {
                MessageBox.Show("Error: No user logged in.");
                return;
            }

            String todayDate = DateTime.Now.ToString("yyyy-MM-dd");
            int uid = Session.CurrentUserID;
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
    }
}

//using Controller;
//using System;
//using System.Collections.Generic;
//using System.Threading.Tasks;
//using Model;
//using System.Windows.Forms;

//namespace MyView
//{
//    public partial class StudentDashboard : Form
//    {
//        BookController bookController = new BookController();
//        private LoginController loginController = new LoginController();

//        public StudentDashboard()
//        {
//            InitializeComponent();
//        }

//        private async void StudentDashboard_Load(object sender, EventArgs e)
//        {
//            await ExploreBooksAsync();
//        }

//        private async Task LoadBooksAsync()
//        {
//            Cursor = Cursors.WaitCursor;
//            //btnSearch.Enabled = false;

//            string keyword = textBoxKeyword.Text.Trim();
//            string author = textBoxAuthor.Text.Trim();
//            string category = textBoxCategory.Text.Trim();

//            try
//            {
//                // Offload DB search to background
//                var books = await Task.Run(() =>
//                    bookController.SearchBookByKeyword(keyword, author, category)
//                );

//                dataGridViewBooks.DataSource = books;

//                if (dataGridViewBooks.Columns["BookID"] != null)
//                    dataGridViewBooks.Columns["BookID"].Visible = true;
//            }
//            catch (Exception ex)
//            {
//                MessageBox.Show("Error loading books: " + ex.Message);
//            }
//            finally
//            {
//                Cursor = Cursors.Default;
//                //btnSearch.Enabled = true;
//            }
//        }

//        private async Task ExploreBooksAsync()
//        {
//            Cursor = Cursors.WaitCursor;
//            btnExplorer.Enabled = false;

//            try
//            {
//                // Load all books async
//                var books = await Task.Run(() =>
//                    bookController.GetAllBooks()
//                );

//                dataGridViewBooks.DataSource = books;

//                dataGridViewBooks.Columns["ISBN"].Visible = false;
//                dataGridViewBooks.Columns["Author"].Visible = false;
//                dataGridViewBooks.Columns["Category"].Visible = false;
//                dataGridViewBooks.Columns["Language"].Visible = false;
//            }
//            catch (Exception ex)
//            {
//                MessageBox.Show("Error loading data: " + ex.Message);
//            }
//            finally
//            {
//                Cursor = Cursors.Default;
//                btnExplorer.Enabled = true;
//            }
//        }

//        private async void textBox1_TextChanged(object sender, EventArgs e)
//        {
//            await LoadBooksAsync();
//        }

//        private async void btnSearch_Click(object sender, EventArgs e)
//        {
//            await LoadBooksAsync();
//        }

//        private async void btnExplorer_Click(object sender, EventArgs e)
//        {
//            await ExploreBooksAsync();
//        }

//        private void btnLogout_Click_1(object sender, EventArgs e)
//        {
//            this.Close();
//            Login loginForm = new Login();
//            loginForm.Show();
//            Session.Clear();
//        }

//        private void button3_Click(object sender, EventArgs e)
//        {
//            //Cursor = Cursors.WaitCursor;
//            //BorrowScreen borrowScreen = new BorrowScreen(this);
//            //borrowScreen.Show();
//            //this.Hide();
//            //Cursor = Cursors.Default;
//            using (BorrowScreen borrowScreen = new BorrowScreen(this))
//            {
//                this.Hide();
//                borrowScreen.ShowDialog();
//                this.Show(); // show dashboard again when borrow closes
//            }
//        }

//        private void btnReserve_Click(object sender, EventArgs e)
//        {
//            ReservationController reservationController = new ReservationController();

//            if (Session.CurrentUserID <= 0)
//            {
//                MessageBox.Show("Error: No user logged in.");
//                return;
//            }

//            String todayDate = DateTime.Now.ToString("yyyy-MM-dd");
//            int uid = Session.CurrentUserID;
//            String ISBN = "";

//            try
//            {
//                ISBN = dataGridViewBooks.SelectedRows[0].Cells["ISBN"].Value.ToString();
//            }
//            catch (Exception ex)
//            {
//                MessageBox.Show("Please select a book to reserve.");
//                return;
//            }
//            MessageBox.Show("Reserving book with ISBN: " + ISBN + " for user ID: " + uid);
//            reservationController.ReserveBook(uid, ISBN, todayDate);
//            MessageBox.Show("Book reserved successfully!");
//        }

//        private void pictureBox1_Click(object sender, EventArgs e)
//        {

//        }
//    }
//}
