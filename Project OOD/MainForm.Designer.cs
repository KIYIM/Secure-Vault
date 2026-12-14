namespace Project_OOD
{
    partial class MainForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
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
            txtSearch = new TextBox();
            lstEntries = new ListBox();
            btnAdd = new Button();
            btnEdit = new Button();
            btnDelete = new Button();
            label1 = new Label();
            txtTitle = new TextBox();
            txtUsername = new TextBox();
            label2 = new Label();
            txtPassword = new TextBox();
            label3 = new Label();
            txtUrl = new TextBox();
            label4 = new Label();
            chkShowPasswod = new CheckBox();
            SuspendLayout();
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(12, 12);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(189, 23);
            txtSearch.TabIndex = 0;
            txtSearch.TextChanged += txtSearch_TextChanged;
            // 
            // lstEntries
            // 
            lstEntries.FormattingEnabled = true;
            lstEntries.Location = new Point(12, 39);
            lstEntries.Name = "lstEntries";
            lstEntries.Size = new Size(189, 274);
            lstEntries.TabIndex = 1;
            lstEntries.SelectedIndexChanged += lstEntries_SelectedIndexChanged;
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(12, 319);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(59, 23);
            btnAdd.TabIndex = 2;
            btnAdd.Text = "Add";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            // 
            // btnEdit
            // 
            btnEdit.Location = new Point(77, 319);
            btnEdit.Name = "btnEdit";
            btnEdit.Size = new Size(59, 23);
            btnEdit.TabIndex = 3;
            btnEdit.Text = "Edit";
            btnEdit.UseVisualStyleBackColor = true;
            btnEdit.Click += btnEdit_Click;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(142, 319);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(59, 23);
            btnDelete.TabIndex = 4;
            btnDelete.Text = "Delete";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(567, 98);
            label1.Name = "label1";
            label1.Size = new Size(33, 15);
            label1.TabIndex = 5;
            label1.Text = "Title:";
            // 
            // txtTitle
            // 
            txtTitle.Location = new Point(606, 95);
            txtTitle.Name = "txtTitle";
            txtTitle.Size = new Size(169, 23);
            txtTitle.TabIndex = 6;
            // 
            // txtUsername
            // 
            txtUsername.Location = new Point(606, 124);
            txtUsername.Name = "txtUsername";
            txtUsername.Size = new Size(166, 23);
            txtUsername.TabIndex = 8;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(537, 124);
            label2.Name = "label2";
            label2.Size = new Size(63, 15);
            label2.TabIndex = 7;
            label2.Text = "Username:";
            // 
            // txtPassword
            // 
            txtPassword.Location = new Point(606, 153);
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new Size(166, 23);
            txtPassword.TabIndex = 10;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(540, 153);
            label3.Name = "label3";
            label3.Size = new Size(60, 15);
            label3.TabIndex = 9;
            label3.Text = "Password:";
            // 
            // txtUrl
            // 
            txtUrl.Location = new Point(606, 207);
            txtUrl.Name = "txtUrl";
            txtUrl.Size = new Size(166, 23);
            txtUrl.TabIndex = 12;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(569, 211);
            label4.Name = "label4";
            label4.Size = new Size(31, 15);
            label4.TabIndex = 11;
            label4.Text = "URL:";
            // 
            // chkShowPasswod
            // 
            chkShowPasswod.AutoSize = true;
            chkShowPasswod.Location = new Point(606, 182);
            chkShowPasswod.Name = "chkShowPasswod";
            chkShowPasswod.Size = new Size(108, 19);
            chkShowPasswod.TabIndex = 13;
            chkShowPasswod.Text = "Show password";
            chkShowPasswod.UseVisualStyleBackColor = true;
            chkShowPasswod.CheckedChanged += chkShowPasswod_CheckedChanged;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(784, 411);
            Controls.Add(chkShowPasswod);
            Controls.Add(txtUrl);
            Controls.Add(label4);
            Controls.Add(txtPassword);
            Controls.Add(label3);
            Controls.Add(txtUsername);
            Controls.Add(label2);
            Controls.Add(txtTitle);
            Controls.Add(label1);
            Controls.Add(btnDelete);
            Controls.Add(btnEdit);
            Controls.Add(btnAdd);
            Controls.Add(lstEntries);
            Controls.Add(txtSearch);
            Name = "MainForm";
            Text = "SecureVault";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtSearch;
        private ListBox lstEntries;
        private Button btnAdd;
        private Button btnEdit;
        private Button btnDelete;
        private Label label1;
        private TextBox txtTitle;
        private TextBox txtUsername;
        private Label label2;
        private TextBox txtPassword;
        private Label label3;
        private TextBox txtUrl;
        private Label label4;
        private CheckBox chkShowPasswod;
    }
}