using DVLD_Business;
using DVLD_Project.Properties;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static DVLD_Business.clsTestTypes;

namespace DVLD_Project
{
    public partial class ctrSecheduledTest : UserControl
    {
        private int _LocalDriveID = -1;
        private int _TestAppointID = -1;
        private int _TestID;
        private clsTestTypes.enTestType _TestTypeID = clsTestTypes.enTestType.VisionTest;

        private clsLocalDriving _LocalDrive;
        private clsTestAppointment _TestAppoint;
        public clsTestTypes.enTestType TestTypeID
        {
            get
            {
                return _TestTypeID;
            }
            set
            {
                _TestTypeID = value;

                switch (TestTypeID)
                {
                    case clsTestTypes.enTestType.VisionTest:
                        gbTestType.Text = "Vision Test";
                        pbTestType.Image = Resources.Vision_512;
                        break;

                    case clsTestTypes.enTestType.WrittenTest:
                        gbTestType.Text = "Written Test";
                        pbTestType.Image = Resources.Written_Test_512;
                        break;

                    case clsTestTypes.enTestType.StreetTest:
                        gbTestType.Text = "Street Test";
                        pbTestType.Image = Resources.driving_test_512;
                        break;
                }
            }
        }
        public int TestAppointmentID
        {
         get
            {
                return _TestAppointID;
            }
           
        }
        public int TestID
        {
            get
            {
                return _TestID;
            }
        }
        public ctrSecheduledTest()
        {
            InitializeComponent();
        }
        public void LoadInfo(int AppointID)
        {
            _TestAppointID = AppointID;
            _TestAppoint = clsTestAppointment.FindTestAppointmentByID(_TestAppointID);

            if (_TestAppoint == null)
            {
                MessageBox.Show("Error: No Appointment ID = " + _TestAppointID.ToString(), "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                _TestAppointID = -1;
                return;
            }
            _TestID = _TestAppoint.TestID;

            _LocalDriveID = _TestAppoint.LocalDrivingID;
            _LocalDrive = clsLocalDriving.FindLocalDriveByLocalID(_LocalDriveID);

            if(_LocalDrive==null)
            {
                MessageBox.Show("Error : No Local Driving Applicaton With ID = "+ _LocalDriveID.ToString(), "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                
                return;
            }

            lblLDLAppID.Text = _LocalDrive.LocalDrivingID.ToString();
            lblLicenseClass.Text = _LocalDrive.ClassInfo.ClassName;
            lblApplicant.Text = _LocalDrive.FullName;
            lblTrials.Text = _LocalDrive.TotalTrialsPerTest((int)_TestTypeID).ToString();

            lblFees.Text = _TestAppoint.Fees.ToString();
            lblDate.Text = _TestAppoint.AppointmentDate.ToShortDateString();
            lblTestID.Text = (_TestAppoint.TestID==-1)? "Not Taken Yet":_TestAppoint.TestID.ToString();
            
        } 
        private void ctrSecheduledTest_Load(object sender, EventArgs e)
        {

        }
    }
}
