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
using static DVLD_Business.clsLicense;

namespace DVLD_Project.Applications
{
    public partial class frmReplaceLostOrDamagedLicenseApp : Form
    {
        private int _LicenseID;
        public frmReplaceLostOrDamagedLicenseApp()
        {
            InitializeComponent();
        }

        private void frmReplaceLostOrDamagedLicenseApp_Load(object sender, EventArgs e)
        {
            lblAppDate.Text = DateTime.Now.ToShortDateString();

            lblUserID.Text = clsGlobal.CurrentUser.UserName;

            rbDamagedLicense.Checked = true;
            lblAppFees.Text = clsAppTypes.FindApplicationTypes(_GetApplicationTypeID()).ApplicationFees.ToString();

        }
        private int _GetApplicationTypeID()
        {
            if (rbDamagedLicense.Checked)
                return (int)clsApplication.enApplicationTypes.ReplaceDamageDriving;
             else
                return (int)clsApplication.enApplicationTypes.ReplaceLostDriving;
        }
        private enIssueReason _GetIssueReason()
        {
         
            if (rbDamagedLicense.Checked)
            {
                return enIssueReason.DamagedReplace;
            }
            else
            {
                return enIssueReason.LostReplace;
            }
        }
        private void _FeeAndTitlesForReplace(RadioButton rb)
        {

            if (rbDamagedLicense.Checked)
            {
                lblTitle.Text = "Replacment for Damaged License";
                this.Text = lblTitle.Text;
            }
            else
            {
                lblTitle.Text = "Replacment for Lost License";
                this.Text = lblTitle.Text;
            }

            lblAppFees.Text = clsAppTypes.FindApplicationTypes(_GetApplicationTypeID()).ApplicationFees.ToString();

        }
        private void ctrDriverLicenseInfoWithFilter1_OnLicenseSelected(int obj)
        {
            int SelectedLicenseID = obj;
            lblOldLicenseID.Text = SelectedLicenseID.ToString();
            llShowLicenseHistory.Enabled = (SelectedLicenseID != -1);

            if (SelectedLicenseID==-1)
            {
                return;
            }
           
            if(!ctrDriverLicenseInfoWithFilter1.SelectedLicenseInfo.IsActive)
            {

                MessageBox.Show("Selected License Is Not Active,Choose an Active License"
                    , "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                btnReplace.Enabled = false;
                return;
            }

            btnReplace.Enabled = true;
        }

        private void btnReplace_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure you want to Issue a Replacement for the License?",
                "Confirm", MessageBoxButtons.OKCancel, MessageBoxIcon.Question)
                  == DialogResult.No)
                return;

            clsLicense _NewLicense = ctrDriverLicenseInfoWithFilter1.SelectedLicenseInfo.
                ReplaceLicense(_GetIssueReason(), clsGlobal.CurrentUser.UserID);

            if (_NewLicense == null)
            {
                MessageBox.Show("Failed to issue a replacment for this License, " ,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
               
            }

            lblLicenseReplaceAppID.Text = _NewLicense.ApplicationID.ToString();
            _LicenseID = _NewLicense.LicenseID;

            lblReplacedLicenseID.Text = _LicenseID.ToString();
            MessageBox.Show("License Replaced Successfully with ID= " + _NewLicense.LicenseID.ToString(),
                  "License Issued", MessageBoxButtons.OK, MessageBoxIcon.Information);

            btnReplace.Enabled = false;
            gbReplacment.Enabled = false;
            ctrDriverLicenseInfoWithFilter1.FilterEnabled = false;
            llShowNewLicense.Enabled = true;

        }

        private void ctrDriverLicenseInfoWithFilter1_Load(object sender, EventArgs e)
        {

        }

        private void DamagedOrLosed(object sender, EventArgs e)
        {
            _FeeAndTitlesForReplace((RadioButton)sender);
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

        private void frmReplaceLostOrDamagedLicenseApp_Activated(object sender, EventArgs e)
        {
            ctrDriverLicenseInfoWithFilter1.txtFilterValueFocus();
        }
    }
}
