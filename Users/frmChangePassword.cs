using DVLD_Business;
using DVLD_Project.Controls;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Media.TextFormatting;

namespace DVLD_Project
{
    public partial class frmChangePassword : Form
    {
        private clsUsers _User;
        private int _UserID;
        public frmChangePassword(int UserID)
        {
            InitializeComponent();
            _UserID = UserID;

        }
        private void frmChangePassword_Load_1(object sender, EventArgs e)
        {
            _ResetDafaultValues();
            _User = clsUsers.FindByUserID(_UserID);

            if (_User == null)
            {
                MessageBox.Show("No User With UserID " + _UserID, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();

                return;
            }
            ctrLoginInfomation2.LoadUserInfo(_UserID);
        }
        private void _ResetDafaultValues()
        {
            tbCurrentPassword.Text = "";
            tbNewPassword.Text = "";
            tbConfirmPassword.Text = "";
            tbCurrentPassword.Focus();
            
        }

        private void tbCurrentPassword_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(tbCurrentPassword.Text.Trim()))
            {
                e.Cancel = true;
                errorProvider2.SetError(tbCurrentPassword, "Current Password cannot be blank");
                return;
            }
            else
            {
                errorProvider2.SetError(tbCurrentPassword, null);
            };

            if (clsDataHelper.ComputeHash(tbCurrentPassword.Text.Trim())!=_User.Password)
            {
                e.Cancel = true;
                errorProvider2.SetError(tbCurrentPassword, "Current password is wrong!");
                return;
            }
            else
            {
                errorProvider2.SetError(tbCurrentPassword, null);
            };
        }

        private void tbNewPassword_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(tbNewPassword.Text.Trim()))
            {
                e.Cancel = true;
                errorProvider2.SetError(tbNewPassword, "New Password cannot be blank");
            }
            else
            {
                errorProvider2.SetError(tbNewPassword, null);
            };
        }

        private void tbConfirmPassword_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(tbConfirmPassword.Text.Trim()))
            {
                e.Cancel = true;
                errorProvider2.SetError(tbConfirmPassword, "Confirm Password cannot be blank");
                return;
            }
            else
            {
                errorProvider2.SetError(tbConfirmPassword, null);
            };

            if (tbConfirmPassword.Text.Trim()!=tbNewPassword.Text.Trim())
            {
                e.Cancel = true;
                errorProvider2.SetError(tbConfirmPassword, "New and Confirm Password are not Similair");
                return;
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

            _User.Password = tbNewPassword.Text;
            if(_User.Save())
            {
                MessageBox.Show("Password Is Updated Successfully", "Saved",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                   _ResetDafaultValues();
              
            }
            else
            {
                MessageBox.Show("Password Is not Saved", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void ctrLoginInfomation2_Load(object sender, EventArgs e)
        {

        }
    }
}
