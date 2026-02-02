using System;
using System.Collections.Generic;
using System.Windows.Forms;
using System.Windows.Forms.VisualStyles;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace CarMaintenance
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            MaintenanceEntry.Load();
            DisplayAllEntries();
        }

        private void DisplayAllEntries(List<MaintenanceEntry> entries = null)
        {
            dataGridViewAll.Rows.Clear();
            List<MaintenanceEntry> all = entries ?? MaintenanceEntry.GetAllEntries();
            foreach (var entry in all)
            {
                dataGridViewAll.Rows.Add(entry.ID, entry.Date.ToShortDateString(), entry.Kilometers, entry.Activity,
                                         entry.Materials, entry.Company, entry.CompanyPhone,
                                         entry.CompanyEmail, entry.NextVisitKm, entry.Comments);
            }
        }

        private void buttonSave_Click(object sender, EventArgs e)
        {
            if (!DateTime.TryParse(textBoxDate.Text, out DateTime date))
            {
                MessageBox.Show("Enter the correct Data");
                return;
            }
            if (!int.TryParse(textBoxKm.Text, out int km))
            {
                MessageBox.Show("Enter the correct Kilometers");
                return;
            }
            if (string.IsNullOrWhiteSpace(textBoxActivity.Text))
            {
                MessageBox.Show("The 'Activity' field cannot be empty");
                return;
            }
            if (string.IsNullOrWhiteSpace(textBoxMaterials.Text))
            {
                MessageBox.Show("The 'Materials' field cannot be empty");
                return;
            }
            if (string.IsNullOrWhiteSpace(textBoxCompany.Text))
            {
                MessageBox.Show("The 'Company' field cannot be empty");
                return;
            }
            if (string.IsNullOrWhiteSpace(textBoxPhone.Text))
            {
                MessageBox.Show("The 'Phone' field cannot be empty");
                return;
            }
            if (string.IsNullOrWhiteSpace(textBoxEmail.Text))
            {
                MessageBox.Show("The 'Email' field cannot be empty");
                return;
            }
            if (string.IsNullOrWhiteSpace(textBoxNextVisit.Text))
            {
                MessageBox.Show("The 'Next Visit' field cannot be empty");
                return;
            }
            string materials = textBoxMaterials.Text;
            string company = textBoxCompany.Text;
            string phone = textBoxPhone.Text;
            string email = textBoxEmail.Text;
            int nextVisit = int.TryParse(textBoxNextVisit.Text, out int nv) ? nv : 0;
            string comments = textBoxComments.Text;

            MaintenanceEntry entry;
            if (string.IsNullOrEmpty(textBoxID.Text))
            {
                entry = new MaintenanceEntry(date, km, textBoxActivity.Text, materials, company, phone, email, nextVisit, comments);
                textBoxID.Text = entry.ID.ToString();
            }
            else
            {
                entry = MaintenanceEntry.GetByID(int.Parse(textBoxID.Text));
                entry.Date = date;
                entry.Kilometers = km;
                entry.Activity = textBoxActivity.Text;
                entry.Materials = materials;
                entry.Company = company;
                entry.CompanyPhone = phone;
                entry.CompanyEmail = email;
                entry.NextVisitKm = nextVisit;
                entry.Comments = comments;
            }

            MaintenanceEntry.SaveAll();
            DisplayAllEntries();
        }

        private void buttonNew_Click(object sender, EventArgs e)
        {
            textBoxID.Text = "";
            textBoxDate.Text = "";
            textBoxKm.Text = "";
            textBoxActivity.Text = "";
            textBoxMaterials.Text = "";
            textBoxCompany.Text = "";
            textBoxPhone.Text = "";
            textBoxEmail.Text = "";
            textBoxNextVisit.Text = "";
            textBoxComments.Text = "";
        }

        private void buttonDelete_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(textBoxID.Text)) return;
            int id = int.Parse(textBoxID.Text);
            MaintenanceEntry.RemoveByID(id);
            MaintenanceEntry.SaveAll();
            DisplayAllEntries();
            buttonNew_Click(sender, e);
        }

        private void dataGridViewAll_RowEnter(object sender, DataGridViewCellEventArgs e)
        {
            if (dataGridViewAll.Rows.Count == 0) return;
            if (dataGridViewAll.Rows[e.RowIndex].Cells[0].Value == null) return;
            int id = int.Parse(dataGridViewAll.Rows[e.RowIndex].Cells[0].Value.ToString());
            var entry = MaintenanceEntry.GetByID(id);
            if (entry == null) return;

            textBoxID.Text = entry.ID.ToString();
            textBoxDate.Text = entry.Date.ToShortDateString();
            textBoxKm.Text = entry.Kilometers.ToString();
            textBoxActivity.Text = entry.Activity;
            textBoxMaterials.Text = entry.Materials;
            textBoxCompany.Text = entry.Company;
            textBoxPhone.Text = entry.CompanyPhone;
            textBoxEmail.Text = entry.CompanyEmail;
            textBoxNextVisit.Text = entry.NextVisitKm.ToString();
            textBoxComments.Text = entry.Comments;
        }

        private void buttonFilter_Click(object sender, EventArgs e)
        {
            string activity = textBoxFilter.Text;
            if (string.IsNullOrWhiteSpace(activity))
            {
                DisplayAllEntries();
            }
            else
            {
                DisplayAllEntries(MaintenanceEntry.FilterByActivity(activity));
            }
        }
    }
}
