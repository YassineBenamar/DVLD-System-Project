using DVLD.Classes;
using DVLD_Business;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD_Project
{
    public partial class frmIssueDriverLicenseFirstTime : Form
    {
        private int _LocalDriveID;
        private clsLocalDriving _LocalDrive;
        public frmIssueDriverLicenseFirstTime(int LocalDriveID)
        {
            InitializeComponent();
            _LocalDriveID = LocalDriveID;
        }

        private void frmIssueDriverLicenseFirstTime_Load(object sender, EventArgs e)
        {
            txtNotes.Focus();
            _LocalDrive = clsLocalDriving.FindLocalDriveByLocalID(_LocalDriveID);

            if(_LocalDrive==null)
            {
                MessageBox.Show("No Application with ID=" + _LocalDriveID.ToString(), "Not Allowed",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
                return;
            }

            if(!_LocalDrive.PassedAllTests())
            {
                MessageBox.Show("Person should Pass all Tests First.", "Not Allowed", MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                this.Close();
                return;
            }

            int LicenseID = _LocalDrive.GetActiveLicenseID();

            if(LicenseID!=-1)
            {
                MessageBox.Show("Person already has license before with License ID= " + LicenseID.ToString(), "Not Allowed",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
                return;
            }

            ctrlDrivingLicenseApplicationInfo1.LoadLocalDrivingInfoByLDLA(_LocalDriveID);

        }
        
        private void btnIssue_Click(object sender, EventArgs e)
        {
            int LicenseID = _LocalDrive.IssueLicenseForTheFirstTime(txtNotes.Text.Trim(), clsGlobal.CurrentUser.UserID);

            if (LicenseID!=-1)
            {
                MessageBox.Show("License issued Successfully License ID = "+ LicenseID.ToString(), "Succeeded",
                    MessageBoxButtons.OK,MessageBoxIcon.Information);
                this.Close();
            }

            else
                MessageBox.Show("License was not issued","Failed",MessageBoxButtons.OK,MessageBoxIcon.Error);
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
