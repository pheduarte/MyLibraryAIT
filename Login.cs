using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Controller;

namespace MyView
{
    public partial class Login : Form
    {
        private LoginController loginController = new LoginController();
        
        public Login()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void textBox_username_TextChanged(object sender, EventArgs e)
        {
            
        }

        private void textBox_password_TextChanged(object sender, EventArgs e)
        {
            
        }

        private void button_login_Click(object sender, EventArgs e)
        {
            Cursor.Current = Cursors.WaitCursor;

            string username = textBox_username.Text;
            string password = textBox_password.Text;

            int? userId = loginController.GetUserIdByCredentials(username, password);

            if (!userId.HasValue)
            {
                MessageBox.Show("Invalid username or password");
                return;
            }

            var userLevel = loginController.GetUserLevel(username, password);

            UserSession.CurrentUserID = userId.Value;
            UserSession.CurrentUserName = username;
            UserSession.CurrentUserPassword = password;
            UserSession.CurrentUserLevel = userLevel;

            this.Hide();

            if (userLevel == 1)
            {
                var studentForm = new StudentDashboard();
                studentForm.FormClosed += (s, args) => this.Close();
                studentForm.Show();
            }
            else
            {
                var staffForm = new StaffDashboard();
                staffForm.FormClosed += (s, args) => this.Close();
                staffForm.Show();
            }

            Cursor.Current = Cursors.Default;
        }


        //private void button_login_Click(object sender, EventArgs e)
        //{
        //    Cursor.Current = Cursors.WaitCursor;

        //    String username = textBox_username.Text;
        //    String password = textBox_password.Text;

        //    int? userIdNullable = loginController.GetUserIdByCredentials(username, password);

        //    if (!userIdNullable.HasValue)
        //    {
        //        MessageBox.Show("Invalid username or password");
        //        return;
        //    }

        //    int userId = userIdNullable.Value;

        //    // Store for later use
        //    loginController.UserName = username;
        //    loginController.Password = password;

        //    var userLevel = loginController.GetUserLevel(username, password);

        //    Session.CurrentUserID = userId;
        //    Session.CurrentUserName = username;
        //    Session.CurrentUserPassword = password;
        //    Session.CurrentUserLevel = userLevel;

        //    //int userId = loginController.GetUserIdByCredentials(textBox_username.Text, textBox_password.Text).GetValueOrDefault();
        //    //var userLevel = loginController.GetUserLevel(loginController.UserName, loginController.Password);

        //    //Session.CurrentUserID = userId;
        //    //Session.CurrentUserName = textBox_username.Text;
        //    //Session.CurrentUserPassword = textBox_password.Text;
        //    //Session.CurrentUserLevel = userLevel;


        //    // Check if the user credentials are valid and open the appropriate dashboard according to user level
        //    if (loginController.IsValid(Session.CurrentUserName, Session.CurrentUserPassword))
        //    {
        //        this.Hide();

        //        if (userLevel == 1)
        //        {
        //            StudentDashboard studentDashBoard = new StudentDashboard();
        //            studentDashBoard.ShowDialog();
        //            this.Hide();
        //            return;

        //        }
        //        else
        //        {

        //            StaffDashboard adminDashboard = new StaffDashboard();
        //            adminDashboard.ShowDialog();
        //            this.Hide();
        //            return;
        //        }
        //    }
        //    else
        //    {
        //        MessageBox.Show("Invalid username or password");
        //    }

        //    Cursor.Current = Cursors.Default;
        //}


        //private async void button_login_Click(object sender, EventArgs e)
        //{
        //    Cursor = Cursors.WaitCursor;
        //    button_login.Enabled = false;

        //    string username = textBox_username.Text;
        //    string password = textBox_password.Text;

        //    try
        //    {
        //        // Run DB check on background thread
        //        var userIdNullable = await Task.Run(() =>
        //            loginController.GetUserIdByCredentials(username, password)
        //        );
        //        MessageBox.Show("UserID Returned: " + userIdNullable?.ToString());

        //        if (!userIdNullable.HasValue)
        //        {
        //            MessageBox.Show("Invalid username or password");
        //            return;
        //        }

        //        int userId = userIdNullable.Value;

        //        // Run user level lookup on background thread
        //        var userLevel = await Task.Run(() =>
        //            loginController.GetUserLevel(username, password)
        //        );

        //        // Save session
        //        Session.CurrentUserID = userId;
        //        Session.CurrentUserName = username;
        //        Session.CurrentUserPassword = password;
        //        Session.CurrentUserLevel = userLevel;

        //        bool isValid = await Task.Run(() =>
        //            loginController.IsValid(username, password)
        //        );

        //        if (!isValid)
        //        {
        //            MessageBox.Show("Invalid username or password");
        //            return;
        //        }



        //        if (userLevel == 1)
        //        {
        //            var studentDashboard = new StudentDashboard();
        //            studentDashboard.Show();
        //            this.Close();
        //        }
        //        else
        //        {
        //            var staffDashboard = new StaffDashboard();
        //            staffDashboard.Show();
        //            this.Close();
        //        }

        //        // Clean exit after dashboards close
        //    }
        //    catch (Exception ex)
        //    {
        //        MessageBox.Show("Login error: " + ex.Message);
        //    }
        //    finally
        //    {
        //        Cursor = Cursors.Default;
        //        button_login.Enabled = true;
        //    }
        //}

    }
}
