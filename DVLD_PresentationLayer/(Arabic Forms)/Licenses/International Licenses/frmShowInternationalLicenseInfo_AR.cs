using DVLD_PresentationLayer.Licenses.International_Licenses.Control;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD_PresentationLayer._Arabic_Forms_.Licenses.International_Licenses
{
    public partial class frmShowInternationalLicenseInfo_AR : Form
    {

        private int _InternationalLicenseID;
        public frmShowInternationalLicenseInfo_AR(int InternationalLicenseID)
        {
            InitializeComponent();
            _InternationalLicenseID = InternationalLicenseID;

        }


        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void frmShowInternationalLicenseInfo_AR_Load(object sender, EventArgs e)
        {
            ctrlDriverInternationalLicense_AR1.LoadInfo(_InternationalLicenseID);

        }
    }
}
