using DVLD.Classes;
using DVLD_Business;
using DVLD_Project.International;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD_Project
{
    public partial class frmNewInternationalLicenseApplication : Form
    {
        int _LicenseID = -1;
        int _InterLicenseID = -1;
        public frmNewInternationalLicenseApplication()
        {
            InitializeComponent();
        }

        private void frmNewInternationalLicenseApplication_Load(object sender, EventArgs e)
        {
            lblAppDate.Text = DateTime.Now.ToShortDateString();
            lblIssueDate.Text = DateTime.Now.ToShortDateString();
            lblExpDate.Text = DateTime.Now.AddYears(1).ToShortDateString();
            lblUserID.Text = clsGlobal.CurrentUser.UserName;

            lblFees.Text = clsAppTypes.FindApplicationTypes(
                (int)clsApplication.enApplicationTypes.NewInternational).ApplicationFees.ToString();

        }

        private void ctrDriverLicenseInfoWithFilter1_OnLicenseSelected(int obj)
        {
            int SelectedLicenseID = obj;
            _LicenseID = SelectedLicenseID;
            lblLocalLicenseID.Text = SelectedLicenseID.ToString();

            llShowLicenseHistory.Enabled = (SelectedLicenseID != -1);

            clsLicense _License = clsLicense.FindLicenseByID(SelectedLicenseID);

            if(_License==null)
            {
                MessageBox.Show("There is no License with ID=" + SelectedLicenseID,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (ctrDriverLicenseInfoWithFilter1.SelectedLicenseInfo.LicenseClassID != 3)
            {
                MessageBox.Show("Selected License should be Class 3, Selected Another one",
                "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                btnIssue.Enabled = false;
                return;
            }

            int ActiveInternationalLicenseID = clsInternationalLicense.GetActiveInterLicenseIDByDriverID(_License.DriverID);

                if (ActiveInternationalLicenseID!=-1)
            {
                MessageBox.Show("Person Already have an active International License with ID "+ActiveInternationalLicenseID.ToString(),
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                llShowLicensesInfo.Enabled = true;
                _InterLicenseID = ActiveInternationalLicenseID;
                btnIssue.Enabled = false;
                return;
            }

            btnIssue.Enabled = true;
            
        }

        private void ctrDriverLicenseInfoWithFilter1_Load(object sender, EventArgs e)
        {

        }
        private void btnIssue_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure you want to Issue the License?",
                  "Confirm", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.No)
                return;

            clsInternationalLicense _InternationalLicense = new clsInternationalLicense();

            _InternationalLicense.PersonID = ctrDriverLicenseInfoWithFilter1.SelectedLicenseInfo.DriverInfo.PersonID;
            _InternationalLicense.ApplicationDate = DateTime.Now;
            _InternationalLicense.ApplicationStatus = clsApplication.enApplicationStatus.Completed;
            _InternationalLicense.LastStatusDate = DateTime.Now;
            _InternationalLicense.PaidFees = clsAppTypes.FindApplicationTypes((int)clsApplication.enApplicationTypes.NewInternational).ApplicationFees;
            _InternationalLicense.CreatedByUserID = clsGlobal.CurrentUser.UserID;

            _InternationalLicense.DriverID = ctrDriverLicenseInfoWithFilter1.SelectedLicenseInfo.DriverID;
            _InternationalLicense.IssuedLocalLicenseID = _LicenseID;
            _InternationalLicense.IssueDate = DateTime.Now;
            _InternationalLicense.ExpirationDate = DateTime.Now.AddYears(1);
            _InternationalLicense.UserID = clsGlobal.CurrentUser.UserID;


            if (!_InternationalLicense.Save())
            {
                MessageBox.Show("International License Failed",
             "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                llShowLicensesInfo.Enabled = false;
                btnIssue.Enabled = false;
                return;
            }

            lblInterAppID.Text = _InternationalLicense.ApplicationID.ToString();
            lblInterLicenseID.Text = _InternationalLicense.InternationalLicenseID.ToString();
            _InterLicenseID = _InternationalLicense.InternationalLicenseID;

            MessageBox.Show("International License Issued Successfully with ID="+_InternationalLicense.InternationalLicenseID,
             "License Issued", MessageBoxButtons.OK, MessageBoxIcon.Information);

            btnIssue.Enabled = false;
            ctrDriverLicenseInfoWithFilter1.FilterEnabled = false;
            llShowLicensesInfo.Enabled = true;

            
        }
        private void llShowLicensesInfo_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            
            frmShowInternationalIcenseInfo frm = new frmShowInternationalIcenseInfo(_InterLicenseID);
            frm.ShowDialog();
                
        }

        private void llShowLicenseHistory_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmShowPersonLicenseHistory frm = new frmShowPersonLicenseHistory(ctrDriverLicenseInfoWithFilter1.SelectedLicenseInfo.DriverInfo.PersonID);
            frm.ShowDialog();

            ctrDriverLicenseInfoWithFilter1.txtFilterValueFocus();
        }

        private void frmNewInternationalLicenseApplication_Activated(object sender, EventArgs e)
        {
            ctrDriverLicenseInfoWithFilter1.txtFilterValueFocus();
        }
    }
}
