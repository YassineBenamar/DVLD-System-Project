using DVLD_Business;
using DVLD_Project.Users;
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
    public partial class frmShowPersonLicenseHistory : Form
    {
        private int _PersonID=-1;
        public frmShowPersonLicenseHistory()
        {
            InitializeComponent();
        }
        public frmShowPersonLicenseHistory(int PersonID)
        {
            InitializeComponent();
            _PersonID = PersonID;
        }

        private void ctrDriverLicense1_Load(object sender, EventArgs e)
        {
            

            if (_PersonID != -1)
            {
                ctrPersonCardWithFilter1.LoadPersonInfo(_PersonID);
                ctrPersonCardWithFilter1.FilterEnabled = false;
                ctrDriverLicense1.LoadInfoByPersonID(_PersonID);
                

            }
            else
            {
                ctrPersonCardWithFilter1.FilterFocus();
                ctrPersonCardWithFilter1.Enabled = true;
               
            }

        }

        private void frmLicenseHistory_Load(object sender, EventArgs e)
        {

        }

        private void ctrPersonCardWithFilter1_Load(object sender, EventArgs e)
        {

        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void ctrPersonCardWithFilter1_OnPersonSelected(int obj)
        {
            _PersonID = obj;
            if (_PersonID == -1)
            {
                ctrDriverLicense1.Clear();
            }
            else
                ctrDriverLicense1.LoadInfoByPersonID(_PersonID);
            
        }

        private void showLicenseInfoToolStripMenuItem_Click(object sender, EventArgs e)
        {
           
        }
       
    }
}
