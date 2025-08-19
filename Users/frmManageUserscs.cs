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

namespace DVLD_Project
{
    public partial class frmManageUserscs : Form
    {
        private static DataTable _dtAllUsers = clsUsers.GetAllUsers();

        public frmManageUserscs()
        {
            InitializeComponent();
        }
        private void _RefreshListUsers()
        {
            _dtAllUsers = clsUsers.GetAllUsers();
            dgvAllUsers.DataSource = _dtAllUsers;

            txtReccords.Text = dgvAllUsers.Rows.Count.ToString();
        }


        private void frmManageUserscs_Load(object sender, EventArgs e)
        {
            _RefreshListUsers();
            cbFiltration.SelectedIndex = 0;


            if (dgvAllUsers.Rows.Count > 0)
            {
                dgvAllUsers.Columns[0].HeaderText = "User ID";
                dgvAllUsers.Columns[0].Width = 100;

                dgvAllUsers.Columns[1].HeaderText = "Person ID";
                dgvAllUsers.Columns[1].Width = 100;

                dgvAllUsers.Columns[2].HeaderText = "Full Name";
                dgvAllUsers.Columns[2].Width = 250;

                dgvAllUsers.Columns[3].HeaderText = "User Name";
                dgvAllUsers.Columns[3].Width = 150;

                dgvAllUsers.Columns[4].HeaderText = "Is Active";
                dgvAllUsers.Columns[4].Width = 100;
            }
        }
     
        private void btnAddNew_Click(object sender, EventArgs e)
        {
            Form frm = new frmAddNewUser();
            frm.ShowDialog();
            frmManageUserscs_Load(null, null);
           
        }

        private void txtFiltr_TextChanged(object sender, EventArgs e)
        {
            string FilterColumn = "";

            switch (cbFiltration.Text)
            {
                case "User ID":
                    {
                        FilterColumn = "UserID";
                        break;
                    }
                case "Person ID":
                    {
                        FilterColumn = "PersonID";
                        break;
                    }
                case "Full Name":
                    {
                        FilterColumn = "FullName";
                        break;
                    }
                case "User Name":
                    {
                        FilterColumn = "UserName";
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
                _dtAllUsers.DefaultView.RowFilter = "";
                txtReccords.Text = dgvAllUsers.Rows.Count.ToString();
                return;
            }

            if (FilterColumn == "PersonID" || FilterColumn == "UserID")
                _dtAllUsers.DefaultView.RowFilter = string.Format("[{0}] = {1}", FilterColumn, txtFiltr.Text.Trim());
            else
                _dtAllUsers.DefaultView.RowFilter = string.Format("[{0}] LIKE '{1}%'", FilterColumn, txtFiltr.Text.Trim());

            txtReccords.Text = dgvAllUsers.Rows.Count.ToString();
        }

        private void txtFiltr_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (cbFiltration.Text == "Person ID" || cbFiltration.Text == "User ID")

                e.Handled = !char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar);
        }
    
        private void cbFiltration_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbFiltration.Text == "Is Active")
            {
                txtFiltr.Visible = false;
                cbIsActive.Visible = true;
                cbIsActive.Focus();
                cbIsActive.SelectedIndex = 0;

            }
            else
            {

                txtFiltr.Visible = (cbFiltration.Text != "None");
                cbIsActive.Visible = false;

                txtFiltr.Text = "";
                txtFiltr.Focus();
               
            }
        }

        private void cbIsActive_SelectedIndexChanged(object sender, EventArgs e)
        {
            string FilterColumn = "IsActive";
            string FilterValue = cbIsActive.Text;

            switch (FilterValue)
            {
                case "All":
                    break;
                case "Yes":
                    FilterValue = "1";
                    break;
                case "No":
                    FilterValue = "0";
                    break;
            }


            if (FilterValue == "All")
                _dtAllUsers.DefaultView.RowFilter = "";
            else
                //in this case we deal with numbers not string.
                _dtAllUsers.DefaultView.RowFilter = string.Format("[{0}] = {1}", FilterColumn, FilterValue);

            txtReccords.Text = _dtAllUsers.Rows.Count.ToString();
        }

        private void showDetailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form frm = new frmUserInfo((int)dgvAllUsers.CurrentRow.Cells[0].Value);
            frm.ShowDialog();

        }

        private void addToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form frm = new frmAddNewUser();
            frm.ShowDialog();
            frmManageUserscs_Load(null,null);
        }

        private void updateToolStripMenuItem_Click(object sender, EventArgs e)
        {

            frmAddNewUser frm = new frmAddNewUser((int)dgvAllUsers.CurrentRow.Cells[0].Value);
            frm.ShowDialog();
            frmManageUserscs_Load(null, null);
        }

        private void changePasswordToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form frm = new frmChangePassword((int)dgvAllUsers.CurrentRow.Cells[0].Value);
            frm.ShowDialog();
        }

        private void deleteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (clsUsers.IsUserExists((int)dgvAllUsers.CurrentRow.Cells[0].Value))
            {
                if (clsUsers._DeleteUser((int)dgvAllUsers.CurrentRow.Cells[0].Value))
                {
                    MessageBox.Show("User has been Deleted Successfully", "Deleted",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    frmManageUserscs_Load(null, null);
                }
                else
                {
                    MessageBox.Show("User is not delete due to data connected it ",
                        "Failed", MessageBoxButtons.OK,MessageBoxIcon.Error);
                }
            }
            else
            {
                MessageBox.Show("There is no User to delete", "Failed", MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
            }
        }

        private void dgvAllUsers_CellContentDoubleClick(object sender, DataGridViewCellEventArgs e)
        {

            Form frm = new frmUserInfo((int)dgvAllUsers.CurrentRow.Cells[0].Value);
            frm.ShowDialog();
        }
    }
}
