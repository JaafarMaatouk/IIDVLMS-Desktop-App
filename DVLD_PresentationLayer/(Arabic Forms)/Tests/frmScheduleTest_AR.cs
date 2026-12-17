using DVLD_BussnessLayer;
using DVLD_PresentationLayer.Tests.Control;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD_PresentationLayer._Arabic_Forms_.Tests
{
    public partial class frmScheduleTest_AR : Form
    {

        private int _LocalDrivingLicenseApplicationID = -1;
        private clsTestType.enTestType _TestTypeID = clsTestType.enTestType.VisionTest;
        private int _AppointmentID = -1;
        public frmScheduleTest_AR(int LocalDrivingLicenseApplicationID, clsTestType.enTestType TestTypeID, int AppointmentID = -1)
        {

            InitializeComponent();

            _LocalDrivingLicenseApplicationID = LocalDrivingLicenseApplicationID;
            _TestTypeID = TestTypeID;
            _AppointmentID = AppointmentID;


        }


        private void btnClsoe_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void frmScheduleTest_AR_Load(object sender, EventArgs e)
        {

            crlScheduleTest_AR1.TestTypeID = _TestTypeID;
            crlScheduleTest_AR1.LoadInfo(_LocalDrivingLicenseApplicationID, _AppointmentID);

        }
    }
}
