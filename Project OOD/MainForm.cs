using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Project_OOD
{
    public partial class MainForm : Form
    {
        private Vault vault = new Vault();

        public MainForm()
        {
            InitializeComponent();
        }

        private void RefreshList()
        {
            lstEntries.Items.Clear();

            foreach (VaultEntry entry in vault.Search(txtSearch.Text))
            {
                lstEntries.Items.Add(entry);
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (txtTitle.Text == "")
            {
                MessageBox.Show("Title cannot be empty.");
                return;
            }

            LoginEntry entry = new LoginEntry(txtTitle.Text, txtUsername.Text, txtPassword.Text, txtUrl.Text);
            vault.AddEntry(entry);

            RefreshList();

            txtTitle.Clear();
            txtUsername.Clear();
            txtPassword.Clear();
            txtUrl.Clear();
        }
    }
}
