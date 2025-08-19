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

namespace DVLD_Project.Users
{
    public partial class ctrUserCard : UserControl
    {
        private clsUsers _User;
        private int _UserID=-1;
        public int UserID
        {
            get { return _UserID; }
        }
        public ctrUserCard()
        {
            InitializeComponent();
           
        }
        //public ctrLoginInfomation(int UserID)
        //{
        //    InitializeComponent();
        //    _UserID = UserID;
        //}

        private void ctrLoginInfomation_Load(object sender, EventArgs e)
        {
            
        }
        private void ResetUserInfo()
        {
            ctrPersonDetails1.ResetPersonInfo();
            lblUserID.Text = "-1";
            lblUserName.Text = "[???]";
            lblIsActive.Text = "[???]";
        }
        private void _FillUserInfo()
        {
            ctrPersonDetails1.LoadPersonInfo(_User.PersonID);
            lblUserID.Text = _User.UserID.ToString();
            lblUserName.Text = _User.UserName.ToString();

            if (_User.IsActive)
                lblIsActive.Text = "Yes";
            else
                lblIsActive.Text = "No";

        }
        public void LoadUserInfo(int UserID)
        {
            _User = clsUsers.FindByUserID(UserID);
            if(_User==null)
            {
                ResetUserInfo();
                MessageBox.Show("User Not Found"+UserID.ToString(),"Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            _FillUserInfo();
        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void ctrPersonDetails1_Load(object sender, EventArgs e)
        {

        }
    }
}
