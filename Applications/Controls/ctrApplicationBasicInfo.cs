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
    public partial class ctrApplicationBasicInfo : UserControl
    {
        private int _ApplicationID = -1;
        private clsApplication _Application;
        public int ApplicationID
        {
            get { return _ApplicationID; }
        }

        public ctrApplicationBasicInfo()
        {
            InitializeComponent();
        }

        private void ctrApplicationBasicInfo_Load(object sender, EventArgs e)
        {
          
        }
        public void ResetApplicationInfo()
        {
            //_ApplicationID = -1;

            lblAppID.Text = "???";
            lblStatus.Text = "???";
            lblFees.Text = "???";
            lblType.Text = "???";
            lblApplicant.Text = "???";
            lblDate.Text = "???";
            lblStatusDate.Text = "???";
            lblCreatedBy.Text = "???";
        }
        private void _FillApplicationInfo()
        {
            //_ApplicationID = _Application.ApplicationID;
            lblAppID.Text = _Application.ApplicationID.ToString();
            lblStatus.Text = _Application.StatusText;
            lblFees.Text = _Application.PaidFees.ToString();
            lblType.Text = _Application.AppTypesInfo.ApplicationTypeName;
            lblDate.Text = _Application.ApplicationDate.ToShortDateString();
            lblStatusDate.Text = _Application.LastStatusDate.ToShortDateString();
            lblCreatedBy.Text = _Application.UserInfo.UserName;
            lblApplicant.Text = _Application.FullName;
        }
        public void LoadApplicationByID(int ApplicationID)
        {
            _Application = clsApplication.FindByID(ApplicationID);
            if (_Application == null)
            {
                ResetApplicationInfo();

                MessageBox.Show("Application ID not found, Please try again",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            _FillApplicationInfo();
        }

        private void llViewPersonInfo_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Form frm = new frmAddEditPersonInfo(_Application.PersonID);
            frm.ShowDialog();
        }

        private void lblStatusDate_Click(object sender, EventArgs e)
        {

        }
    }
}
