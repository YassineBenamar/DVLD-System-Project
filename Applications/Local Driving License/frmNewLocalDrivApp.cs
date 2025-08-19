using DVLD.Classes;
using DVLD_Business;
using DVLD_Project.Controls;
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
    public partial class frmNewLocalDrivApp : Form
    {
        public enum enMode {AddNew=0,Update=1 };
        private enMode _Mode=enMode.AddNew;

        private int _LocalDriveID = -1;
        private clsLocalDriving _LocalDriving;
        private int _SelectedPersonID = -1;
        public frmNewLocalDrivApp()
        {
            InitializeComponent();
            _Mode = enMode.AddNew;
        }
        public frmNewLocalDrivApp(int LocalDriveID)
        {
            InitializeComponent();
            _Mode = enMode.Update;

            _LocalDriveID = LocalDriveID;
        }
        private void frmNewLocalDrivApp_Load(object sender, EventArgs e)
       {
            _ResetDefaultValues();

            if (_Mode == enMode.Update)
            {   
                _LoadData();
            }
        }
      
        private void _ResetDefaultValues()
        {
            _FillAllLicenseClasses();

            if (_Mode == enMode.AddNew)
            {
                _LocalDriving = new clsLocalDriving();
                ctrPersonCardWithFilter1.FilterFocus();
                tpAppInfo.Enabled = false;

                lblLocalAppID.Text = "???";

                cbLicenseClass.SelectedIndex = 2;

                lblFees.Text = clsAppTypes.FindApplicationTypes
                    ((int)clsApplication.enApplicationTypes.NewLocalDriving).ApplicationFees.ToString();
                lblDate.Text = DateTime.Now.ToShortDateString();
                lblUserName.Text = clsGlobal.CurrentUser.UserName;
            }
            else
            {
                tcLocalDriving.SelectedTab = tcLocalDriving.TabPages["tpAppInfo"];
                tpAppInfo.Enabled = true;
                btnSave.Enabled = true;
            }

            
        }
        private void _FillAllLicenseClasses()
        {
            DataTable dtLicenses = clsLicenseClasses.GetAllLicenseClasses();
            foreach(DataRow row in dtLicenses.Rows )
            {
                cbLicenseClass.Items.Add(row["ClassName"]);
            }
        }

        private void _LoadData()
        {
            ctrPersonCardWithFilter1.FilterEnabled = false;
            _LocalDriving = clsLocalDriving.FindLocalDriveByLocalID(_LocalDriveID);
            if (_LocalDriving == null)
            {
                MessageBox.Show("No LocalDriving With ID = " + _LocalDriving,
               "Local Not Found", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }
            ctrPersonCardWithFilter1.LoadPersonInfo(_LocalDriving.PersonID);
            lblLocalAppID.Text = _LocalDriving.LocalDrivingID.ToString();
            lblDate.Text = _LocalDriving.ApplicationDate.ToString();
            cbLicenseClass.Text = _LocalDriving.ClassInfo.ClassName.ToString();
            lblFees.Text = _LocalDriving.PaidFees.ToString();
            lblUserName.Text = clsUsers.FindByUserID(_LocalDriving.CreatedByUserID).UserName;


        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            int LicenseClassID =
                clsLicenseClasses.FindLicenseClassByName(cbLicenseClass.Text).LicenseClassID;


            int ApplicationID =
                clsApplication.GetActiveApplicationIDForLicenseClass( _SelectedPersonID, 
                clsApplication.enApplicationTypes.NewLocalDriving, LicenseClassID);

            if(ApplicationID!=-1)
            {
                MessageBox.Show("Choose another License Class, The Selected Person Have" +
                    "already an Active Applcation with ID " + ApplicationID,"Error",
                    MessageBoxButtons.OK,MessageBoxIcon.Error);

                cbLicenseClass.Focus();
                return;
            }

            if(clsLicense.GetActiveLicenseIDByPersonID(_SelectedPersonID,LicenseClassID)!=-1)

            {
                MessageBox.Show("This Person has a License with the same Class",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                cbLicenseClass.Focus();
                return;
            }

            _LocalDriving.PersonID = ctrPersonCardWithFilter1.PersonID ;
            _LocalDriving.ApplicationDate = DateTime.Now;
            _LocalDriving.ApplicationTypeID = 1;
            _LocalDriving.ApplicationStatus = clsApplication.enApplicationStatus.New;
            _LocalDriving.LastStatusDate = DateTime.Now;
            _LocalDriving.PaidFees = Convert.ToSingle(lblFees.Text);
            _LocalDriving.CreatedByUserID = clsGlobal.CurrentUser.UserID;
            _LocalDriving.LicenseClassID = LicenseClassID;

            if (_LocalDriving!=null && _LocalDriving.Save())
            {
                lblLocalAppID.Text = _LocalDriving.LocalDrivingID.ToString();
                _Mode = enMode.Update;
                MessageBox.Show("Data Saves Successfully.", "Saved",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Error: Data Is Not Saved Successfully", "Error",
                     MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnLocalDrivingNext_Click(object sender, EventArgs e)
        {
            if (_Mode == enMode.Update)
            {
                tcLocalDriving.SelectedTab = tcLocalDriving.TabPages["tpAppInfo"];
                tpAppInfo.Enabled = true;
                btnSave.Enabled = true;
            }

            if(ctrPersonCardWithFilter1.PersonID!=-1)
            {
                btnSave.Enabled = true;
                tpAppInfo.Enabled = true;
                tcLocalDriving.SelectedTab = tcLocalDriving.TabPages["tpAppInfo"];
                return;
            }
            else
            {
                MessageBox.Show("Please select a Person = " ,
                    "Select a person", MessageBoxButtons.OK, MessageBoxIcon.Error);
                ctrPersonCardWithFilter1.FilterFocus() ;
            }
        }

        //private void DataBackEvent(object sender, int PersonID)
        //{
        //    _SelectedPersonID = PersonID;
        //}

        private void ctrPersonCardWithFilter1_OnPersonSelected(int obj)
        {
            _SelectedPersonID = obj;
        }

        private void frmNewLocalDrivApp_Activated(object sender, EventArgs e)
        {
            ctrPersonCardWithFilter1.FilterFocus();
        }
    }
}
