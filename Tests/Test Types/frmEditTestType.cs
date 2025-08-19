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
    public partial class frmEditTestType : Form
    {
        private clsTestTypes.enTestType _TestTypeID = clsTestTypes.enTestType.VisionTest;
        private clsTestTypes _TestTypes;
        public frmEditTestType(clsTestTypes.enTestType TestTypeID)
        {
            InitializeComponent();
            _TestTypeID = TestTypeID;
        }
        private void frmEditTestType_Load(object sender, EventArgs e)
        {
            _TestTypes = clsTestTypes.FindTestTypesByID(_TestTypeID);
            if(_TestTypes==null)
            {
                MessageBox.Show("No Test Type with ID: " + _TestTypeID, "Error",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            lblTestTypesID.Text = ((int)_TestTypeID).ToString();
            tbTitle.Text = _TestTypes.TestAppTitle;
            tbDescription.Text = _TestTypes.TestAppDescription;
            tbFees.Text = _TestTypes.TestAppFees.ToString();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!this.ValidateChildren())
            {
                //Here we dont continue becuase the form is not valid
                MessageBox.Show("Some fileds are not valide!, put the mouse over the red icon(s) to see the erro",
                    "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;

            }

            _TestTypes.TestAppTitle = tbTitle.Text.Trim();
            _TestTypes.TestAppDescription = tbDescription.Text.Trim();
            _TestTypes.TestAppFees = Convert.ToSingle(tbFees.Text.Trim());

            if(_TestTypes.Save())
            {
                MessageBox.Show("Test Type Updated Successfully", "Saved",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Updated Failed", "Failed",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
                
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void tbTitle_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(tbTitle.Text.Trim()))
            {
                e.Cancel = true;
                errorProvider1.SetError(tbTitle, "Title cannot be blank");
                return;
            }
            else
            {
                errorProvider1.SetError(tbTitle, null);
            };
        }

        private void tbDescription_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(tbDescription.Text.Trim()))
            {
                e.Cancel = true;
                errorProvider1.SetError(tbDescription, "Description cannot be blank");
                return;
            }
            else
            {
                errorProvider1.SetError(tbDescription, null);
            };
        }

        private void tbFees_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(tbFees.Text.Trim()))
            {
                e.Cancel = true;
                errorProvider1.SetError(tbFees, "Fees cannot be blank");
                return;
            }
            else
            {
                errorProvider1.SetError(tbFees, null);
            };

            if (!clsValidation.IsNumber(tbFees.Text.Trim()))
            {
                e.Cancel = true;
                errorProvider1.SetError(tbFees, "Invalid Number.");
            }
            else
            {
                errorProvider1.SetError(tbFees, null);
            };
        }
    }
}
