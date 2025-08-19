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
    public partial class frmEditAppFees : Form
    {
        private int _AppTypeID = -1;
        private clsAppTypes _AppTypes;
        public frmEditAppFees(int AppTypeID)
        {
            InitializeComponent();
            _AppTypeID = AppTypeID;
        }

        private void _ResetValues()
        {
            tbTitle.Text = "";
            tbFees.Text = "";
        }

        private void _LoadData()
        {

            _AppTypes = clsAppTypes.FindApplicationTypes(_AppTypeID);
            if (_AppTypes == null)
            {
                _ResetValues();
                MessageBox.Show("Application Type Not Exist with " + _AppTypes,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            _FillData();
        }
        private void _FillData()
        {
            lblAppTypeID.Text = _AppTypes.ApplicationTypeID.ToString();
            tbTitle.Text = _AppTypes.ApplicationTypeName;
            tbFees.Text = _AppTypes.ApplicationFees.ToString();
        }
        private void frmEditAppFees_Load(object sender, EventArgs e)
        {
            _LoadData();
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

            _AppTypes.ApplicationTypeName = tbTitle.Text.Trim();
            _AppTypes.ApplicationFees = Convert.ToSingle(tbFees.Text.Trim());

            if (_AppTypes.Save())
            {
                MessageBox.Show("Data Saves Successfully", "Saved",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Data Not Saved", "Error",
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

            if(!clsValidation.IsNumber(tbFees.Text.Trim()))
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
