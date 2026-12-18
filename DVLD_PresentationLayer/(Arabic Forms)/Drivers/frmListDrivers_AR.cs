using DVLD_BussnessLayer;
using DVLD_PresentationLayer._Arabic_Forms_.Licenses.Local_Licenses;
using DVLD_PresentationLayer._Arabic_Forms_.People;
using DVLD_PresentationLayer.Licenses;
using DVLD_PresentationLayer.People;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD_PresentationLayer._Arabic_Forms_.Drivers
{
    public partial class frmListDrivers_AR : Form
    {
        private DataTable _dtAllDrivers;

        public frmListDrivers_AR()
        {
            InitializeComponent();
        }

       

       

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void frmListDrivers_AR_Load(object sender, EventArgs e)
        {

            cbFilterBy.SelectedIndex = 0;
            _dtAllDrivers = clsDriver.GetAllDrivers();
            dgvDrivers.DataSource = _dtAllDrivers;
            lblRecordsCount.Text = dgvDrivers.Rows.Count.ToString();
            if (dgvDrivers.Rows.Count > 0)
            {
                dgvDrivers.Columns[0].HeaderText = "Driver ID";

                dgvDrivers.Columns[1].HeaderText = "Person ID";

                dgvDrivers.Columns[2].HeaderText = "National No.";

                dgvDrivers.Columns[3].HeaderText = "Full Name";

                dgvDrivers.Columns[4].HeaderText = "Date";

                dgvDrivers.Columns[5].HeaderText = "Active Licenses";
            }
        }

        private void cbFilterBy_SelectedIndexChanged(object sender, EventArgs e)
        {

            txtFilterValue.Visible = (cbFilterBy.Text != "لا شيء");


            if (cbFilterBy.Text == "لا شيء")
            {
                txtFilterValue.Enabled = false;
            }
            else
                txtFilterValue.Enabled = true;

            txtFilterValue.Text = "";
            txtFilterValue.Focus();
        }

        private void txtFilterValue_TextChanged(object sender, EventArgs e)
        {


            string FilterColumn = "";
            //Map Selected Filter to real Column name 
            switch (cbFilterBy.Text)
            {
                case "رقم السائق":
                    FilterColumn = "DriverID";
                    break;

                case "رقم الشخص":
                    FilterColumn = "PersonID";
                    break;

                case "الرقم الوطني":
                    FilterColumn = "NationalNo";
                    break;


                case "الاسم الكامل":
                    FilterColumn = "FullName";
                    break;

                default:
                    FilterColumn = "None";
                    break;

            }

            //Reset the filters in case nothing selected or filter value conains nothing.
            if (txtFilterValue.Text.Trim() == "" || FilterColumn == "None")
            {
                _dtAllDrivers.DefaultView.RowFilter = "";
                lblRecordsCount.Text = dgvDrivers.Rows.Count.ToString();
                return;
            }


            if (FilterColumn != "FullName" && FilterColumn != "NationalNo")
                //in this case we deal with numbers not string.
                _dtAllDrivers.DefaultView.RowFilter = string.Format("[{0}] = {1}", FilterColumn, txtFilterValue.Text.Trim());
            else
                _dtAllDrivers.DefaultView.RowFilter = string.Format("[{0}] LIKE '{1}%'", FilterColumn, txtFilterValue.Text.Trim());

            lblRecordsCount.Text = _dtAllDrivers.Rows.Count.ToString();

        }

        private void txtFilterValue_KeyPress(object sender, KeyPressEventArgs e)
        {

            //we allow number incase person id or user id is selected.
            if (cbFilterBy.Text == "رقم السائق" || cbFilterBy.Text == "رقم الشخص")
                e.Handled = !char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar);

        }

        private void showDetailsToolStripMenuItem_Click(object sender, EventArgs e)
        {

            int PersonID = (int)dgvDrivers.CurrentRow.Cells[1].Value;
            frmShowPersonInfo_AR frm = new frmShowPersonInfo_AR(PersonID);
            frm.ShowDialog();
            //refresh
            frmListDrivers_AR_Load(null, null);
        }

        private void showPersonLicenseHistoryToolStripMenuItem_Click(object sender, EventArgs e)
        {

            int PersonID = (int)dgvDrivers.CurrentRow.Cells[1].Value;


            frmShowPersonLicenseHistory_AR frm = new frmShowPersonLicenseHistory_AR(PersonID);
            frm.ShowDialog();
        }
    }
}
