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
            txtPassword.UseSystemPasswordChar = true;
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

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (lstEntries.SelectedItem == null)
            {
                MessageBox.Show("Select an entry first.");
                return;
            }

            VaultEntry selected = (VaultEntry)lstEntries.SelectedItem;
            vault.RemoveEntry(selected);
            RefreshList();
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            RefreshList();
        }

        private void lstEntries_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lstEntries.SelectedItem is LoginEntry login)
            {
                txtTitle.Text = login.Title;
                txtUsername.Text = login.Username;
                txtPassword.Text = login.Password;
                txtUrl.Text = login.Url;
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (lstEntries.SelectedItem is LoginEntry login)
            {
                if (txtTitle.Text == "")
                {
                    MessageBox.Show("Title cannot be empty.");
                    return;
                }

                login.Title = txtTitle.Text;
                login.Username = txtUsername.Text;
                login.Password = txtPassword.Text;
                login.Url = txtUrl.Text;

                RefreshList();
            }
            else
            {
                MessageBox.Show("Select a login entry first.");
            }
        }

        private void chkShowPasswod_CheckedChanged(object sender, EventArgs e)
        {
            txtPassword.UseSystemPasswordChar = !chkShowPasswod.Checked;
        }
    }
}
