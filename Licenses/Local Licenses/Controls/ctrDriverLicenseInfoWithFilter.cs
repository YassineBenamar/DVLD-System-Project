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

namespace DVLD_Project.Licenses.Local_Licenses.Controls
{
    public partial class ctrDriverLicenseInfoWithFilter : UserControl
    {
        public event Action<int> OnLicenseSelected;
        protected virtual void LicenseSelected(int LicenseID)
        {
            Action<int> handler = OnLicenseSelected; ;
            if (handler != null)
            {
                handler(LicenseID);
            }
        }

        private int _LicenseID = -1;
        public int LicenseID
        {
            get { return ctrDriverLicenseInfo1.LicenseID; }
        }
        private clsLicense _License;

        public clsLicense SelectedLicenseInfo
        {
            get { return ctrDriverLicenseInfo1.SelectedLicenseInfo; }
        }
        private bool _FilterEnabled = true;
        public bool FilterEnabled
        {
            get { return _FilterEnabled; }
            set
            {
                _FilterEnabled = value;
                gbFilter.Enabled = _FilterEnabled;
            }
        }
        public ctrDriverLicenseInfoWithFilter()
        {
            InitializeComponent();
           
        }
        private void ctrDriverLicenseInfoWithFilter_Load(object sender, EventArgs e)
        {
            txtFilterValue.Focus();

        }
        public void LoadLicenseInfo(int LicenseID)
        {
            txtFilterValue.Text = LicenseID.ToString();
            _LicenseID = LicenseID;
            ctrDriverLicenseInfo1.LoadInfo(_LicenseID);
       
            if(OnLicenseSelected!=null && FilterEnabled)
            {
                OnLicenseSelected(_LicenseID);
            }

           
        }
        private void btnFindLicense_Click_1(object sender, EventArgs e)
        {
            if (!this.ValidateChildren())
            {
                //Here we dont continue becuase the form is not valid
                MessageBox.Show("Some fileds are not valide!, put the mouse over the red icon(s) to see the erro", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtFilterValue.Focus();
                return;

            }
            _LicenseID = int.Parse(txtFilterValue.Text);
            LoadLicenseInfo(_LicenseID);
        }

        private void txtFilterValue_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(txtFilterValue.Text.Trim()))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtFilterValue, "This field is required!");
            }
            else
            {
                //e.Cancel = false;
                errorProvider1.SetError(txtFilterValue, null);
            }
        }

        private void txtFilterValue_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Check if the pressed key is Enter (character code 13)
            if (e.KeyChar == (char)13)
            {

                btnFindLicense.PerformClick();
            }

             e.Handled = !char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar);
        }
        public void txtFilterValueFocus()
        {
            txtFilterValue.Focus();
        }
    }
}
