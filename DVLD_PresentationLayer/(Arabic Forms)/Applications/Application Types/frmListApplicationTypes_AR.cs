using DVLD_BussnessLayer;
using DVLD_PresentationLayer.Applications.ApplicationTypes;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD_PresentationLayer._Arabic_Forms_.Applications.Application_Types
{
    public partial class frmListApplicationTypes_AR : Form
    {

        private DataTable _dtAllApplicationTypes;
        public frmListApplicationTypes_AR()
        {
            InitializeComponent();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void frmListApplicationTypes_AR_Load(object sender, EventArgs e)
        {

            _dtAllApplicationTypes = clsApplicationType.GetAllApplicationTypes();
            dgvApplicationTypes.DataSource = _dtAllApplicationTypes;
            lblRecord.Text = dgvApplicationTypes.Rows.Count.ToString();

            dgvApplicationTypes.Columns[0].HeaderText = "ID";

            dgvApplicationTypes.Columns[1].HeaderText = "Title";

            dgvApplicationTypes.Columns[2].HeaderText = "Fees";

        }

        private void editApplicationTypeToolStripMenuItem_Click(object sender, EventArgs e)
        {

            frmEditApplicationType_AR frm = new frmEditApplicationType_AR((int)dgvApplicationTypes.CurrentRow.Cells[0].Value);
            frm.ShowDialog();
            frmListApplicationTypes_AR_Load(null, null);
        }
    }
}
