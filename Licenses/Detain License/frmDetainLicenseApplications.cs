using DVLD.Classes;
using DVLD_Business;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD_Project.Applications
{
    public partial class frmDetainLicenseApplications : Form
    {
        int _LicenseID = -1;
        int _DetainLicenseID = -1;
        public frmDetainLicenseApplications()
        {
            InitializeComponent();
        }

        private void frmDetainLicenseApplications_Load(object sender, EventArgs e)
        {
            ctrDriverLicenseInfoWithFilter1.txtFilterValueFocus();
            lblDetainDate.Text = DateTime.Now.ToShortDateString();
            lblCreatedBy.Text = clsGlobal.CurrentUser.UserName;
        }

        private void ctrDriverLicenseInfoWithFilter1_OnLicenseSelected(int obj)
        {
            int SelectedLicenseID = obj;
            _LicenseID = SelectedLicenseID;

            lblLicenseID.Text = _LicenseID.ToString();

            llShowLicenseHistory.Enabled = (_LicenseID != -1);

            if (_LicenseID == -1)
            {
                return;
            }

            if (ctrDriverLicenseInfoWithFilter1.SelectedLicenseInfo.IsDetained)
            {
                MessageBox.Show("Selected License already detained, Choose another one ",
                    "Not Allowed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            txtFinesFees.Focus();
            btnDetain.Enabled = true;
          
        }

        private void txtFinesFees_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(txtFinesFees.Text.Trim()))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtFinesFees, "Fees Cannot be empty!");
                return;
            }
            else
            {
                //e.Cancel = false;
                errorProvider1.SetError(txtFinesFees, null);
            }

            if (!clsValidation.IsNumber(txtFinesFees.Text))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtFinesFees, "Invalid Number.");
            }
            else
            {
                errorProvider1.SetError(txtFinesFees, null);
            };

        }

        private void txtFinesFees_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.Handled = !char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar);

        }

        private void btnDetain_Click(object sender, EventArgs e)
        {
            if (!this.ValidateChildren())
            {
                //Here we dont continue becuase the form is not valid
                MessageBox.Show("Some fileds are not valide!, put the mouse over the red icon(s) to see the erro", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtFinesFees.Focus();
                return;

            }

            if(MessageBox.Show("Are you sure you want to detain this License ?",
                "Confirm",MessageBoxButtons.OKCancel,MessageBoxIcon.Question)==DialogResult.No)
                return;

            _DetainLicenseID = ctrDriverLicenseInfoWithFilter1.SelectedLicenseInfo.
                DetainLicense(Convert.ToSingle(txtFinesFees.Text),clsGlobal.CurrentUser.UserID);

            if (_DetainLicenseID==-1)
            {
                MessageBox.Show("Failed To Detain License", "Error", MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return;
            }

            lblDetainID.Text = _DetainLicenseID.ToString();
            MessageBox.Show("License Detained Successfully with ID= " + _DetainLicenseID.ToString(),
                "License Detained", MessageBoxButtons.OK, MessageBoxIcon.Information);
            
            llShowNewLicense.Enabled = true;
            btnDetain.Enabled = false;
            ctrDriverLicenseInfoWithFilter1.FilterEnabled = false;
            txtFinesFees.Enabled = false;
        }

        private void llShowNewLicense_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmShowLicenseInfo frm = new frmShowLicenseInfo(_LicenseID);
            frm.ShowDialog();
        }

        private void llShowLicenseHistory_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        { 
            frmShowPersonLicenseHistory frm = new frmShowPersonLicenseHistory(
                ctrDriverLicenseInfoWithFilter1.SelectedLicenseInfo.DriverInfo.PersonID);
            frm.ShowDialog();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
