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

namespace DVLD_Project.Applications.Release_Detained_License
{

    public partial class frmListDetainedLicenses : Form
    {
        private DataTable _dtAllDetainedLicenses = clsDetainedLicense.GetAllDetainedLicenses();
        public frmListDetainedLicenses()
        {
            InitializeComponent();
        }
        private void frmListDetainedLicenses_Load(object sender, EventArgs e)
        {
            cbFiltration.SelectedIndex = 0;
            dgvAllDetainedLicenses.DataSource = _dtAllDetainedLicenses;
            txtReccords.Text = dgvAllDetainedLicenses.Rows.Count.ToString();

            if (dgvAllDetainedLicenses.Rows.Count > 0)
            {
                dgvAllDetainedLicenses.Columns[0].HeaderText = "D.ID";
                dgvAllDetainedLicenses.Columns[0].Width = 50;

                dgvAllDetainedLicenses.Columns[1].HeaderText = "L.ID";
                dgvAllDetainedLicenses.Columns[1].Width = 50;

                dgvAllDetainedLicenses.Columns[2].HeaderText = "D.Date";
                dgvAllDetainedLicenses.Columns[2].Width = 130;

                dgvAllDetainedLicenses.Columns[3].HeaderText = "Is Released";
                dgvAllDetainedLicenses.Columns[3].Width = 80;

                dgvAllDetainedLicenses.Columns[4].HeaderText = "Fine Fees";
                dgvAllDetainedLicenses.Columns[4].Width = 80;

                dgvAllDetainedLicenses.Columns[5].HeaderText = "Release Date";
                dgvAllDetainedLicenses.Columns[5].Width = 130;

                dgvAllDetainedLicenses.Columns[6].HeaderText = "N.No";
                dgvAllDetainedLicenses.Columns[6].Width = 50;

                dgvAllDetainedLicenses.Columns[7].HeaderText = "Full Name";
                dgvAllDetainedLicenses.Columns[7].Width = 270;

                dgvAllDetainedLicenses.Columns[8].HeaderText = "Release App.ID";
                dgvAllDetainedLicenses.Columns[8].Width = 100;
            }

        }
        private void showPersonDetailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string NationalNo = ((string)dgvAllDetainedLicenses.CurrentRow.Cells[6].Value);
            frmPersonDetails frm = new frmPersonDetails(NationalNo);
            frm.ShowDialog();
        }
        private void showLicenseDetailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int LicenseID = (int)dgvAllDetainedLicenses.CurrentRow.Cells[1].Value;
            frmShowLicenseInfo frm = new frmShowLicenseInfo(LicenseID);
            frm.ShowDialog();
        }
        private void showPersonLicenseHistoryToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int LicenseID = (int)dgvAllDetainedLicenses.CurrentRow.Cells[1].Value;
            clsLicense License = clsLicense.FindLicenseByID(LicenseID);

            frmShowPersonLicenseHistory frm = new frmShowPersonLicenseHistory(License.DriverInfo.PersonID);
            frm.ShowDialog();
        }
        private void cms_Opening(object sender, CancelEventArgs e)
        {
            bool IsReleased = (bool)dgvAllDetainedLicenses.CurrentRow.Cells[3].Value;
            releaseDetainedLicenseToolStripMenuItem.Enabled = !IsReleased;
        }
        private void btnAddNew_Click(object sender, EventArgs e)
        {
            frmDetainLicenseApplications frm = new frmDetainLicenseApplications();
            frm.ShowDialog();
            frmListDetainedLicenses_Load(null, null);
        }
        private void btnRelease_Click(object sender, EventArgs e)
        {
            FrmReleaseDetainedLicenseApplication frm = new FrmReleaseDetainedLicenseApplication();
            frm.ShowDialog();
            frmListDetainedLicenses_Load(null, null);
        }
        private void txtFiltr_TextChanged(object sender, EventArgs e)
        {
            string FilterColumn = "";

            switch (cbFiltration.Text)
            {

                case "Detain ID":
                    FilterColumn = "DetainID";
                    break;

                case "Is Released":
                    FilterColumn = "IsReleased";
                    break;

                case "National No.":
                    FilterColumn = "NationalNo";
                    break;

                case "Full Name":
                    FilterColumn = "FullName";
                    break;

                case "Release Application ID":
                    FilterColumn = "ReleaseApplicationID";
                    break;

                default:
                    FilterColumn = "None";
                    break;
            }

            if (txtFiltr.Text.Trim() == "" || FilterColumn == "None")
            {
                _dtAllDetainedLicenses.DefaultView.RowFilter = "";
                txtReccords.Text = dgvAllDetainedLicenses.Rows.Count.ToString();
                return;
            }

            if (FilterColumn == "DetainID" || FilterColumn == "ReleaseApplicationID")

                _dtAllDetainedLicenses.DefaultView.RowFilter = string.Format("[{0}] = {1}", FilterColumn, txtFiltr.Text.Trim());
            else
                _dtAllDetainedLicenses.DefaultView.RowFilter = string.Format("[{0}] LIKE '{1}%'", FilterColumn, txtFiltr.Text.Trim());

            txtReccords.Text = dgvAllDetainedLicenses.Rows.Count.ToString();
        }
        private void cbIsReleased_SelectedIndexChanged(object sender, EventArgs e)
        {
            string FilterColumn = "IsReleased";
            string FilterValue = cbIsReleased.Text;

            switch (FilterValue)
            {
                case "All":
                    break;
                case "Yes":
                    FilterValue = "1";
                    break;
                case "No":
                    FilterValue = "0";
                    break;
            }


            if (FilterValue == "All")
                _dtAllDetainedLicenses.DefaultView.RowFilter = "";
            else
                //in this case we deal with numbers not string.
                _dtAllDetainedLicenses.DefaultView.RowFilter = string.Format("[{0}] = {1}", FilterColumn, FilterValue);

            txtReccords.Text = dgvAllDetainedLicenses.Rows.Count.ToString();
        }
        private void cbFiltration_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbFiltration.Text == "Is Released")
            {
                txtFiltr.Visible = false;
                cbIsReleased.Visible = true;
                cbIsReleased.Focus();
                cbIsReleased.SelectedIndex = 0;
            }

            else

            {

                txtFiltr.Visible = (cbFiltration.Text != "None");
                cbIsReleased.Visible = false;

                if (cbFiltration.Text == "None")
                {
                    txtFiltr.Enabled = false;

                }
                else
                    txtFiltr.Enabled = true;

                txtFiltr.Text = "";
                txtFiltr.Focus();
            }
        }
        private void txtFiltr_KeyPress(object sender, KeyPressEventArgs e)
        {
            if(cbFiltration.Text=="Detain ID" || cbFiltration.Text=="Release Application ID")
            e.Handled = !char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar);
          
        }
        private void releaseDetainedLicenseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int LicenseID = (int)dgvAllDetainedLicenses.CurrentRow.Cells[1].Value;
            FrmReleaseDetainedLicenseApplication frm = new FrmReleaseDetainedLicenseApplication(LicenseID);
            frm.ShowDialog();
        }
    }
}
