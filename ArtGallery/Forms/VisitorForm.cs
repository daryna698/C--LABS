using ArtGallery.Models;
using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace ArtGallery.Forms
{
    public partial class VisitorForm : Form
    {
        private readonly List<Visitor> visitors;

        public VisitorForm(List<Visitor> visitors)
        {
            InitializeComponent();
            this.visitors = visitors;
            RefreshGrid();
        }

        private void btnAddVisitor_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text) || !IsValidEmail(txtEmail.Text))
            {
                MessageBox.Show("Будь ласка, заповніть ім'я та введіть коректну адресу Email.", "Помилка валідації", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            var visitor = new Visitor
            {
                Name = txtName.Text,
                Email = txtEmail.Text,
                VisitDate = dtpVisitDate.Value,
                Feedback = txtFeedback.Text
            };
            this.visitors.Add(visitor);
            RefreshGrid();
            ClearForm();
        }

        private bool IsValidEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email)) return false;
            try { var addr = new System.Net.Mail.MailAddress(email); return addr.Address == email; }
            catch { return false; }
        }

        private void RefreshGrid() { dgvVisitors.DataSource = null; dgvVisitors.DataSource = this.visitors; }
        private void ClearForm() { txtName.Clear(); txtEmail.Clear(); txtFeedback.Clear(); dtpVisitDate.Value = DateTime.Today; }
    }
}