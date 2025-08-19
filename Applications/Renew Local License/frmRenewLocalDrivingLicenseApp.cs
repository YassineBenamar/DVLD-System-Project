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

namespace DVLD_Project
{
    public partial class frmRenewLocalDrivingLicenseApp : Form
    {
        private int _NewLicenseID;
        public frmRenewLocalDrivingLicenseApp()
        {
            InitializeComponent();
        }

        private void frmRenewLocalDrivingLicenseApp_Load(object sender, EventArgs e)
        {
            ctrDriverLicenseInfoWithFilter1.txtFilterValueFocus();

            lblAppDate.Text = DateTime.Now.ToShortDateString();
            lblIssueDate.Text = lblAppDate.Text;

            lblAppFees.Text = clsAppTypes.FindApplicationTypes(
            (int)clsApplication.enApplicationTypes.RenewDriving).ApplicationFees.ToString();

            lblUserID.Text = clsGlobal.CurrentUser.UserName;

        }
        private void ctrDriverLicenseInfoWithFilter1_OnLicenseSelected(int obj)
        {
            int SelectedLicenseID = obj;
            lblOldLicenseID.Text = SelectedLicenseID.ToString();

            llShowLicenseHistory.Enabled = (SelectedLicenseID != -1);

            if(SelectedLicenseID==-1)
            {
                return;
            }

            lblExpDate.Text = DateTime.Now.AddYears(
               ctrDriverLicenseInfoWithFilter1.SelectedLicenseInfo.LicenseClassInfo.ValidityLength).ToShortDateString();

            lblLicenseFees.Text = ctrDriverLicenseInfoWithFilter1.
                SelectedLicenseInfo.LicenseClassInfo.ClassFees.ToString();

            float TotalFees = Convert.ToSingle(lblLicenseFees.Text) +
                Convert.ToSingle(lblAppFees.Text);

            lblTotalFees.Text = TotalFees.ToString();

            txtNotes.Text = ctrDriverLicenseInfoWithFilter1.SelectedLicenseInfo.Notes;

            if(!ctrDriverLicenseInfoWithFilter1.SelectedLicenseInfo.IsLicenseExpired())
            {
                MessageBox.Show("Selected License is not expired, it will expire on: " + lblExpDate.Text.ToString(),
                    "Not Allowed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                btnRenew.Enabled = false;
                return;           
            }

            if(!ctrDriverLicenseInfoWithFilter1.SelectedLicenseInfo.IsActive)
            {

                MessageBox.Show("Selected License is not Active, Choose another License",
                    "Not Allowed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                btnRenew.Enabled = false;
                return;
            }

            
        }
       
        private void btnRenew_Click(object sender, EventArgs e)
        {

            if (MessageBox.Show("Are you sure you want To Renew The License ?", "Confirm",
                MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.No)
            {
                return;
            }
                clsLicense NewLicense= ctrDriverLicenseInfoWithFilter1.SelectedLicenseInfo.RenewLicense(
                    txtNotes.Text.Trim(), clsGlobal.CurrentUser.UserID);

            if(NewLicense==null)
            {
                MessageBox.Show("Failed to renew the license", "Error", MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return;
            }

            lblRenewAppID.Text = NewLicense.ApplicationID.ToString();
            _NewLicenseID = NewLicense.LicenseID;
            lblNewLicenseID.Text = _NewLicenseID.ToString();

            MessageBox.Show("License Renewed Successfully with ID=" + NewLicense.LicenseID,
                      "License Issued", MessageBoxButtons.OK, MessageBoxIcon.Information);

            ctrDriverLicenseInfoWithFilter1.FilterEnabled = false;
            btnRenew.Enabled = false;
            llShowNewLicense.Enabled = true;
        }
        private void lblShowNewLicense_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmShowLicenseInfo frm = new frmShowLicenseInfo(_NewLicenseID);
            frm.ShowDialog();
        }

        private void llShowLicenseHistory_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmShowPersonLicenseHistory frm = new frmShowPersonLicenseHistory(
                ctrDriverLicenseInfoWithFilter1.SelectedLicenseInfo.DriverInfo.PersonID);
            frm.ShowDialog();
        }

        private void frmRenewLocalDrivingLicenseApp_Activated(object sender, EventArgs e)
        {
            ctrDriverLicenseInfoWithFilter1.txtFilterValueFocus();
        }

        private void ctrDriverLicenseInfoWithFilter1_Load(object sender, EventArgs e)
        {

        }
    }
}
