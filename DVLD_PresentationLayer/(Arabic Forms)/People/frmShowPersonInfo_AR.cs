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

namespace DVLD_PresentationLayer._Arabic_Forms_.People
{
    public partial class frmShowPersonInfo_AR : Form
    {

        public frmShowPersonInfo_AR(int PersonID)
        {
            InitializeComponent();
            ctrlPersonCard_AR1.LoadPersonInfo(PersonID);

        }

        public frmShowPersonInfo_AR(string NationalNo)
        {
            InitializeComponent();
            ctrlPersonCard_AR1.LoadPersonInfo(NationalNo);
        }
        public frmShowPersonInfo_AR()
        {
            InitializeComponent();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();   
        }
    }
}
