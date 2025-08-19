using DVLD.Classes;
using DVLD_Business;
using Microsoft.Win32;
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
    public partial class frmLogin : Form
    {

        public frmLogin()
        {
            InitializeComponent();
        }

        private void frmLogin_Load(object sender, EventArgs e)
        {
            string UserName = "", Password = "";
            if(clsGlobal.GetStoredCredential(ref UserName,ref Password))
            {
                tbUserName.Text = UserName;
                tbPassword.Text = Password;
                chkRemember.Checked = true;
            }
            else
            {
                chkRemember.Checked = false;
            }

        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
          
                string Password = clsDataHelper.ComputeHash(tbPassword.Text.Trim());
            
                clsUsers User = clsUsers.FindByUserAndPassword(tbUserName.Text.Trim(), Password);

                if (User != null)
                {
                    if (chkRemember.Checked)
                    {

                    clsGlobal.RememberUsernameAndPassword(tbUserName.Text.Trim(), tbPassword.Text.Trim());
           
                    }
                    else
                    {
                        clsGlobal.RememberUsernameAndPassword("", "");
                    }

                    if (!User.IsActive)
                    {
                        tbUserName.Focus();
                        MessageBox.Show("Your accound is not Active, Contact Admin.", "In Active Account", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                    this.Hide();
                    clsGlobal.CurrentUser = User;
                    frmMain frm = new frmMain(this);
                    frm.ShowDialog();
                }
                else
                {
                    tbUserName.Focus();
                    MessageBox.Show("Invalid Username/Password.", "Wrong Credintials", MessageBoxButtons.OK, MessageBoxIcon.Error);

                }
        
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }


      
         

    
}
