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

namespace DVLD_Project
{
    public partial class frmManageTestAppointments : Form
    {
        private int _LocalDriveID;
        private int _TestTypeID = 1;
        private DataTable _dtTestAppoints;
        public frmManageTestAppointments()
        {
            InitializeComponent();
        }
        public frmManageTestAppointments(int LocalDriveID,int TestTypeID)
        {
            InitializeComponent();
            _LocalDriveID = LocalDriveID;
            _TestTypeID = TestTypeID;
        }
        private void _LoadTestTypeTitleAndPicture()
        {
            
            switch((clsTestTypes.enTestType)_TestTypeID)
            {
                case clsTestTypes.enTestType.VisionTest:
                    lblTiteTestType.Text = "Vision Test Appointments";
                    this.Text = lblTiteTestType.Text;
                    pbTestType.Image = Resources.Vision_512;
                break;

                case clsTestTypes.enTestType.WrittenTest:
                    lblTiteTestType.Text = "Written Test Appointments";
                    this.Text = lblTiteTestType.Text;
                    pbTestType.Image = Resources.Written_Test_512;
                    break;

                case clsTestTypes.enTestType.StreetTest:
                    lblTiteTestType.Text = "Street Test Appointments";
                    this.Text = lblTiteTestType.Text;
                    pbTestType.Image = Resources.driving_test_512;
                    break;

            }
        }

        private void frmVisionTestAppointments_Load(object sender, EventArgs e)
        {
             _LoadTestTypeTitleAndPicture();

            ctrApplicationBasicInfo1.LoadLocalDrivingInfoByLDLA(_LocalDriveID);
            _dtTestAppoints = clsTestAppointment.GetTestAppointmentByTestType(_LocalDriveID, _TestTypeID);
            dgvAppointment.DataSource = _dtTestAppoints;

            lblRoccords.Text = dgvAppointment.Rows.Count.ToString();

            if (dgvAppointment.Rows.Count>0)
            {
                dgvAppointment.Columns[0].HeaderText = "Appointment ID";
                dgvAppointment.Columns[0].Width = 130;

                dgvAppointment.Columns[1].HeaderText = "Appointment Date";
                dgvAppointment.Columns[1].Width = 150;

                dgvAppointment.Columns[2].HeaderText = "Paid Fees";
                dgvAppointment.Columns[2].Width = 100;

                dgvAppointment.Columns[3].HeaderText = "Is Locked";
                dgvAppointment.Columns[3].Width = 80;
            }

        }

        private void btnAddAppointment_Click(object sender, EventArgs e)
        {
            clsLocalDriving LocalDriving = clsLocalDriving.FindLocalDriveByLocalID(_LocalDriveID);
          
            if(LocalDriving.IsThereAnActiveScheduledTest(_TestTypeID))
            {
                MessageBox.Show("Person Have Already an active Appointment from this test," +
                    "You cannot add new Appointment","Not Allowed",MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                return;
            }

            clsTests LastTest = LocalDriving.GetLastTestPerTestType((clsTestTypes.enTestType)_TestTypeID);
            if(LastTest==null)
            {
                Form frm1 = new frmScheduleTest(_LocalDriveID, _TestTypeID);
                frm1.ShowDialog();
                frmVisionTestAppointments_Load(null, null);
                return;
            }

            if(LastTest.TestResult)
            {
                MessageBox.Show("This Person Already Passed this test before," +
                  "You can only retake a failed test", "Not Allowed", MessageBoxButtons.OK,
                  MessageBoxIcon.Error);

                return;
            }

            Form frm2 = new frmScheduleTest(LastTest.TestAppointInfo.LocalDrivingID,_TestTypeID);
            frm2.ShowDialog();
            frmVisionTestAppointments_Load(null, null);
        }

        private void ctrApplicationBasicInfo1_Load(object sender, EventArgs e)
        {

        }

        private void takeTestToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int TestAppoint = (int)dgvAppointment.CurrentRow.Cells[0].Value;
            Form frm = new frmTakeTest(TestAppoint, (clsTestTypes.enTestType)_TestTypeID);
            frm.ShowDialog();
         
            frmVisionTestAppointments_Load(null, null);
        }

        private void editToolStripMenuItem_Click(object sender, EventArgs e)
        {

            frmScheduleTest frm = new frmScheduleTest(_LocalDriveID
                , _TestTypeID,(int)dgvAppointment.CurrentRow.Cells[0].Value);
            
            frm.ShowDialog();
            frmVisionTestAppointments_Load(null, null);
        }
        private void dgvAppointment_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            
        }

    }
}
