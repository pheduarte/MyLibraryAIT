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
    public partial class UserManagement : Form
    {
        private StaffDashboard dashboard;
        LoginController loginController = new LoginController();

        public UserManagement(StaffDashboard dashboardForm)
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

        private void UserManagement_Load(object sender, EventArgs e)
        {
            RefreshUsers();

            comboLevel.Items.Add("Student");
            comboLevel.Items.Add("Supervisor");
            comboLevel.Items.Add("Admin");
            comboLevel.SelectedIndex = 0;

            comboBoxEditUserLevel.Items.Add("Student");
            comboBoxEditUserLevel.Items.Add("Supervisor");
            comboBoxEditUserLevel.Items.Add("Admin");
            comboBoxEditUserLevel.SelectedIndex = 0;
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            String userName = textUserName.Text.Trim();
            String password = textPassword.Text.Trim();
            int userLevel = comboLevel.SelectedIndex + 1;


            loginController.NewUser(userName, password, userLevel);

            textUserName.Text = "";
            textPassword.Text = "";

            RefreshUsers();
        }

        private void RefreshUsers()
        {
            dataGridUser.DataSource = loginController.GetUsers();

            dataGridUser.Columns["UID"].HeaderText = "User ID";
            dataGridUser.Columns["UserName"].HeaderText = "Username";
            dataGridUser.Columns["UserLevel"].HeaderText = "Level";
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dataGridUser.SelectedRows.Count > 0)
            {
                int userID = Convert.ToInt32(dataGridUser.SelectedRows[0].Cells["UID"].Value);
                loginController.DeleteUser(userID);
                MessageBox.Show("User deleted successfully.");
                RefreshUsers();
            }
            else
            {
                MessageBox.Show("Please select a user to delete.");
            }
        }

        private void dataGridUser_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dataGridUser.SelectedRows.Count > 0)
            {
                String newPassword = textBoxEditPassword.Text.Trim();

                int userID = Convert.ToInt32(dataGridUser.SelectedRows[0].Cells["UID"].Value);
                loginController.UpdatePassword(newPassword, userID);
                MessageBox.Show("Password updated successfully.");
                textBoxEditPassword.Text = "";
                RefreshUsers();
            }
            else
            {
                MessageBox.Show("Please select a user to edit.");
            }
        }

        private void btnEditUsername_Click(object sender, EventArgs e)
        {
            if (dataGridUser.SelectedRows.Count > 0)
            {
                String newUsername = textBoxEditUsername.Text.Trim();

                int userID = Convert.ToInt32(dataGridUser.SelectedRows[0].Cells["UID"].Value);
                loginController.UpdateUserName(newUsername, userID);
                MessageBox.Show("Username updated successfully.");
                textBoxEditUsername.Text = "";
                RefreshUsers();
            }
            else
            {
                MessageBox.Show("Please select a user to edit.");
            }
        }

        private void btnEditLevel_Click(object sender, EventArgs e)
        {
            int userLevel = comboBoxEditUserLevel.SelectedIndex + 1;

            if (dataGridUser.SelectedRows.Count > 0)
            {

                int userID = Convert.ToInt32(dataGridUser.SelectedRows[0].Cells["UID"].Value);
                loginController.UpdateUserLevel(userLevel, userID);
                MessageBox.Show("User permissions updated successfully.");
                comboBoxEditUserLevel.SelectedIndex = 0;
                RefreshUsers();
            }
            else
            {
                MessageBox.Show("Please select a user to edit.");
            }
        }

        private void comboBoxEditUserLevel_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
