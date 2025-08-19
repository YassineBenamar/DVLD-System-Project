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
    public partial class frmAddNewUser : Form
    {
       
        public enum enMode { Add=0,Update=1};
        private enMode _Mode;

        clsUsers _User;

        private int _UserID = -1;
        public frmAddNewUser()
        {
            InitializeComponent();
            _Mode = enMode.Add;
        }
        public frmAddNewUser(int UserID)
        {
            InitializeComponent();
            _Mode = enMode.Update;
            _UserID = UserID;
           
        }
        private void _ResetDefaultValues()
        {
            if(_Mode==enMode.Add)
            {
                lblText.Text = "Add New User";
                this.Text = "Add New User";
                _User = new clsUsers();

                tpLoginInfo.Enabled = false;
                ctrPersonCardWithFilter1.FilterFocus();
            }
            else
            {
                lblText.Text = "Update User";
                this.Text = "Update User";

                tpLoginInfo.Enabled = true;
                btnSave.Enabled = true;
            }

            tbUserName.Text = "";
            tbPassword.Text = "";
            tbConfirmPassword.Text = "";
            checkIsActive.Checked = true;
        }
        private void _LoadData()
        {
            _User = clsUsers.FindByUserID(_UserID);
            ctrPersonCardWithFilter1.FilterEnabled = false;
            if(_User==null)
            {
                MessageBox.Show("No User With ID = " + _User, "User Not Found",
                    MessageBoxButtons.OK,MessageBoxIcon.Exclamation);
                this.Close();

                return;
            }

            lblUserID.Text = _User.UserID.ToString();
            tbUserName.Text = _User.UserName;
            tbPassword.Text = _User.Password;
            tbConfirmPassword.Text = _User.Password;
            checkIsActive.Checked = _User.IsActive;
            ctrPersonCardWithFilter1.LoadPersonInfo(_User.PersonID);

        }

        private void frmAddNewUser_Load(object sender, EventArgs e)
        {
            _ResetDefaultValues();

            if(_Mode==enMode.Update)
            _LoadData();
        }

        private void btnPersonInfoNext_Click(object sender, EventArgs e)
        {
          if(_Mode==enMode.Update)
            {
                //btnSave.Enabled = true;
                //tpLoginInfo.Enabled = true;
                 tcUserInfo.SelectedTab = tcUserInfo.TabPages["tpLoginInfo"];
                return;
            }

                if (ctrPersonCardWithFilter1.PersonID != -1)
                {
                    if (clsUsers.IsUserExistForPersonID(ctrPersonCardWithFilter1.PersonID))
                    {
                        MessageBox.Show("Selected Person already has a User, Choose another one",
                            "Select another Perosn", MessageBoxButtons.OK, MessageBoxIcon.Error);

                        ctrPersonCardWithFilter1.FilterFocus();
                    }
                    else
                    {
                        btnSave.Enabled = true;
                        tpLoginInfo.Enabled = true;
                        tcUserInfo.SelectedTab = tcUserInfo.TabPages["tpLoginInfo"];
                    }
                }
                else

                {
                MessageBox.Show("Please Select a Person", "Select a Person",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);

                ctrPersonCardWithFilter1.FilterFocus();
                }
          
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

            _User.PersonID = ctrPersonCardWithFilter1.PersonID;
            _User.UserName = tbUserName.Text.Trim();
            _User.Password = tbPassword.Text.Trim();
            _User.IsActive = checkIsActive.Checked;

            if(_User.Save())
            {
                lblUserID.Text = _User.UserID.ToString();

               // _Mode = enMode.Update;
                lblText.Text = "Update User";
                MessageBox.Show("Data Saves Successfully.", "Saved",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Error: Data Is Not Saved Successfully", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void tbUserName_Validating(object sender, CancelEventArgs e)
                    {
            if (string.IsNullOrEmpty(tbUserName.Text.Trim()))
            {
                e.Cancel = true;
                errorProvider1.SetError(tbUserName, "UserName Cannot be Blank!");
                return;
            }
            else
            {
                errorProvider1.SetError(tbUserName, null);
            }

            if (_Mode == enMode.Add)

            {

                if (clsUsers.IsUserExists(tbUserName.Text.Trim()))
                {
                    e.Cancel = true;
                    errorProvider1.SetError(tbUserName, "UserName is Exist, Try Another One!");

                }

                else
                {
                    //e.Cancel = false;
                    errorProvider1.SetError(tbUserName, null);
                }
            }

                if(_Mode==enMode.Update)
            {
                if(_User.UserName!=tbUserName.Text.Trim())

                { 
                if(clsUsers.IsUserExists(tbUserName.Text.Trim()))
                {
                    e.Cancel = true;
                    errorProvider1.SetError(tbUserName, "username is used by another user");
                    return;
                }
                else
                {
                    errorProvider1.SetError(tbUserName, null);
                };
                }
            
            }

        }

        private void tbPassword_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(tbPassword.Text.Trim()))
            {
                e.Cancel = true;
                errorProvider1.SetError(tbPassword, "Password Cannot be Blank!");
            }
            else
            {
                //e.Cancel = false;
                errorProvider1.SetError(tbPassword, null);
            }
        }

        private void tbConfirmPassword_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(tbConfirmPassword.Text.Trim()))

            {
                e.Cancel = true;
                errorProvider1.SetError(tbConfirmPassword, "Confrim Password Cannot be Blank!");
                return;
            }

            if (tbConfirmPassword.Text.Trim() != tbPassword.Text.Trim())
            {
                e.Cancel = true;
                errorProvider1.SetError(tbConfirmPassword, "Password Confirmation does not match Password!");
            }

            else
            {
                //e.Cancel = false;
                errorProvider1.SetError(tbConfirmPassword, null);
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void frmAddNewUser_Activated(object sender, EventArgs e)
        {
            ctrPersonCardWithFilter1.FilterFocus();
        }
    }
}
