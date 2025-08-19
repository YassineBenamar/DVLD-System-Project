using DVLD.Classes;
using DVLD_Business;
using DVLD_Project.Properties;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.DirectoryServices.ActiveDirectory;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static DVLD_Business.clsTestTypes;

namespace DVLD_Project
{
    public partial class ctrScheduleTest : UserControl
    {
        public enum enMode { AddNew = 0, Update = 1 };
        private enMode _Mode = enMode.AddNew;
        public enum enCreationMode { FirstTimeSchedule=0,RetakeTestSchedule=1};
        private enCreationMode _CreationMode = enCreationMode.FirstTimeSchedule;

        private clsLocalDriving _LocalDrive;
        private clsTestAppointment _TestAppoint;
        private clsTestTypes.enTestType _TestTypeID = clsTestTypes.enTestType.VisionTest;

        private int _LocalDriveID = -1;
        private int _TestAppoinID = -1;

        public clsTestTypes.enTestType TestTypeID
        {
            get
            {
                return _TestTypeID;

            }
            set
            {
                _TestTypeID = value;

                switch (_TestTypeID)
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
        public ctrScheduleTest()
        {
            InitializeComponent();
        }

        public void LoadInfo(int LocalDriveID,int AppointID=-1)
        {
            if (AppointID == -1)
            {
                _Mode = enMode.AddNew;
            }
            else
                _Mode = enMode.Update;

            _LocalDriveID = LocalDriveID;
            _TestAppoinID = AppointID;

            _LocalDrive = clsLocalDriving.FindLocalDriveByLocalID(_LocalDriveID);

            if(_LocalDrive ==null)
            {
                MessageBox.Show("Error: No Local Driving License Application with ID = " + _LocalDriveID.ToString(),
                   "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                btnSave.Enabled = false;
                return;
            }

            if(_LocalDrive.DoesAttendTestType(_TestTypeID))
            {
                _CreationMode = enCreationMode.RetakeTestSchedule;
            }
            else
            {
                _CreationMode = enCreationMode.FirstTimeSchedule;
            }    
          
            if(_CreationMode==enCreationMode.RetakeTestSchedule)
            {
                lblRAppFees.Text = clsAppTypes.FindApplicationTypes(
                (int)clsApplication.enApplicationTypes.RetakeTest).ApplicationFees.ToString();

                gbRetakeTestInfo.Enabled = true;
                lblTitle.Text = "Schedule Retake Test";
                lblRTestAppID.Text = "0";
            }

            else
            {
                gbRetakeTestInfo.Enabled = false;
                lblTitle.Text = "Schedule Test";
                lblRAppFees.Text = "0";
                lblRTestAppID.Text = "N/A";
            }

            lblLDLAppID.Text = _LocalDrive.LocalDrivingID.ToString();
            lblLicenseClass.Text = _LocalDrive.ClassInfo.ClassName;
            lblApplicant.Text = _LocalDrive.FullName;
            lblTrials.Text = _LocalDrive.TotalTrialsPerTest((int)_TestTypeID).ToString();


            if (_Mode==enMode.AddNew)
            {
                lblFees.Text = clsTestTypes.FindTestTypesByID(_TestTypeID).TestAppFees.ToString();
                dtpDate.MinDate = DateTime.Now;
                lblRTestAppID.Text = "N/A";

                _TestAppoint = new clsTestAppointment();
            }
            else
            {
                if (!_LoadTestAppointmentData())
                    return;

            }

            lblTotalFees.Text = (Convert.ToSingle(lblFees.Text) + Convert.ToSingle(lblRAppFees.Text)).ToString();

            if (!_HandleAppointmentLockedConstraint())
                return;

            if (!_HandlePreviousTestContraint())
                return;

            if (!_HandleActiveTestAppointmentConstraint())
                return;
        }
        private bool _LoadTestAppointmentData()
        {
            _TestAppoint = clsTestAppointment.FindTestAppointmentByID(_TestAppoinID);

            if(_TestAppoint==null)
            {
                MessageBox.Show("Error: No Appointment with ID = " + _TestAppoint.ToString(),
              "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                btnSave.Enabled = false;
                return false ;
            }

            lblFees.Text = _TestAppoint.Fees.ToString();

            if (DateTime.Compare(DateTime.Now, _TestAppoint.ApplicationDate) < 0)
                dtpDate.MinDate = DateTime.Now;
            else
                dtpDate.MinDate = _TestAppoint.AppointmentDate;

            dtpDate.Value = _TestAppoint.AppointmentDate;

            if (_TestAppoint.RetakeTestApplicationID == -1)
            {
                lblRAppFees.Text = "0";
                lblRTestAppID.Text = "N/A";
            }
            else
            {
                lblRAppFees.Text = _TestAppoint.RetakeTestAppInfo.PaidFees.ToString();
                gbRetakeTestInfo.Enabled = true;
                lblTitle.Text = "Schedule Retake Test";
                lblRTestAppID.Text = _TestAppoint.RetakeTestApplicationID.ToString();

            }

            return true;
        }
        private bool _HandleAppointmentLockedConstraint()
        {
            if (_TestAppoint.IsLocked)
            {
                lblSubTitle.Visible = true;
                lblSubTitle.Text = "Person already sat for the test, Appointment locked";
                dtpDate.Enabled = false;
                btnSave.Enabled = false;
                return false;

            }
            else
            {
                lblSubTitle.Visible = false;
            }

            return true;
        }
        private bool _HandlePreviousTestContraint()
        {
            switch(TestTypeID)
            {
                case clsTestTypes.enTestType.VisionTest:
                    lblSubTitle.Visible = false;
                    return true;

                case clsTestTypes.enTestType.WrittenTest:

                    if (!_LocalDrive.DoesPassTestType(clsTestTypes.enTestType.VisionTest))
                    {
                        lblSubTitle.Text = "Cannot Schedule, Vision Test should be passed First";
                        lblSubTitle.Visible = true;
                        btnSave.Enabled = false;
                        dtpDate.Enabled = false;
                        return false;
                    }
                    else
                    {
                        lblSubTitle.Visible = false;
                        btnSave.Enabled = true;
                        dtpDate.Enabled = true;
                    }
                    return true;

                case clsTestTypes.enTestType.StreetTest:
                    if(!_LocalDrive.DoesPassTestType(enTestType.WrittenTest))
                    {
                        lblSubTitle.Text = "Cannot Schedule, Written Test should be passed First";
                        lblSubTitle.Visible = true;
                        btnSave.Enabled = false;
                        dtpDate.Enabled = false;
                        return false;
                    }
                    else
                    {
                        lblSubTitle.Visible = false;
                        btnSave.Enabled = true;
                        dtpDate.Enabled = true;
                    }

                    return true;
            }
            return true;
            
        }
        private bool _HandleActiveTestAppointmentConstraint()
        {
            if (_Mode == enMode.AddNew && clsLocalDriving.IsThereAnActiveScheduledTest(_LocalDriveID, (int)TestTypeID)) 
            {
                lblSubTitle.Text = "Person Already have an active appointment for this test";
                btnSave.Enabled = false;
                dtpDate.Enabled = false;
                return false;
            }

            return true;
        }
        private void ctrScheduleTest_Load(object sender, EventArgs e)
        {

        }
        private bool _HandleRetakeApplication()
        {
            if(_Mode==enMode.AddNew && _CreationMode==enCreationMode.RetakeTestSchedule)
            {
                clsApplication Application = new clsApplication();
                Application.PersonID = _LocalDrive.PersonID;
                Application.ApplicationDate = DateTime.Now;
                Application.ApplicationTypeID = (int)clsApplication.enApplicationTypes.RetakeTest;
                Application.ApplicationStatus = clsApplication.enApplicationStatus.Completed;
                Application.LastStatusDate = DateTime.Now;
                Application.PaidFees = clsAppTypes.FindApplicationTypes((int)clsApplication.enApplicationTypes.RetakeTest).ApplicationFees;
                Application.CreatedByUserID = clsGlobal.CurrentUser.UserID;

                if(!Application.Save())
                {
                    _TestAppoint.RetakeTestApplicationID = -1;
                    MessageBox.Show("Failed To create Application", "Failed",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return false;
                }
                _TestAppoint.RetakeTestApplicationID = Application.ApplicationID;

            }
            return true;
        }
        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!_HandleRetakeApplication())
                return;

            _TestAppoint.TestTypeID =(int) _TestTypeID;
            _TestAppoint.LocalDrivingID = _LocalDriveID;
            _TestAppoint.AppointmentDate = dtpDate.Value;
            _TestAppoint.Fees = Convert.ToSingle(lblFees.Text);
            _TestAppoint.UserID = clsGlobal.CurrentUser.UserID;

            if(_TestAppoint.Save())
            {
                _Mode = enMode.Update;
                MessageBox.Show("Data Saved Successfully.", "Saved", MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            else
                MessageBox.Show("Error: Data Is not Saved Successfully.", "Error", MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

        }

    }
}
