using DVLD_PresentationLayer.Licenses.Local_Licenses.Control;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD_PresentationLayer._Arabic_Forms_.Licenses.Local_Licenses
{
    public partial class frmShowLicenseInfo_AR : Form
    {
        private int _LicenseID;
        public frmShowLicenseInfo_AR(int LicenseID)
        {
            InitializeComponent();
            _LicenseID = LicenseID;

        }


        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void frmShowLicenseInfo_AR_Load(object sender, EventArgs e)
        {
            ctrlDriverLicenseInfo_AR1.LoadInfo(_LicenseID);

        }
    }
}
