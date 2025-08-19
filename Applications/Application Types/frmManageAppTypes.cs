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
    public partial class frmManageAppTypes : Form
    {
        private DataTable _dtAppTypes;
        public frmManageAppTypes()
        {
            InitializeComponent();
        }

        private void _RefreshList()
        {
            _dtAppTypes = clsAppTypes.GetAllAppTypes();
            dgvAllAppTypes.DataSource = _dtAppTypes;
            txtReccords.Text = dgvAllAppTypes.Rows.Count.ToString();
        }
        private void frmManageAppTypes_Load(object sender, EventArgs e)
        {
            _RefreshList();

            if(dgvAllAppTypes.Rows.Count>0)
            {
                dgvAllAppTypes.Columns[0].HeaderText = "ID";
                dgvAllAppTypes.Columns[0].Width = 150;

                dgvAllAppTypes.Columns[1].HeaderText = "Title";
                dgvAllAppTypes.Columns[1].Width = 250;

                dgvAllAppTypes.Columns[2].HeaderText = "Fees";
                dgvAllAppTypes.Columns[2].Width = 150;
         
            }

        }

        private void editToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form frm = new frmEditAppFees((int)dgvAllAppTypes.CurrentRow.
                Cells[0].Value);
            frm.ShowDialog();
            _RefreshList();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
