using Controller;
using System;
using System.Data;
using System.Windows.Forms;

namespace MyView
{
    public partial class BorrowScreen : Form
    {
        private StudentDashboard dashboard;
        private BookController bookController = new BookController();
        private LoginController loginController;
        private ReservationController reservationController = new ReservationController();
        

        //private Login loggedUser = new Login();

        //private int currentUser = 0;
        public BorrowScreen(StudentDashboard dashboardForm)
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

        private void BorrowScreen_Load(object sender, EventArgs e)
        {
            LoadBooks();
            

            label3.Text = "Logged user: " + UserSession.CurrentUserName + " - " + UserSession.CurrentUserID;
        }

        public void LoadBorrowed()
        {
            BorrowController borrowController = new BorrowController();
            var borrowedBooks = borrowController.BoooksToReturn(UserSession.CurrentUserID);

            if (borrowedBooks == null || borrowedBooks.Count == 0)
            {
                dataGridView1.DataSource = null;
                dataGridView1.Rows.Clear();
                return;
            }

            // Bind directly to List<BookDTO>
            dataGridView1.DataSource = borrowedBooks;

            // Hide columns not useful for display
            if (dataGridView1.Columns.Contains("ISBN"))
                dataGridView1.Columns["ISBN"].Visible = false;

            if (dataGridView1.Columns.Contains("AuthorName"))
                dataGridView1.Columns["AuthorName"].HeaderText = "Author";

            if (dataGridView1.Columns.Contains("CategoryName"))
                dataGridView1.Columns["CategoryName"].HeaderText = "Category";

            if (dataGridView1.Columns.Contains("LanguageName"))
                dataGridView1.Columns["LanguageName"].HeaderText = "Language";
        }



        public void LoadBooks()
        {
            var availableBooks = bookController.AvailableForReservation();

            if (availableBooks == null || availableBooks.Count == 0)
            {
                dataGridViewBooks.DataSource = null;
                dataGridViewBooks.Rows.Clear();
                return;
            }

            dataGridViewBooks.DataSource = availableBooks;

            // Optional: clean up columns for UI
            if (dataGridViewBooks.Columns.Contains("ISBN"))
                dataGridViewBooks.Columns["ISBN"].Visible = false;

            if (dataGridViewBooks.Columns.Contains("AuthorName"))
                dataGridViewBooks.Columns["AuthorName"].HeaderText = "Author";

            if (dataGridViewBooks.Columns.Contains("CategoryName"))
                dataGridViewBooks.Columns["CategoryName"].HeaderText = "Category";

            if (dataGridViewBooks.Columns.Contains("LanguageName"))
                dataGridViewBooks.Columns["LanguageName"].HeaderText = "Language";

            dataGridViewBooks.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }


        private void dataGridViewBooks_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnReserve_Click(object sender, EventArgs e)
        {
            Cursor.Current = Cursors.WaitCursor;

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
            
            reservationController.ReserveBook(uid, ISBN, todayDate);
            MessageBox.Show("Book reserved successfully!");

            Cursor.Current = Cursors.Default;
        }

        private void btnBorrow_Click(object sender, EventArgs e)
        {
            BorrowController borrowController = new BorrowController();

            if (UserSession.CurrentUserID <= 0)
            {
                MessageBox.Show("You must be logged in to borrow.");
                return;
            }

            var uid = UserSession.CurrentUserID;
            var isbn = "";

            try
            {
                isbn = dataGridViewBooks.SelectedRows[0].Cells["ISBN"].Value.ToString();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Please select a book to borrow.");
                return;
            }

                String today = DateTime.Now.ToString("yyyy-MM-dd");


            // Check if book is already borrowed
            if (!borrowController.IsBookAvailable(isbn))
            {
                MessageBox.Show("This book is currently borrowed.");
                return;
            }   

            // If user reserved the book → remove reservation
            reservationController.CancelReservation(uid, isbn);

            // Borrow the book
            borrowController.BorrowBook(uid, isbn, today);
            MessageBox.Show("Book borrowed successfully!");

            LoadBooks(); // refresh the list
            LoadBorrowed();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("Select a book to return.");
                return;
            }

            int BID = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells["BID"].Value);

            BorrowController borrowController = new BorrowController();
            borrowController.ReturnBook(BID);

            MessageBox.Show("Book returned successfully!");

            LoadBooks();     // refresh available list
            LoadBorrowed();  // refresh borrowed list
        }
    }
}
