using DVLD.Classes;
using DVLD_Business;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD_Project
{
    public partial class frmScheduleTest : Form
    {

        private int _LocalDriveID = -1;
        private int _TestAppointID = -1;
        private int _TestTypeID = 1;

        public frmScheduleTest()
        {
            InitializeComponent();
        }

        public frmScheduleTest(int LocalDriveID,int TestTypeID,int TestAppointID=-1)
        {
            InitializeComponent();

            _LocalDriveID = LocalDriveID;
            _TestAppointID = TestAppointID;
            _TestTypeID = TestTypeID;

        }
        private void frmScheduleTest_Load(object sender, EventArgs e)
        {
            ctrScheduleTest1.TestTypeID = (clsTestTypes.enTestType)_TestTypeID;
            ctrScheduleTest1.LoadInfo(_LocalDriveID,_TestAppointID);

        }
        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

    }
}
