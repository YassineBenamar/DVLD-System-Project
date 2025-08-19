using DVLD_Business;
using DVLD_Project;
using DVLD_Project.LocalDriving;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
 

namespace DVLD_Project
{
    public partial class frmManageLocalApps : Form
    {
        private static DataTable _dtAllLocalApps;
      
        public frmManageLocalApps()
        {
            InitializeComponent();
        }

        private void frmManageLocalApps_Load(object sender, EventArgs e)
        {
            cbFiltration.SelectedIndex = 0;

            _dtAllLocalApps = clsLocalDriving.GetAllLocalDriverApp();
            dgvAllLocalApp.DataSource = _dtAllLocalApps;
            txtReccords.Text = dgvAllLocalApp.Rows.Count.ToString();

            if(dgvAllLocalApp.Rows.Count>0)
            {
                dgvAllLocalApp.Columns[0].HeaderText = "L D L AppID";
                dgvAllLocalApp.Columns[0].Width = 100;

                dgvAllLocalApp.Columns[1].HeaderText = "Driving Class";
                dgvAllLocalApp.Columns[1].Width = 100;

                dgvAllLocalApp.Columns[2].HeaderText = "National No.";
                dgvAllLocalApp.Columns[2].Width = 100;

                dgvAllLocalApp.Columns[3].HeaderText = "Full Name";
                dgvAllLocalApp.Columns[3].Width = 100;

                dgvAllLocalApp.Columns[4].HeaderText = "Application Date";
                dgvAllLocalApp.Columns[4].Width = 100;

                dgvAllLocalApp.Columns[5].HeaderText = "Passed Tests";
                dgvAllLocalApp.Columns[5].Width = 100;

                dgvAllLocalApp.Columns[6].HeaderText = "Status";
                dgvAllLocalApp.Columns[6].Width = 100;

            }
        }
        private void txtFiltr_TextChanged_1(object sender, EventArgs e)
        {
            string FilterColumn = "";

            switch (cbFiltration.Text)
            {
                case "L D L AppID":
                    {
                        FilterColumn = "LocalDrivingLicenseApplicationID";
                        break;
                    }
                case "National No":
                    {
                        FilterColumn = "NationalNo";
                        break;
                    }
                case "Full Name":
                    {
                        FilterColumn = "FullName";
                        break;
                    }
                case "Status":
                    {
                        FilterColumn = "Status";
                        break;
                    }
                default:
                    {
                        FilterColumn = "None";
                        break;
                    }
            }

            if (txtFiltr.Text.Trim() == "" || FilterColumn == "None")
            {
                _dtAllLocalApps.DefaultView.RowFilter = "";
                txtReccords.Text = dgvAllLocalApp.Rows.Count.ToString();
                return;
            }

            if (FilterColumn == "LocalDrivingLicenseApplicationID")

                _dtAllLocalApps.DefaultView.RowFilter = string.Format("[{0}] = {1}", FilterColumn, txtFiltr.Text.Trim());
            else
                _dtAllLocalApps.DefaultView.RowFilter = string.Format("[{0}] LIKE '{1}%'", FilterColumn, txtFiltr.Text.Trim());

            txtReccords.Text = dgvAllLocalApp.Rows.Count.ToString();
        }

        private void cbFiltration_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtFiltr.Visible = (cbFiltration.Text != "None");

            if(txtFiltr.Visible)
            {
                txtFiltr.Text = "";
                txtFiltr.Focus();
            }
        }

        private void txtFiltr_KeyPress(object sender, KeyPressEventArgs e)
        {
            if(cbFiltration.Text== "L D L AppID")
            {
                e.Handled = !char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar);
            }
        }

        private void btnAddNew_Click(object sender, EventArgs e)
        {
            Form frm = new frmNewLocalDrivApp();
            frm.ShowDialog();
            frmManageLocalApps_Load(null, null);
        }

        private void cancelApplicationToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure do want to cancel this application?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
                return;

            int LocalDrivingLicenseApplicationID = (int)dgvAllLocalApp.CurrentRow.Cells[0].Value;

            clsLocalDriving LocalDrivingLicenseApplication =
                clsLocalDriving.FindLocalDriveByLocalID(LocalDrivingLicenseApplicationID);

            if (LocalDrivingLicenseApplication != null)
            {
                if (LocalDrivingLicenseApplication.Cancel())
                {
                    MessageBox.Show("Application Cancelled Successfully.", "Cancelled", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    //refresh the form again.
                    frmManageLocalApps_Load(null, null);
                }
                else
                {
                    MessageBox.Show("Could not cancel application.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }

        }

        private void scheduleVisionTestToolStripMenuItem_Click(object sender, EventArgs e)
        {
            _ScheduleTest(clsTestTypes.enTestType.VisionTest);
            
        }

        private void editApplicationToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form frm = new frmNewLocalDrivApp((int)dgvAllLocalApp.CurrentRow.Cells[0].Value);
            frm.ShowDialog();

            frmManageLocalApps_Load(null, null);
        }

        private void howApplicationDetailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form frm = new frmLocalDrivingLicenseApplicationInfo((int)dgvAllLocalApp.CurrentRow.Cells[0].Value);
            frm.ShowDialog();

            frmManageLocalApps_Load(null, null);
        }

        private void deleteApplicationToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure you want to delete this application ?",
                "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
                return;

            clsLocalDriving LocalDrivingApplication = clsLocalDriving.FindLocalDriveByLocalID(
                (int)dgvAllLocalApp.CurrentRow.Cells[0].Value);

            if(LocalDrivingApplication!=null)
            {
                if(LocalDrivingApplication.DeleteLocalDrive())
                {
                    MessageBox.Show("Application Deleted Successfully", "Deleted",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);

                    frmManageLocalApps_Load(null, null);
                }
                else
                {
                    MessageBox.Show("Application Failed To Delete," +
                        "Other Data depend on it", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }

            }
        }

        private void cmsApplications_Opening(object sender, CancelEventArgs e)
        {
            
            int LocalDrivingID = (int)dgvAllLocalApp.CurrentRow.Cells[0].Value;

            clsLocalDriving LocalDriving = clsLocalDriving.FindLocalDriveByLocalID(LocalDrivingID);

            int TotalPassedTests = (int)dgvAllLocalApp.CurrentRow.Cells[5].Value;

            bool LicenseExists = LocalDriving.IsLicenseIssued();

            issueDrivingLicenseFirstTimeToolStripMenuItem.Enabled = !LicenseExists && (TotalPassedTests == 3);
            howApplicationDetailsToolStripMenuItem.Enabled = LicenseExists;
            editApplicationToolStripMenuItem.Enabled = LocalDriving.ApplicationStatus == clsApplication.enApplicationStatus.New && !LicenseExists;
            deleteApplicationToolStripMenuItem.Enabled = LocalDriving.ApplicationStatus == clsApplication.enApplicationStatus.New;
            cancelApplicationToolStripMenuItem.Enabled = LocalDriving.ApplicationStatus == clsApplication.enApplicationStatus.New;
            scheduleTestToolStripMenuItem.Enabled = !LicenseExists;

            bool PassedVisionTest = LocalDriving.DoesPassTestType(clsTestTypes.enTestType.VisionTest);
            bool PassedWrittenTest = LocalDriving.DoesPassTestType(clsTestTypes.enTestType.WrittenTest);
            bool PassedStreetTest = LocalDriving.DoesPassTestType(clsTestTypes.enTestType.StreetTest);

            scheduleTestToolStripMenuItem.Enabled = (!PassedVisionTest || !PassedWrittenTest || !PassedStreetTest) && LocalDriving.ApplicationStatus == clsApplication.enApplicationStatus.New;

            if(scheduleTestToolStripMenuItem.Enabled)
            {
                scheduleVisionTestToolStripMenuItem.Enabled = (!PassedVisionTest);

                scheduleWrittenTestToolStripMenuItem.Enabled = (PassedVisionTest && !PassedWrittenTest);

                scheduleStreetTestToolStripMenuItem.Enabled = (PassedVisionTest && PassedWrittenTest && !PassedStreetTest);

            }

            showLicenseToolStripMenuItem.Enabled = LicenseExists;


        }

        private void scheduleTestToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void _ScheduleTest(clsTestTypes.enTestType TestType)
        {
            int LocalDriveID = (int)dgvAllLocalApp.CurrentRow.Cells[0].Value;
            Form frm = new frmManageTestAppointments(LocalDriveID, (int)TestType);
            frm.ShowDialog();

            frmManageLocalApps_Load(null, null);
        }
        private void scheduleWrittenTestToolStripMenuItem_Click(object sender, EventArgs e)
        {
            _ScheduleTest(clsTestTypes.enTestType.WrittenTest);
        }

        private void scheduleStreetTestToolStripMenuItem_Click(object sender, EventArgs e)
        {
            _ScheduleTest(clsTestTypes.enTestType.StreetTest);
            
        }

        private void issueDrivingLicenseFirstTimeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmIssueDriverLicenseFirstTime frm = new frmIssueDriverLicenseFirstTime(
                (int)dgvAllLocalApp.CurrentRow.Cells[0].Value);

            frm.ShowDialog();
        }

        private void showLicenseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int LocalDriveID = (int)dgvAllLocalApp.CurrentRow.Cells[0].Value;
            int LicenseID = clsLocalDriving.FindLocalDriveByLocalID(LocalDriveID).GetActiveLicenseID();
            if(LicenseID!=-1)
            {
                frmShowLicenseInfo frm = new frmShowLicenseInfo(LicenseID);
                frm.ShowDialog();
            }
            else
            {
                MessageBox.Show("No Licene Found!", "No License", MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }

       
        }
        private void showPersonLicenseHistoryToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int LocalDriveID = (int)dgvAllLocalApp.CurrentRow.Cells[0].Value;
            clsLocalDriving localDriving = clsLocalDriving.FindLocalDriveByLocalID(LocalDriveID);

            frmShowPersonLicenseHistory frm = new frmShowPersonLicenseHistory(localDriving.PersonID);
            frm.ShowDialog();
        }
    }
}
