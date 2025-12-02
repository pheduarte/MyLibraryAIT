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
    public partial class Reports : Form
    {
        private StaffDashboard dashboard;
        public Reports(StaffDashboard dashboard)
        {
            InitializeComponent();
            this.dashboard = dashboard;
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

        private void Reports_Load(object sender, EventArgs e)
        {
            comboBoxReport.Items.Add("All books");
            comboBoxReport.Items.Add("All reserved books");
            comboBoxReport.Items.Add("Books available");
            comboBoxReport.Items.Add("Books borrowed");
            comboBoxReport.SelectedIndex = 0;
        }

        private void comboBoxReport_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                int reportType = comboBoxReport.SelectedIndex;
                GenerateReport(reportType);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message + "\n\n" + ex.StackTrace);
            }
        }
        private void GenerateReport (int reportType)
        {
            if (reportType == 0)
            {
                try
                {
                    ReservationController reservationController = new ReservationController();
                    dataGridView1.DataSource = reservationController.GetAllReserved();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("SQL Error: " + ex.Message + "\n\n" + ex.StackTrace);
                }
            }

            else if (reportType == 1)
            {
                try
                {
                    BookController bookController = new BookController();
                    dataGridView1.DataSource = bookController.GetAllBooks();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("SQL Error: " + ex.Message + "\n\n" + ex.StackTrace);
                }
            }

            else if (reportType == 1)
            {
                try
                {
                   BookController bookController = new BookController();
                    dataGridView1.DataSource = bookController.GetAllBooks();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("SQL Error: " + ex.Message + "\n\n" + ex.StackTrace);
                }
            }
            else if (reportType == 2)
            {
                try
                {
                    BookController bookController = new BookController();
                    var table = bookController.AllBorrowed();
                    dataGridView1.DataSource = table;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("SQL Error: " + ex.Message + "\n\n" + ex.StackTrace);
                }
            }
        }
    }
}
