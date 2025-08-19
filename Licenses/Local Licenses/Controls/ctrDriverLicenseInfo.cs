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
using DVLD.Classes;
using System.IO;
using System.Runtime.CompilerServices;

namespace DVLD_Project
{
    public partial class ctrDriverLicenseInfo : UserControl
    {
        private int _LicenseID = -1;

        private clsLocalDriving _LocalDriving;
        private clsLicense _License;

        public ctrDriverLicenseInfo()
        {
            InitializeComponent();
        }
        public int LicenseID
        {
            get { return _LicenseID; }
        }
        public clsLicense SelectedLicenseInfo
        {
            get{ return _License; }
        }
        private void _LoadPersonImage()
        {
            if (_License.DriverInfo.PersonInfo.Gendor == 0)
                pbImage.Image = Resources.Male_512;
            else
                pbImage.Image = Resources.Female_512;

            string ImagePath = _License.DriverInfo.PersonInfo.ImagePath;

            if (ImagePath != "")
                if (File.Exists(ImagePath))
                    pbImage.Load(ImagePath);
                else
                    MessageBox.Show("Could not find this image: = " + ImagePath, "Error",
                        MessageBoxButtons.OK,MessageBoxIcon.Error);
          
        }
        public bool IsDetained()
        {
            return (clsDetainedLicense.IsLicenseDetained(this.LicenseID)) ? true : false;
           
        }
        public void LoadInfo(int LicenseID)
        {
            _LicenseID = LicenseID;
            _License = clsLicense.FindLicenseByID(_LicenseID);

            if(_License==null)
            {
                MessageBox.Show("There is No License with ID: " + _LicenseID.ToString(), "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            _FillLicenseInfo();
               
        }
        private void _FillLicenseInfo()
        {
            lblLicenseClass.Text = _License.LicenseClassInfo.ClassName;
            lblApplicant.Text = _License.DriverInfo.PersonInfo.FullName;
            lblLicenseID.Text = _License.LicenseID.ToString();
            lblNationalNo.Text = _License.DriverInfo.PersonInfo.NationalNo;

            lblGendor.Text = _License.DriverInfo.PersonInfo.Gendor==0 ? "Male" : "Female";

            lblIssueDate.Text = _License.IssueDate.ToShortDateString();
            lblIssueReason.Text = _License.IssueReasonText;

            lblNotes.Text = _License.Notes == "" ? "No Notes" : _License.Notes;

            lblIsActive.Text = _License.IsActive ? "Yes" : "No";

            lblDateOfBirth.Text = _License.DriverInfo.PersonInfo.DateOfBirth.ToShortDateString();
            lblDriverID.Text = _License.DriverID.ToString();
            lblExpDate.Text = _License.ExpirationDate.ToShortDateString();
            _LoadPersonImage();
            lblIsDetained.Text = (IsDetained()) ? "Yes" : "No";
        }
        private void ctrDriverLicense_Load(object sender, EventArgs e)
        {

        }
    }
}
