using Model;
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
    public partial class StaffDashboard : Form
    {
        public StaffDashboard()
        {
            InitializeComponent();
   
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {

            //Session.Clear();
            //Login loginForm = new Login();
            //loginForm.Show();
            //this.Close();

            Session.Clear();
            this.Hide();

            Login loginForm = new Login();
            loginForm.FormClosed += (s, args) => this.Close(); // exit cleanly
            loginForm.Show();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            ManageAuthors manageAuthors = new ManageAuthors(this);
            manageAuthors.Show();
            this.Hide();

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            UserManagement userManagement = new UserManagement(this);
            userManagement.Show();
            this.Hide();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            BookManagement bookManagement = new BookManagement(this);
            bookManagement.Show();
            this.Hide();
        }

        private void StaffDashboard_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            Reports reports = new Reports(this);
            reports.Show();
            this.Hide();  // instead of Hide()
        }
    }
}
