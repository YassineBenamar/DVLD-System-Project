using DVLD_Business;
using DVLD_Project.International;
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
    public partial class ctrDriverLicense : UserControl
    {
        private DataTable _dtLocalLicensesByDriver;
        private DataTable _dtInternationalLicensesByDriver;
        private int _DriverID;
        private clsDrivers _Driver;
        public ctrDriverLicense()
        {
            InitializeComponent();
        }

        private void ctrDriverLicense_Load(object sender, EventArgs e)
        {
           
        }
        private void _LoadLocalLicenseInfo()
        {
            _dtLocalLicensesByDriver = clsDrivers.GetLicenses(_DriverID);
            dgvAllLocallicenses.DataSource = _dtLocalLicensesByDriver;

            lblReccordsLocal.Text = dgvAllLocallicenses.Rows.Count.ToString();
            if (dgvAllLocallicenses.Rows.Count > 0)
            {

                dgvAllLocallicenses.Columns[0].HeaderText = "Lic ID";
                dgvAllLocallicenses.Columns[0].Width = 80;

                dgvAllLocallicenses.Columns[1].HeaderText = "App ID";
                dgvAllLocallicenses.Columns[1].Width = 80;

                dgvAllLocallicenses.Columns[2].HeaderText = "Class Name";
                dgvAllLocallicenses.Columns[2].Width = 200;

                dgvAllLocallicenses.Columns[3].HeaderText = "Issue Date";
                dgvAllLocallicenses.Columns[3].Width = 150;

                dgvAllLocallicenses.Columns[4].HeaderText = "Expiration Date";
                dgvAllLocallicenses.Columns[4].Width = 150;

                dgvAllLocallicenses.Columns[5].HeaderText = "Is Active";
                dgvAllLocallicenses.Columns[5].Width = 75;
            }
        }
        private void _LoadInternationalLicensesInfo()
        {
            _dtInternationalLicensesByDriver = clsInternationalLicense.GetDriverInternationalLicenses(_DriverID);
            dgvAllInterLicenses.DataSource = _dtInternationalLicensesByDriver;

            lblReccordsInter.Text = dgvAllInterLicenses.Rows.Count.ToString();
            if (dgvAllInterLicenses.Rows.Count > 0)
            {

                dgvAllInterLicenses.Columns[0].HeaderText = "Int License ID";
                dgvAllInterLicenses.Columns[0].Width = 120;

                dgvAllInterLicenses.Columns[1].HeaderText = "Application ID";
                dgvAllInterLicenses.Columns[1].Width = 80;

                dgvAllInterLicenses.Columns[2].HeaderText = "L.License ID";
                dgvAllInterLicenses.Columns[2].Width = 120;

                dgvAllInterLicenses.Columns[3].HeaderText = "Issue Date";
                dgvAllInterLicenses.Columns[3].Width = 150;

                dgvAllInterLicenses.Columns[4].HeaderText = "Expiration Date";
                dgvAllInterLicenses.Columns[4].Width = 150;

                dgvAllInterLicenses.Columns[5].HeaderText = "Is Active";
                dgvAllInterLicenses.Columns[5].Width = 75;
            }
        }
        public void LoadInfo(int DriverID)
        {
            _DriverID = DriverID;
            _Driver = clsDrivers.FindByDriverID(_DriverID);

            if(_Driver==null)
            {
                MessageBox.Show("There is no driver with ID= "+ _DriverID.ToString(),
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            
            _LoadLocalLicenseInfo();
            _LoadInternationalLicensesInfo();
        }
        public void LoadInfoByPersonID(int PersonID)
        {
            _Driver = clsDrivers.FindByPersonID(PersonID);

            if (_Driver == null)
            {
                MessageBox.Show("There is no driver Linked with PersonID= " + PersonID.ToString(),
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            _DriverID = _Driver.DriverID;

            _LoadLocalLicenseInfo();
            _LoadInternationalLicensesInfo();
        }

        public void Clear()
        {
            _dtLocalLicensesByDriver.Clear();
            _dtInternationalLicensesByDriver.Clear();
        }

        private void showLicenseInfoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmShowLicenseInfo frm = new frmShowLicenseInfo((int)dgvAllLocallicenses.CurrentRow.Cells[0].Value);
            frm.ShowDialog();
        }

        private void showInternationalInfoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmShowInternationalIcenseInfo frm = new frmShowInternationalIcenseInfo((int)dgvAllInterLicenses.CurrentRow.Cells[0].Value);
            frm.ShowDialog();
        }
    }
}
