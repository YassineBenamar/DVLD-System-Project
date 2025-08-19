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

namespace DVLD_Project.Applications.Release_Detained_License
{
    public partial class FrmReleaseDetainedLicenseApplication : Form
    {
        private int _LicenseID = -1;
        private clsDetainedLicense _DetainedLicense;
        public FrmReleaseDetainedLicenseApplication()
        {
            InitializeComponent();
        }
        public FrmReleaseDetainedLicenseApplication(int LicenseID)
        {
            InitializeComponent();
            _LicenseID = LicenseID;
            ctrDriverLicenseInfoWithFilter1.LoadLicenseInfo(LicenseID);
            ctrDriverLicenseInfoWithFilter1.FilterEnabled = false;
        }
        private void FrmReleaseDetainedLicenseApplication_Load(object sender, EventArgs e)
        {
            ctrDriverLicenseInfoWithFilter1.txtFilterValueFocus();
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
            if (!ctrDriverLicenseInfoWithFilter1.SelectedLicenseInfo.IsDetained)
            {
                MessageBox.Show("Selected License is not detained,Choose another One",
                    "Not allowed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            _FillDetainInfo();
            btnRlease.Enabled = true;
        }
        private void _FillDetainInfo()
        {

            lblDetainID.Text = ctrDriverLicenseInfoWithFilter1.SelectedLicenseInfo.DetainedInfo.DetainID.ToString();
            lblDetainDate.Text = ctrDriverLicenseInfoWithFilter1.SelectedLicenseInfo.DetainedInfo.DetainDate.ToShortDateString();
            lblCreatedBy.Text = ctrDriverLicenseInfoWithFilter1.SelectedLicenseInfo.DetainedInfo.CreatedUserInfo.UserName;

            lblAppFees.Text = clsAppTypes.FindApplicationTypes((int)clsApplication.
                enApplicationTypes.ReleaseDetainedDriving).ApplicationFees.ToString();

            lblFineFees.Text = ctrDriverLicenseInfoWithFilter1.SelectedLicenseInfo.DetainedInfo.FineFees.ToString();

            lblTotalFees.Text = (Convert.ToSingle(lblAppFees.Text) +
                Convert.ToSingle(lblFineFees.Text)).ToString();
        }

        private void btnRlease_Click(object sender, EventArgs e)
        {
           if( MessageBox.Show("Are you sure you want to release this detained License?",
                "Confirm", MessageBoxButtons.OKCancel, MessageBoxIcon.Question)==DialogResult.No)
            return;

            int ApplicationID = -1;
            bool IsReleased = ctrDriverLicenseInfoWithFilter1.SelectedLicenseInfo.
                ReleaseDetainedLicense(ref ApplicationID, clsGlobal.CurrentUser.UserID);

            lblRAppID.Text = ApplicationID.ToString();

           if(!IsReleased)

            {
                MessageBox.Show("Failed to Release Detained License", "Error", MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return;
            }

            MessageBox.Show("Detained License Released Successfully", "Detained License Released",
                MessageBoxButtons.OK, MessageBoxIcon.Information);

            btnRlease.Enabled = false;
            llShowNewLicense.Enabled = true;
            ctrDriverLicenseInfoWithFilter1.FilterEnabled = false;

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
    }
}
