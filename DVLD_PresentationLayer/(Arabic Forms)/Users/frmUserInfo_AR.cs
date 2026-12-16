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
    public partial class frmUserInfo_AR : Form
    {
        private int _UserID = -1;

        public frmUserInfo_AR(int UserID)
        {
            _UserID = UserID;

            InitializeComponent();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();

        }

        private void ctrlUserCard_AR1_Load(object sender, EventArgs e)
        {
            ctrlUserCard_AR1.LoadUserInfo(_UserID);

        }
    }
}
