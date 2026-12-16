using DVLD_BussnessLayer;
using DVLD_PresentationLayer._Arabic_Forms_.People;
using DVLD_PresentationLayer._Arabic_Forms_.Users;
using DVLD_PresentationLayer.GlobalClasses;
using DVLD_PresentationLayer.Login;
using DVLD_PresentationLayer.People;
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

namespace DVLD_PresentationLayer._Arabic_Forms_
{
    public partial class frmMain_AR : Form
    {
        frmLogin _frmLogin;
        public frmMain_AR(frmLogin frm)
        {
            InitializeComponent();
            _frmLogin = frm;
            _ApplyPermissions();
        }

        private void _ApplyPermissions()
        {
            if (clsGlobal.CurrentUser == null)
                return;

            if (clsGlobal.CurrentUser.RoleInfo == null)
                clsGlobal.CurrentUser.RoleInfo = clsRole.Find(clsGlobal.CurrentUser.RoleID);

            if (clsGlobal.CurrentUser.RoleInfo == null)
                return;

            var role = clsGlobal.CurrentUser.RoleInfo;

            // 1. القوائم الرئيسية في الشريط العلوي
            applicationsToolStripMenuItem.Enabled = (role.CanManageLicensesAndApps || role.CanManageTests);
            peopleToolStripMenuItem.Enabled = (role.CanManageLicensesAndApps || role.CanManageUsersAndSettings);
            driversToolStripMenuItem.Enabled = (role.CanManageLicensesAndApps || role.CanManageVehicles);
            usersToolStripMenuItem.Enabled = role.CanManageUsersAndSettings;
            vehiclesToolStripMenuItem.Enabled = role.CanManageVehicles;
            // 2. القوائم الفرعية داخل Applications (مفعّلة لموظف الرخص والمدير)
            drivingLicensesServicesToolStripMenuItem.Enabled = role.CanManageLicensesAndApps;
            manageApplicationsToolStripMenuItem.Enabled = (role.CanManageLicensesAndApps || role.CanManageTests);
            detainLicensesToolStripMenuItem.Enabled = role.CanManageLicensesAndApps;
            applicationsToolStripMenuItem.DropDownItems[3].Enabled = (role.CanManageLicensesAndApps || role.CanManageUsersAndSettings); // Manage Application Types
            manageTestTypesToolStripMenuItem.Enabled = (role.CanManageLicensesAndApps || role.CanManageUsersAndSettings); // Manage Test Types
        }


        private void peopleToolStripMenuItem_Click(object sender, EventArgs e)
        {

            Form f1 = new frmPeopleList_AR();
            f1.ShowDialog();
        }

        private void usersToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form f1 = new frmListUsers_AR();
            f1.ShowDialog();
        }
    }
}
