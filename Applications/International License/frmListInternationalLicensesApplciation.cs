using DVLD_Business;
using DVLD_Project.International;
using DVLD_Project.People;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD_Project
{
    public partial class frmListInternationalLicensesApplciation : Form
    {
        public frmListInternationalLicensesApplciation()
        {
            InitializeComponent();
        }
        private DataTable _dtAllInternationalLicenses;
        private void frmListInternationalLicensesApplciation_Load(object sender, EventArgs e)
        {
            cbFiltration.SelectedIndex = 0;

            _dtAllInternationalLicenses = clsInternationalLicense.GetAllInternationalLicenses();
            dgvAllInterApp.DataSource = _dtAllInternationalLicenses;
            txtReccords.Text = dgvAllInterApp.Rows.Count.ToString();

            if(dgvAllInterApp.Rows.Count>0)
            {
                dgvAllInterApp.Columns[0].HeaderText = "Int License ID";
                dgvAllInterApp.Columns[0].Width = 90;

                dgvAllInterApp.Columns[1].HeaderText = "Application ID";
                dgvAllInterApp.Columns[1].Width = 90;

                dgvAllInterApp.Columns[2].HeaderText = "DriverID";
                dgvAllInterApp.Columns[2].Width = 70;

                dgvAllInterApp.Columns[3].HeaderText = "L.License ID";
                dgvAllInterApp.Columns[3].Width = 80;

                dgvAllInterApp.Columns[4].HeaderText = "Issue Date";
                dgvAllInterApp.Columns[4].Width = 150;

                dgvAllInterApp.Columns[5].HeaderText = "Expiration Date";
                dgvAllInterApp.Columns[5].Width = 150;

                dgvAllInterApp.Columns[6].HeaderText = "Is Active";
                dgvAllInterApp.Columns[6].Width = 75;
            }
        }

        private void showPersonDetailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int ApplicationID = (int)dgvAllInterApp.CurrentRow.Cells[1].Value;
            clsApplication Application = clsApplication.FindByID(ApplicationID);

            frmPersonDetails frm = new frmPersonDetails(Application.PersonID);
            frm.ShowDialog();
        }

        private void showLicenseDetailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int InterLicenseID = (int)dgvAllInterApp.CurrentRow.Cells[0].Value;
            frmShowInternationalIcenseInfo frm = new frmShowInternationalIcenseInfo(InterLicenseID);
            frm.ShowDialog();
        }

        private void showPersonLicenseHistoryToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int ApplicationID = (int)dgvAllInterApp.CurrentRow.Cells[1].Value;
            clsApplication Application = clsApplication.FindByID(ApplicationID);

            frmShowPersonLicenseHistory frm = new frmShowPersonLicenseHistory(Application.PersonID);
            frm.ShowDialog();
        }

        private void txtFiltr_TextChanged(object sender, EventArgs e)
        {
            string FilterColumn = "";

            switch (cbFiltration.Text)
            {
                case "International License ID":
                    {
                        FilterColumn = "InternationalLicenseID";
                        break;
                    }

                case "Application ID":
                    {
                        FilterColumn = "ApplicationID";
                        break;
                    }

                case "Driver ID":
                    {
                        FilterColumn = "DriverID";
                        break;
                    }

                case "Local License ID":
                    {
                        FilterColumn = "IssuedUsingLocalLicenseID";
                        break;
                    }
               
                case "Is Active":
                    {
                        FilterColumn = "IsActive";
                        break;
                    }
                default:
                    {
                        FilterColumn = "None";
                        break;
                    }
            }

            if (txtFiltr.Text.Trim() == "" || FilterColumn == "None")
            {
                _dtAllInternationalLicenses.DefaultView.RowFilter = "";

                txtReccords.Text = dgvAllInterApp.Rows.Count.ToString();
                return;
            }

            _dtAllInternationalLicenses.DefaultView.RowFilter = string.Format("[{0}] = {1}", FilterColumn, txtFiltr.Text.Trim());
      
            txtReccords.Text = dgvAllInterApp.Rows.Count.ToString();

        }

        private void cbFiltration_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbFiltration.Text == "Is Active")
            {
                txtFiltr.Visible = false;
                cbIsActive.Visible = true;
                cbIsActive.Focus();
                cbIsActive.SelectedIndex = 0;
            }
            else
            {
                txtFiltr.Visible = (cbFiltration.Text != "None");
                cbIsActive.Visible = false;

                if (cbFiltration.Text == "None")
                {
                    txtFiltr.Enabled = false;
                }
                else
                    txtFiltr.Enabled = true;

                txtFiltr.Text = "";
                txtFiltr.Focus();
            }
        }

        private void txtFiltr_KeyPress(object sender, KeyPressEventArgs e)
        {
                e.Handled = !char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar);
            
        }

        private void cbIsActive_SelectedIndexChanged(object sender, EventArgs e)
        {
            string FilterColumn = "IsActive";
            string FilterValue = cbIsActive.Text;

            switch(FilterValue)
            {
                case "All":
                    break;

                case "Yes":
                    FilterValue = "1";
                    break;

                case "No":
                    FilterValue = "0";
                    break;
            }

            if (FilterValue == "All")
                _dtAllInternationalLicenses.DefaultView.RowFilter = "";
            else
                _dtAllInternationalLicenses.DefaultView.RowFilter = string.Format("[{0}] = {1}", FilterColumn, FilterValue);

            txtReccords.Text = _dtAllInternationalLicenses.Rows.Count.ToString();

        }

        private void btnAddNew_Click(object sender, EventArgs e)
        {
            frmNewInternationalLicenseApplication frm = new frmNewInternationalLicenseApplication();
            frm.ShowDialog();
            frmListInternationalLicensesApplciation_Load(null, null);
        }
    }
}
