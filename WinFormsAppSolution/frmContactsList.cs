using ContactsBusinessLayer;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics.Contracts;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ContactsWinFormSolution
{
    public partial class frmContactsList : Form
    {
        public frmContactsList()
        {
            InitializeComponent();
        }

        private void _RefreshContactsList()
        {
            dgvAllContacts.DataSource = clsContact.GetAllContacts();
        }

        private void frmContactsList_Load(object sender, EventArgs e)
        {
            _RefreshContactsList();
        }

        private void dgvAllContacts_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            MessageBox.Show("ContactID: " + dgvAllContacts.CurrentRow.Cells[0].Value.ToString()
                   + "\n" + "First Name: " + dgvAllContacts.CurrentRow.Cells[1].Value.ToString()
                   + "\n" + "Last Name: " + dgvAllContacts.CurrentRow.Cells[2].Value.ToString()
                   + "\n" + "Email: " + dgvAllContacts.CurrentRow.Cells[3].Value.ToString()
                   + "\n" + "Phone: " + dgvAllContacts.CurrentRow.Cells[4].Value.ToString()
                   + "\n" + "Address: " + dgvAllContacts.CurrentRow.Cells[5].Value.ToString()
                   + "\n" + "Data of birth: " + dgvAllContacts.CurrentRow.Cells[6].Value.ToString()
                   + "\n" + "CountryID: " + dgvAllContacts.CurrentRow.Cells[7].Value.ToString()
                          + " - " + clsCountry.Find((int)dgvAllContacts.CurrentRow.Cells[7].Value).CountryName
                   + "\n" + "Image path: " + dgvAllContacts.CurrentRow.Cells[8].Value.ToString()
                   , "Show contact info");

        }

        private void btnAddNewContact_Click(object sender, EventArgs e)
        {
            frmAddNewContact frm = new frmAddNewContact(-1);
            frm.ShowDialog();
            _RefreshContactsList();
        }

        private void editToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmAddNewContact frm = new frmAddNewContact((int)dgvAllContacts.CurrentRow.Cells[0].Value);
            frm.ShowDialog();
            _RefreshContactsList();
        }

        private void deleteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show($"Are you sure you want to delete this contact {dgvAllContacts.CurrentRow.Cells[0].Value} ?", 
                                                  "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button2);

            if (result == DialogResult.Yes)
            {
                if (clsContact.DeleteContact((int)dgvAllContacts.CurrentRow.Cells[0].Value))
                {
                    MessageBox.Show("Contact deletec successfully!", "Done");
                    _RefreshContactsList();
                }
                else
                    MessageBox.Show("Failed to delete the contact!");
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

    }
}
