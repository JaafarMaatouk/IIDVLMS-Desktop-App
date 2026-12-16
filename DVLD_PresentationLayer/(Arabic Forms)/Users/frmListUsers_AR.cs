using DVLD_BussnessLayer;
using DVLD_PresentationLayer.Users;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD_PresentationLayer._Arabic_Forms_.Users
{
    public partial class frmListUsers_AR : Form
    {
        private static DataTable _dtAllUsers;

        public frmListUsers_AR()
        {
            InitializeComponent();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void frmListUsers_AR_Load(object sender, EventArgs e)
        {

            _dtAllUsers = clsUser.GetAllUsers();
            dgvUsers.DataSource = _dtAllUsers;
            cbFilterBy.SelectedIndex = 0;
            lblRecordsCount.Text = dgvUsers.Rows.Count.ToString();

            dgvUsers.Columns[0].HeaderText = "User ID";

            dgvUsers.Columns[1].HeaderText = "Person ID";

            dgvUsers.Columns[2].HeaderText = "Full Name";

            dgvUsers.Columns[3].HeaderText = "UserName";

            dgvUsers.Columns[4].HeaderText = "Is Active";


        }

        private void txtFilterValue_TextChanged(object sender, EventArgs e)
        {

            string FilterColumn = "";
            //Map Selected Filter to real Column name 
            switch (cbFilterBy.Text)
            {
                case "معرف المستخدم":
                    {
                        FilterColumn = "UserID";
                        break;
                    }
                case "اسم المستخدم":
                    {
                        FilterColumn = "UserName";
                        break;
                    }
                case "معرف الشخص":
                    {
                        FilterColumn = "PersonID";
                        break;

                    }
                case "الاسم الكامل":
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

            //Reset the filters in case nothing selected or filter value conains nothing.
            if (txtFilterValue.Text.Trim() == "" || FilterColumn == "None")
            {
                _dtAllUsers.DefaultView.RowFilter = "";
                lblRecordsCount.Text = dgvUsers.Rows.Count.ToString();
                return;
            }


            if (FilterColumn != "FullName" && FilterColumn != "UserName")
                //in this case we deal with numbers not string.
                _dtAllUsers.DefaultView.RowFilter = string.Format("[{0}] = {1}", FilterColumn, txtFilterValue.Text.Trim());
            else
                _dtAllUsers.DefaultView.RowFilter = string.Format("[{0}] LIKE '{1}%'", FilterColumn, txtFilterValue.Text.Trim());

            lblRecordsCount.Text = _dtAllUsers.Rows.Count.ToString();

        }

        private void cbIsActive_SelectedIndexChanged(object sender, EventArgs e)
        {

            string FilterColumn = "IsActive";
            string FilterValue = cbIsActive.Text;

            switch (FilterValue)
            {
                case "الكل":
                    break;
                case "نعم":
                    FilterValue = "1";
                    break;
                case "لا":
                    FilterValue = "0";
                    break;
            }


            if (FilterValue == "All")
                _dtAllUsers.DefaultView.RowFilter = "";
            else
                //in this case we deal with numbers not string.
                _dtAllUsers.DefaultView.RowFilter = string.Format("[{0}] = {1}", FilterColumn, FilterValue);

            lblRecordsCount.Text = _dtAllUsers.Rows.Count.ToString();



        }

        private void cbFilterBy_SelectedIndexChanged(object sender, EventArgs e)
        {


            if (cbFilterBy.Text == "هل هو نشط؟")
            {
                txtFilterValue.Visible = false;
                cbIsActive.Visible = true;
                cbIsActive.Focus();
                cbIsActive.SelectedIndex = 0;
            }

            else

            {

                txtFilterValue.Visible = (cbFilterBy.Text != "لا شيء");
                cbIsActive.Visible = false;
                txtFilterValue.Text = "";
                txtFilterValue.Focus();
            }
        }

        private void txtFilterValue_KeyPress(object sender, KeyPressEventArgs e)
        {

            //we allow number incase person id or user id is selected.
            if (cbFilterBy.Text == "Person ID" || cbFilterBy.Text == "User ID")
                e.Handled = !char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar);

        }

        private void deleteUserToolStripMenuItem_Click(object sender, EventArgs e)
        {

            int UserID = (int)dgvUsers.CurrentRow.Cells[0].Value;
            if (clsUser.DeleteUser(UserID))
            {
                if (MessageBox.Show("Are you sure to delete this User by ID [" + UserID + "]", "Confirm", MessageBoxButtons.OKCancel, MessageBoxIcon.Exclamation) == DialogResult.OK)
                {
                    MessageBox.Show("User has been deleted successfully", "Deleted", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    frmListUsers_AR_Load(null, null);
                }
            }

            else
                MessageBox.Show("User is not delted due to data connected to it.", "Faild", MessageBoxButtons.OK, MessageBoxIcon.Error);

        }

        private void btnAddUser_Click(object sender, EventArgs e)
        {

            frmAddUpdateUser_AR f1 = new frmAddUpdateUser_AR();
            f1.ShowDialog();
            frmListUsers_AR_Load(null, null);

        }

        private void addNewUserToolStripMenuItem_Click(object sender, EventArgs e)
        {

            frmAddUpdateUser_AR f1 = new frmAddUpdateUser_AR();
            f1.ShowDialog();
            frmListUsers_AR_Load(null, null);
        }

        private void editToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmAddUpdateUser_AR f1 = new frmAddUpdateUser_AR((int)dgvUsers.CurrentRow.Cells[0].Value);
            f1.ShowDialog();
            frmListUsers_AR_Load(null, null);
        }

        private void changePasswordToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmChangePaasword_AR f1 = new frmChangePaasword_AR((int)dgvUsers.CurrentRow.Cells[0].Value);
            f1.ShowDialog();
        }

        private void showDetailsToolStripMenuItem_Click(object sender, EventArgs e)
        {

            frmUserInfo_AR f1 = new frmUserInfo_AR((int)dgvUsers.CurrentRow.Cells[0].Value);
            f1.ShowDialog();
        }
    }
}
