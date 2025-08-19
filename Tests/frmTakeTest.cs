using DVLD.Classes;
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
    public partial class frmTakeTest : Form
    {
        private int _TestAppointID;
        private clsTestTypes.enTestType _TestTypeID;

        private int _TestID = -1;
        private clsTests _Test;
        public frmTakeTest(int TestAppointID,clsTestTypes.enTestType TestTypeID)
        {
            InitializeComponent();
            _TestAppointID = TestAppointID;
            _TestTypeID = TestTypeID;
        }
        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void frmTakeTest_Load(object sender, EventArgs e)
        {
            ctrSecheduledTest1.TestTypeID = _TestTypeID;
            ctrSecheduledTest1.LoadInfo(_TestAppointID);

            if (ctrSecheduledTest1.TestAppointmentID == -1)
                btnSave.Enabled = false;
            else
                btnSave.Enabled = true;

            int TestID = ctrSecheduledTest1.TestID;

            if(TestID!=-1)
            {
                _Test = clsTests.FindByTestID(TestID);

                if (_Test.TestResult)
                    rbPass.Checked = true;
                else
                    rbFail.Checked = true;
                
                txtNotes.Text = _Test.Notes;
                lblSubTitle.Visible = true;
                rbFail.Enabled = false;
                rbPass.Enabled = false;
            }
            else
            {
                _Test = new clsTests();
            }
           
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you Sure You want to save ?,You cannot change" +
                  " after that", "Confirm", MessageBoxButtons.OKCancel, MessageBoxIcon.Warning
                  ) == DialogResult.No)
            {
                return;
            }

            _Test.TestAppointmentID = _TestAppointID;
            _Test.TestResult = rbPass.Checked;
            _Test.Notes = txtNotes.Text.Trim();
            _Test.CreatedByUserID = clsGlobal.CurrentUser.UserID;

                {
                if (_Test.Save())
                {
                    MessageBox.Show("Data Saved Successfully", "Saved", MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                    btnSave.Enabled = false;
                }
                else
                {
                    MessageBox.Show("Error: Data Not Saved", "Error", MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }

                }
            

        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
