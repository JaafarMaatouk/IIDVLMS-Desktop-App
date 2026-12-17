using DVLD_PresentationLayer.Licenses.Control;
using DVLD_PresentationLayer.People.control;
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
    public partial class frmShowPersonLicenseHistory_AR : Form
    {
        private int _PersonID = -1;

        public frmShowPersonLicenseHistory_AR()
        {
            InitializeComponent();
        }
        public frmShowPersonLicenseHistory_AR(int PersonID)
        {
            InitializeComponent();
            _PersonID = PersonID;
        }
        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void frmShowPersonLicenseHistory_AR_Load(object sender, EventArgs e)
        {

            if (_PersonID != -1)
            {
                ctrlPersonCardWithFilter_AR1.LoadPersonInfo(_PersonID);
                ctrlPersonCardWithFilter_AR1.FilterEnabled = false;
                ctrlDriverLicenses_AR1.LoadInfoByPersonID(_PersonID);
            }
            else
            {
                ctrlPersonCardWithFilter_AR1.Enabled = true;
                ctrlPersonCardWithFilter_AR1.FilterFocus();
            }



        }
        private void ctrlPersonCardWithFilter1_OnPersonSelected(int obj)
        {
            _PersonID = obj;
            if (_PersonID == -1)
            {
                ctrlDriverLicenses_AR1.Clear();
            }
            else
                ctrlDriverLicenses_AR1.LoadInfoByPersonID(_PersonID);

        }
    }
}
