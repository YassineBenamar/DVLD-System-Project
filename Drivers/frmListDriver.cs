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
    public partial class frmListDriver : Form
    {
        private DataTable _dtListAllDrivers;
        public frmListDriver()
        {
            InitializeComponent();
        }

        private void frmListDriver_Load(object sender, EventArgs e)
        {
            cbFiltration.SelectedIndex = 0;

            _dtListAllDrivers = clsDrivers.GetAllDrivers();
            dgvAllDrivers.DataSource = _dtListAllDrivers;

            txtReccords.Text = dgvAllDrivers.Rows.Count.ToString();

            if (dgvAllDrivers.Rows.Count > 0)
            {
                dgvAllDrivers.Columns[0].HeaderText = "Driver ID";
                dgvAllDrivers.Columns[0].Width = 100;

                dgvAllDrivers.Columns[1].HeaderText = "Person ID";
                dgvAllDrivers.Columns[1].Width = 100;

                dgvAllDrivers.Columns[2].HeaderText = "National No.";
                dgvAllDrivers.Columns[2].Width = 100;

                dgvAllDrivers.Columns[3].HeaderText = "Full Name";
                dgvAllDrivers.Columns[3].Width = 200;

                dgvAllDrivers.Columns[4].HeaderText = "Date";
                dgvAllDrivers.Columns[4].Width = 100;

                dgvAllDrivers.Columns[5].HeaderText = "Active Licenses";
                dgvAllDrivers.Columns[5].Width = 120;
                
            }
        }
        private void txtFiltr_TextChanged(object sender, EventArgs e)
        {
            string FilterColumn = "";

            switch (cbFiltration.Text)
            {
                case "Driver ID":
                    {
                        FilterColumn = "DriverID";
                        break;
                    }

                case "Person ID":
                    {
                        FilterColumn = "PersonID";
                        break;
                    }

                case "National No":
                    {
                        FilterColumn = "NationalNo";
                        break;
                    }

                case "Full Name":
                    {
                        FilterColumn = "FullName";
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
                _dtListAllDrivers.DefaultView.RowFilter = "";
                txtReccords.Text = _dtListAllDrivers.Rows.Count.ToString();
                return;
            }

            if (FilterColumn == "DriverID"||FilterColumn=="PersonID")

                _dtListAllDrivers.DefaultView.RowFilter = string.Format("[{0}] = {1}", FilterColumn, txtFiltr.Text.Trim());
            else
                _dtListAllDrivers.DefaultView.RowFilter = string.Format("[{0}] LIKE '{1}%'", FilterColumn, txtFiltr.Text.Trim());

            txtReccords.Text = _dtListAllDrivers.Rows.Count.ToString();
        }

        private void cbFiltration_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtFiltr.Visible = (cbFiltration.Text != "None");

            if(txtFiltr.Visible)
            {
                txtFiltr.Text = "";
                txtFiltr.Focus();
            }
        }

        private void txtFiltr_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (cbFiltration.Text == "Driver ID"||cbFiltration.Text=="Person ID")
            {
                e.Handled = !char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar);
            }
        }

        private void showDetailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmPersonDetails frm = new frmPersonDetails((int)dgvAllDrivers.CurrentRow.Cells[1].Value);
            frm.ShowDialog();
        }

        private void showPersonLicenseHistoryToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmShowPersonLicenseHistory frm = new frmShowPersonLicenseHistory((int)dgvAllDrivers.CurrentRow.Cells[1].Value);
            frm.ShowDialog();
        }
    }
}
