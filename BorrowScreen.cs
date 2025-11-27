using Controller;
using Model;
using Model.DataSetBookTableAdapters;
using System;
using System.Data;
using System.Windows.Forms;
using static Model.DataSetBook;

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
            LoadBorrowed();

            label3.Text = "Logged user: " + Session.CurrentUserName + " - " + Session.CurrentUserID;
        }

        public void LoadBorrowed()
        {
            BorrowController borrowController = new BorrowController();
            var table = borrowController.BoooksToReturn(Session.CurrentUserID);

            if (table == null || table.Rows.Count == 0)
            {
                dataGridView1.DataSource = null;
                dataGridView1.Rows.Clear();
                //labelInfo.Text = "You currently have no borrowed books."; // optional
                return;
            }

            DataView view = new DataView(table);
            dataGridView1.DataSource = view;

            // Hide extra columns if needed
            dataGridView1.Columns["UID"].Visible = false;
            dataGridView1.Columns["ISBN"].Visible = false;
            dataGridView1.Columns["ActualReturnDate"].Visible = false;
            dataGridView1.Columns["LateFee"].Visible = false;

        }


        public void LoadBooks()
        {
            var adapter = new ViewBookAvailableTableAdapter();
            var table = adapter.GetData();
            dataGridView1.DataSource = table;

        }

        private void dataGridViewBooks_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnReserve_Click(object sender, EventArgs e)
        {
            Cursor.Current = Cursors.WaitCursor;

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
            
            reservationController.ReserveBook(uid, ISBN, todayDate);
            MessageBox.Show("Book reserved successfully!");

            Cursor.Current = Cursors.Default;
        }

        private void btnBorrow_Click(object sender, EventArgs e)
        {
            BorrowController borrowController = new BorrowController();

            if (Session.CurrentUserID <= 0)
            {
                MessageBox.Show("You must be logged in to borrow.");
                return;
            }

            var uid = Session.CurrentUserID;
            var isbn = "";

            try
            {
                isbn = dataGridViewBooks.SelectedRows[0].Cells["ISBN"].Value.ToString();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Please select a book to reserve.");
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
