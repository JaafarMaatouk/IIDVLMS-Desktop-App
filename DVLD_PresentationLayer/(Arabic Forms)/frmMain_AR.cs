using DVLD_BussnessLayer;
using DVLD_PresentationLayer._Arabic_Forms_.Applications.Application_Types;
using DVLD_PresentationLayer._Arabic_Forms_.Applications.International_License;
using DVLD_PresentationLayer._Arabic_Forms_.Applications.Local_Driving_Licenses;
using DVLD_PresentationLayer._Arabic_Forms_.Applications.Renew_Local_License;
using DVLD_PresentationLayer._Arabic_Forms_.Applications.ReplaceLostOrDamagedLicense;
using DVLD_PresentationLayer._Arabic_Forms_.Applications.Rlease_Detained_License;
using DVLD_PresentationLayer._Arabic_Forms_.Drivers;
using DVLD_PresentationLayer._Arabic_Forms_.Licenses.Detain_License;
using DVLD_PresentationLayer._Arabic_Forms_.People;
using DVLD_PresentationLayer._Arabic_Forms_.Tests.Tests_Types;
using DVLD_PresentationLayer._Arabic_Forms_.Users;
using DVLD_PresentationLayer._Arabic_Forms_.Vehicles;
using DVLD_PresentationLayer.Applications.ApplicationTypes;
using DVLD_PresentationLayer.Applications.International_License;
using DVLD_PresentationLayer.Applications.Local_Driving_License;
using DVLD_PresentationLayer.Applications.Renew_Local_License;
using DVLD_PresentationLayer.Applications.ReplaceLostOrDamagedLicense;
using DVLD_PresentationLayer.Applications.Rlease_Detained_License;
using DVLD_PresentationLayer.Drivers;
using DVLD_PresentationLayer.GlobalClasses;
using DVLD_PresentationLayer.Licenses.Detain_License;
using DVLD_PresentationLayer.Login;
using DVLD_PresentationLayer.People;
using DVLD_PresentationLayer.Tests.TestTypes;
using DVLD_PresentationLayer.Users;
using DVLD_PresentationLayer.Vehicles;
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

        private void driversToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmListDrivers_AR frm = new frmListDrivers_AR();
            frm.ShowDialog();
        }

        private void currentUserInfoToolStripMenuItem_Click(object sender, EventArgs e)
        {

            frmUserInfo_AR frm = new frmUserInfo_AR(clsGlobal.CurrentUser.UserID);
            frm.ShowDialog();
        }

        private void changePasswordToolStripMenuItem_Click(object sender, EventArgs e)
        {

            frmChangePaasword_AR frm = new frmChangePaasword_AR(clsGlobal.CurrentUser.UserID);
            frm.ShowDialog();
        }

        private void logoutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            clsGlobal.CurrentUser = null;
            _frmLogin.Show();
            this.Close();
        }

        private void manageTestTypesToolStripMenuItem_Click(object sender, EventArgs e)
        {

            frmListTestTypes_AR frm = new frmListTestTypes_AR();
            frm.ShowDialog();
        }

        private void manaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmListApplicationTypes_AR f1 = new frmListApplicationTypes_AR();
            f1.ShowDialog();
        }

        private void mangeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmListDetainedLicenses_AR frm = new frmListDetainedLicenses_AR();
            frm.ShowDialog();
        }

        private void detainLicenseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmDetainLicenseApplication_AR frm = new frmDetainLicenseApplication_AR();
            frm.ShowDialog();
        }

        private void releaseDetainedLicenseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmReleaseDetainedLicenseApplication_AR frm = new frmReleaseDetainedLicenseApplication_AR();
            frm.ShowDialog();
        }

        private void localDrivingLicenseApplicationsToolStripMenuItem_Click(object sender, EventArgs e)
        {

            frmListLocalDrivingLicesnseApplications_AR frm = new frmListLocalDrivingLicesnseApplications_AR();
            frm.ShowDialog();
        }

        private void internationalLicenseApplicalionsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmListInternationalLicesnseApplications_AR frm = new frmListInternationalLicesnseApplications_AR();
            frm.ShowDialog();
        }

        private void localLicenseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form f1 = new frmAddUpdateLocalDrivingLicesnseApplication_AR();
            f1.ShowDialog();
        }

        private void internationalLicenseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmNewInternationalLicenseApplication_AR frm = new frmNewInternationalLicenseApplication_AR();
            frm.ShowDialog();
        }

        private void renewDrivingLicenseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmRenewLocalDrivingLicenseApplication_AR frm = new frmRenewLocalDrivingLicenseApplication_AR();
            frm.ShowDialog();
        }

        private void repleacementForLostOrDamageLicenseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmReplaceLostOrDamagedLicenseApplication_AR frm = new frmReplaceLostOrDamagedLicenseApplication_AR();
            frm.ShowDialog();
        }

        private void releaseDetainedDrivingLicenseToolStripMenuItem_Click(object sender, EventArgs e)
        {

            frmReleaseDetainedLicenseApplication_AR frm = new frmReleaseDetainedLicenseApplication_AR();
            frm.ShowDialog();
        }

        private void retakeTestToolStripMenuItem_Click(object sender, EventArgs e)
        {

            frmListLocalDrivingLicesnseApplications_AR frm = new frmListLocalDrivingLicesnseApplications_AR();
            frm.ShowDialog();
        }

        private void vehiclesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmVehiclesDashboard_AR frm = new frmVehiclesDashboard_AR();
            frm.ShowDialog();

        }
    }
}
