namespace MyView
{
    partial class UserManagement
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, falsse.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(UserManagement));
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.label1 = new System.Windows.Forms.Label();
            this.userName = new System.Windows.Forms.Label();
            this.password = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.textUserName = new System.Windows.Forms.TextBox();
            this.textPassword = new System.Windows.Forms.TextBox();
            this.comboLevel = new System.Windows.Forms.ComboBox();
            this.label3 = new System.Windows.Forms.Label();
            this.btnAdd = new System.Windows.Forms.Button();
            this.dataGridUser = new System.Windows.Forms.DataGridView();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnEdit = new System.Windows.Forms.Button();
            this.comboBoxEditUserLevel = new System.Windows.Forms.ComboBox();
            this.textBoxEditPassword = new System.Windows.Forms.TextBox();
            this.textBoxEditUsername = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.btnEditUsername = new System.Windows.Forms.Button();
            this.btnEditLevel = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridUser)).BeginInit();
            this.SuspendLayout();
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(1, 0);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(1750, 256);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 14;
            this.pictureBox1.TabStop = false;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(193, 293);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(142, 31);
            this.label1.TabIndex = 15;
            this.label1.Text = "New User";
            // 
            // userName
            // 
            this.userName.AutoSize = true;
            this.userName.Location = new System.Drawing.Point(31, 365);
            this.userName.Name = "userName";
            this.userName.Size = new System.Drawing.Size(128, 25);
            this.userName.TabIndex = 16;
            this.userName.Text = "User name: ";
            // 
            // password
            // 
            this.password.AutoSize = true;
            this.password.Location = new System.Drawing.Point(31, 414);
            this.password.Name = "password";
            this.password.Size = new System.Drawing.Size(112, 25);
            this.password.TabIndex = 17;
            this.password.Text = "Password:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(31, 470);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(114, 25);
            this.label2.TabIndex = 18;
            this.label2.Text = "User level:";
            // 
            // textUserName
            // 
            this.textUserName.Location = new System.Drawing.Point(165, 359);
            this.textUserName.Name = "textUserName";
            this.textUserName.Size = new System.Drawing.Size(378, 31);
            this.textUserName.TabIndex = 19;
            // 
            // textPassword
            // 
            this.textPassword.Location = new System.Drawing.Point(165, 411);
            this.textPassword.Name = "textPassword";
            this.textPassword.Size = new System.Drawing.Size(378, 31);
            this.textPassword.TabIndex = 20;
            // 
            // comboLevel
            // 
            this.comboLevel.FormattingEnabled = true;
            this.comboLevel.Location = new System.Drawing.Point(165, 467);
            this.comboLevel.Name = "comboLevel";
            this.comboLevel.Size = new System.Drawing.Size(378, 33);
            this.comboLevel.TabIndex = 21;
            this.comboLevel.SelectedIndexChanged += new System.EventHandler(this.comboBox1_SelectedIndexChanged);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(1134, 359);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(169, 31);
            this.label3.TabIndex = 22;
            this.label3.Text = "Delete User";
            // 
            // btnAdd
            // 
            this.btnAdd.Location = new System.Drawing.Point(225, 519);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(123, 45);
            this.btnAdd.TabIndex = 23;
            this.btnAdd.Text = "Add";
            this.btnAdd.UseVisualStyleBackColor = true;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // dataGridUser
            // 
            this.dataGridUser.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridUser.Location = new System.Drawing.Point(773, 429);
            this.dataGridUser.Name = "dataGridUser";
            this.dataGridUser.RowHeadersWidth = 82;
            this.dataGridUser.RowTemplate.Height = 33;
            this.dataGridUser.Size = new System.Drawing.Size(944, 434);
            this.dataGridUser.TabIndex = 24;
            this.dataGridUser.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridUser_CellContentClick);
            // 
            // btnDelete
            // 
            this.btnDelete.Location = new System.Drawing.Point(1140, 909);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(199, 39);
            this.btnDelete.TabIndex = 25;
            this.btnDelete.Text = "Delete Selected";
            this.btnDelete.UseVisualStyleBackColor = true;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // btnEdit
            // 
            this.btnEdit.Location = new System.Drawing.Point(599, 836);
            this.btnEdit.Name = "btnEdit";
            this.btnEdit.Size = new System.Drawing.Size(123, 45);
            this.btnEdit.TabIndex = 33;
            this.btnEdit.Text = "Change";
            this.btnEdit.UseVisualStyleBackColor = true;
            this.btnEdit.Click += new System.EventHandler(this.btnEdit_Click);
            // 
            // comboBoxEditUserLevel
            // 
            this.comboBoxEditUserLevel.FormattingEnabled = true;
            this.comboBoxEditUserLevel.Location = new System.Drawing.Point(199, 931);
            this.comboBoxEditUserLevel.Name = "comboBoxEditUserLevel";
            this.comboBoxEditUserLevel.Size = new System.Drawing.Size(378, 33);
            this.comboBoxEditUserLevel.TabIndex = 32;
            this.comboBoxEditUserLevel.SelectedIndexChanged += new System.EventHandler(this.comboBoxEditUserLevel_SelectedIndexChanged);
            // 
            // textBoxEditPassword
            // 
            this.textBoxEditPassword.Location = new System.Drawing.Point(199, 840);
            this.textBoxEditPassword.Name = "textBoxEditPassword";
            this.textBoxEditPassword.Size = new System.Drawing.Size(378, 31);
            this.textBoxEditPassword.TabIndex = 31;
            // 
            // textBoxEditUsername
            // 
            this.textBoxEditUsername.Location = new System.Drawing.Point(199, 746);
            this.textBoxEditUsername.Name = "textBoxEditUsername";
            this.textBoxEditUsername.Size = new System.Drawing.Size(378, 31);
            this.textBoxEditUsername.TabIndex = 30;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(31, 934);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(114, 25);
            this.label4.TabIndex = 29;
            this.label4.Text = "User level:";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(31, 846);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(158, 25);
            this.label5.TabIndex = 28;
            this.label5.Text = "New password:";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(31, 749);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(161, 25);
            this.label6.TabIndex = 27;
            this.label6.Text = "New username:";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(193, 677);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(135, 31);
            this.label7.TabIndex = 26;
            this.label7.Text = "Edit User";
            this.label7.Click += new System.EventHandler(this.label7_Click);
            // 
            // btnEditUsername
            // 
            this.btnEditUsername.Location = new System.Drawing.Point(599, 739);
            this.btnEditUsername.Name = "btnEditUsername";
            this.btnEditUsername.Size = new System.Drawing.Size(123, 45);
            this.btnEditUsername.TabIndex = 34;
            this.btnEditUsername.Text = "Change";
            this.btnEditUsername.UseVisualStyleBackColor = true;
            this.btnEditUsername.Click += new System.EventHandler(this.btnEditUsername_Click);
            // 
            // btnEditLevel
            // 
            this.btnEditLevel.Location = new System.Drawing.Point(599, 924);
            this.btnEditLevel.Name = "btnEditLevel";
            this.btnEditLevel.Size = new System.Drawing.Size(123, 45);
            this.btnEditLevel.TabIndex = 35;
            this.btnEditLevel.Text = "Change";
            this.btnEditLevel.UseVisualStyleBackColor = true;
            this.btnEditLevel.Click += new System.EventHandler(this.btnEditLevel_Click);
            // 
            // UserManagement
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1748, 1046);
            this.Controls.Add(this.btnEditLevel);
            this.Controls.Add(this.btnEditUsername);
            this.Controls.Add(this.btnEdit);
            this.Controls.Add(this.comboBoxEditUserLevel);
            this.Controls.Add(this.textBoxEditPassword);
            this.Controls.Add(this.textBoxEditUsername);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.btnDelete);
            this.Controls.Add(this.dataGridUser);
            this.Controls.Add(this.btnAdd);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.comboLevel);
            this.Controls.Add(this.textPassword);
            this.Controls.Add(this.textUserName);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.password);
            this.Controls.Add(this.userName);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.pictureBox1);
            this.Name = "UserManagement";
            this.Text = "UserManagement";
            this.Load += new System.EventHandler(this.UserManagement_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridUser)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label userName;
        private System.Windows.Forms.Label password;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox textUserName;
        private System.Windows.Forms.TextBox textPassword;
        private System.Windows.Forms.ComboBox comboLevel;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.DataGridView dataGridUser;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnEdit;
        private System.Windows.Forms.ComboBox comboBoxEditUserLevel;
        private System.Windows.Forms.TextBox textBoxEditPassword;
        private System.Windows.Forms.TextBox textBoxEditUsername;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Button btnEditUsername;
        private System.Windows.Forms.Button btnEditLevel;
    }
}