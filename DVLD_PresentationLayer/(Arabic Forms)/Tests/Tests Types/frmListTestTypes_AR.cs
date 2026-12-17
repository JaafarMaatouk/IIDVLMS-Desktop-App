using DVLD_BussnessLayer;
using DVLD_PresentationLayer.Tests.TestTypes;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD_PresentationLayer._Arabic_Forms_.Tests.Tests_Types
{
    public partial class frmListTestTypes_AR : Form
    {
        private DataTable _dtAllTestTypes;
        public frmListTestTypes_AR()
        {
            InitializeComponent();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void frmListTestTypes_AR_Load(object sender, EventArgs e)
        {

            _dtAllTestTypes = clsTestType.GetAllTestTypes();
            dgvTestTypes.DataSource = _dtAllTestTypes;
            lblRecord.Text = dgvTestTypes.Rows.Count.ToString();

            dgvTestTypes.Columns[0].HeaderText = "ID";
            dgvTestTypes.Columns[1].HeaderText = "Title";
            dgvTestTypes.Columns[2].HeaderText = "Description";
            dgvTestTypes.Columns[3].HeaderText = "Fees";
        }

        private void editTestTypeToolStripMenuItem_Click(object sender, EventArgs e)
        {

            frmEditTestType_AR frm = new frmEditTestType_AR((clsTestType.enTestType)dgvTestTypes.CurrentRow.Cells[0].Value);
            frm.ShowDialog();
            frmListTestTypes_AR_Load(null, null);
        }
    }
}
