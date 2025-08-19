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
    public partial class ctrlDrivingLicenseApplicationInfo : UserControl
    {  
        private clsLocalDriving _LocalDrive;
        private int _LocalDriveID = -1;
        public int LocalDriveID
        {
           get { return _LocalDriveID; }
        }
        public ctrlDrivingLicenseApplicationInfo()
        {
            InitializeComponent();
        }
        private void _ResetLocalDrivingLicenseInfo()
        {
            _LocalDriveID = -1;
            lblLicenseClass.Text = "???";
            lblPassedTests.Text = "???";
            ctrApplicationBasicInfo1.ResetApplicationInfo();
        }

        private void _FillLocalDrivingLicense()
        {
            lblLDLAppID.Text = _LocalDrive.LocalDrivingID.ToString();
            lblLicenseClass.Text = _LocalDrive.ClassInfo.ClassName;
            lblPassedTests.Text = clsLocalDriving.GetPassedTestCount(_LocalDrive.LocalDrivingID).ToString() + "/3";
            ctrApplicationBasicInfo1.LoadApplicationByID(_LocalDrive.ApplicationID);
        }
        public void LoadLocalDrivingInfoByLDLA(int LocalDriveID)
        {
            _LocalDrive = clsLocalDriving.FindLocalDriveByLocalID(LocalDriveID);
            if(_LocalDrive==null)
            {
                _ResetLocalDrivingLicenseInfo();
                MessageBox.Show("There is no Local Drive with ID: " + LocalDriveID,
                    "Not Found", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            _FillLocalDrivingLicense();

        }
        public void LoadLocalDrivingInfoByApplicationID(int Application)
        {
            _LocalDrive = clsLocalDriving.FIndLocalDriveByApplicationID(Application);
            if(_LocalDrive==null)
            {
                _ResetLocalDrivingLicenseInfo();
                MessageBox.Show("There is no Local Drive ID with " + LocalDriveID,
                    "Not Found", MessageBoxButtons.OK, MessageBoxIcon.Error);

                return;
            }
            _FillLocalDrivingLicense();
        }
        private void ctrApplicationBasicInfo_Load(object sender, EventArgs e)
        {

        }

    }
}
