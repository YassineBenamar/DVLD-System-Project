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
using System.IO;

namespace DVLD_Project.International
{
    public partial class ctrDriverInternationalLicenseInfo : UserControl
    {
        private int _InterLicenseID = -1;
        private clsInternationalLicense _InterLicense;
        public ctrDriverInternationalLicenseInfo()
        {
            InitializeComponent();
        }
        public int InterLicenseID
        {
            get { return _InterLicenseID; }
        }
        public clsInternationalLicense SelectedInterLicenseInfo
        {
            get { return _InterLicense; }

        }
        private void ctrDriverInternationalLicenseInfo_Load(object sender, EventArgs e)
        {

        }
        private void _LoadPersonImage()
        {
            if (_InterLicense.DriverInfo.PersonInfo.Gendor == 0)
                pbImage.Image = Resources.Male_512;
            else
                pbImage.Image = Resources.Female_512;

            string ImagePath = _InterLicense.DriverInfo.PersonInfo.ImagePath;

            if (ImagePath != "")
                if (File.Exists(ImagePath))
                    pbImage.Load(ImagePath);
                else
                    MessageBox.Show("Could not find this image: = " + ImagePath, "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);

        }
        public void LoadInternationLicenseInfo(int InterLicenseID)
        {
            _InterLicenseID = InterLicenseID;
            _InterLicense = clsInternationalLicense.FindInterLicenseByID(_InterLicenseID);

            if(_InterLicense==null)
            {
                MessageBox.Show("Could not find International License ID= " + InterLicenseID.ToString(),
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            
            _FillInternationalLicenseInfo();
        }
        private void _FillInternationalLicenseInfo()
        {
            lblApplicant.Text = _InterLicense.FullName;
            lblInterLicenseID.Text = _InterLicense.InternationalLicenseID.ToString();
            lblLicenseID.Text = _InterLicense.IssuedLocalLicenseID.ToString();
            lblNationalNo.Text = _InterLicense.DriverInfo.PersonInfo.NationalNo;

            lblGendor.Text = (_InterLicense.DriverInfo.PersonInfo.Gendor == 0) ? "Male" : "Femele";

            lblIssueDate.Text = _InterLicense.IssueDate.ToShortDateString();
            lblAppID.Text = _InterLicense.ApplicationID.ToString();
            lblDateOfBirth.Text = _InterLicense.DriverInfo.PersonInfo.DateOfBirth.ToShortDateString();
            lblIsActive.Text = _InterLicense.IsActive ? "Yes" : "No";
            lblDriverID.Text = _InterLicense.DriverID.ToString();
            lblExpDate.Text = _InterLicense.ExpirationDate.ToShortDateString();

            _LoadPersonImage();
        }
    }
}
