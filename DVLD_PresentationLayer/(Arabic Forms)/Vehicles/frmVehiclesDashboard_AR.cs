using DVLD_PresentationLayer._Arabic_Forms_.Vehicles;
using DVLD_PresentationLayer.GlobalClasses;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace DVLD_PresentationLayer._Arabic_Forms_.Vehicles
{
    public partial class frmVehiclesDashboard_AR : Form
    {
        private Panel pnlHeader;
        private Panel pnlSidebar;
        private Panel pnlContent;
        private Label lblSystemTitle;
        private Label lblCurrentUser;
        private Button _activeButton;

        private Button btnOverview;
        private Button btnVehiclesList;
        private Button btnRegisterVehicle;
        private Button btnTransferOwnership;
        private Button btnInspections;
        private Button btnViolations;
        private Button btnDetainRelease;
        private Button btnAccidents;
        private Button btnFullHistory;

        private readonly Color _clrDarkNavy = Color.FromArgb(20, 30, 46);
        private readonly Color _clrSidebarHover = Color.FromArgb(34, 48, 70);
        private readonly Color _clrChampagneGold = Color.FromArgb(212, 180, 120);
        private readonly Color _clrDeepGold = Color.FromArgb(148, 118, 62);
        private readonly Color _clrIvoryBg = Color.FromArgb(245, 244, 240);

        public frmVehiclesDashboard_AR()
        {
            InitializeComponent();
            _BuildDashboardLayout();
            _NavigateTo("Overview");
        }

        private void _BuildDashboardLayout()
        {
            this.Text = "IIDVLMS - إدارة المركبات";
            this.Size = new Size(1260, 730);
            this.MinimumSize = new Size(1160, 660);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = _clrIvoryBg;
            this.RightToLeft = RightToLeft.Yes;
            this.RightToLeftLayout = false;

            // 1. الشريط العلوي
            pnlHeader = new Panel
            {
                Dock = DockStyle.Top,
                Height = 52,
                Width = 1260,
                BackColor = Color.White,
                RightToLeft = RightToLeft.Yes
            };
            pnlHeader.Paint += (s, e) =>
            {
                using (Pen goldLine = new Pen(_clrChampagneGold, 2))
                    e.Graphics.DrawLine(goldLine, 0, pnlHeader.Height - 2, pnlHeader.Width, pnlHeader.Height - 2);
            };

            lblSystemTitle = new Label
            {
                Text = "نظام IIDVLMS  |  قسم إدارة المركبات",
                Font = new Font("Segoe UI", 11.5F, FontStyle.Bold),
                ForeColor = _clrDarkNavy,
                AutoSize = true,
                RightToLeft = RightToLeft.Yes
            };
            pnlHeader.Controls.Add(lblSystemTitle);

            string userName = clsGlobal.CurrentUser != null ? clsGlobal.CurrentUser.UserName : "موظف";
            lblCurrentUser = new Label
            {
                Text = $"الموظف: {userName}",
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                ForeColor = _clrDeepGold,
                AutoSize = true,
                RightToLeft = RightToLeft.Yes
            };
            pnlHeader.Controls.Add(lblCurrentUser);

            pnlHeader.Resize += (s, e) => _PositionHeaderLabels();

            // 2. القائمة الجانبية على اليمين
            pnlSidebar = new Panel
            {
                Dock = DockStyle.Right,
                Width = 230,
                BackColor = _clrDarkNavy,
                RightToLeft = RightToLeft.Yes
            };
            pnlSidebar.Paint += (s, e) =>
            {
                using (Pen border = new Pen(_clrChampagneGold, 2))
                    e.Graphics.DrawLine(border, 1, 0, 1, pnlSidebar.Height);
            };

            Button btnClose = _CreateSidebarButton("إغلاق البوابة", (s, e) => this.Close());
            btnClose.Dock = DockStyle.Bottom;
            btnClose.BackColor = Color.FromArgb(14, 21, 33);

            btnFullHistory = _CreateSidebarButton("السجل الكامل للمركبة", (s, e) => _NavigateTo("FullHistory"));
            btnAccidents = _CreateSidebarButton("سجل الحوادث", (s, e) => _NavigateTo("Accidents"));
            btnDetainRelease = _CreateSidebarButton("حجز وفك حجز المركبات", (s, e) => _NavigateTo("DetainRelease"));
            btnViolations = _CreateSidebarButton("المخالفات المرورية", (s, e) => _NavigateTo("Violations"));
            btnInspections = _CreateSidebarButton("الفحص الفني الدوري", (s, e) => _NavigateTo("Inspections"));
            btnTransferOwnership = _CreateSidebarButton("نقل ملكية مركبة", (s, e) => _NavigateTo("TransferOwnership"));
            btnRegisterVehicle = _CreateSidebarButton("تسجيل مركبة جديدة", (s, e) => _NavigateTo("RegisterVehicle"));
            btnVehiclesList = _CreateSidebarButton("قائمة المركبات", (s, e) => _NavigateTo("VehiclesList"));
            btnOverview = _CreateSidebarButton("النظرة العامة للقسم", (s, e) => _NavigateTo("Overview"));

            // الترتيب العكسي للإضافة مع DockStyle.Top
            pnlSidebar.Controls.Add(btnFullHistory);
            pnlSidebar.Controls.Add(btnAccidents);
            pnlSidebar.Controls.Add(btnDetainRelease);
            pnlSidebar.Controls.Add(btnViolations);
            pnlSidebar.Controls.Add(btnInspections);
            pnlSidebar.Controls.Add(btnTransferOwnership);
            pnlSidebar.Controls.Add(btnRegisterVehicle);
            pnlSidebar.Controls.Add(btnVehiclesList);
            pnlSidebar.Controls.Add(btnOverview);
            pnlSidebar.Controls.Add(btnClose);

            // 3. مساحة المحتوى على اليسار
            pnlContent = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = _clrIvoryBg,
                Padding = new Padding(0),
                RightToLeft = RightToLeft.Yes
            };

            this.Controls.Add(pnlContent);
            this.Controls.Add(pnlSidebar);
            this.Controls.Add(pnlHeader);

            _PositionHeaderLabels();
        }

        private void _PositionHeaderLabels()
        {
            lblSystemTitle.Location = new Point(pnlHeader.Width - lblSystemTitle.Width - 18, 14);
            lblCurrentUser.Location = new Point(20, 15);
        }

        private Button _CreateSidebarButton(string text, EventHandler onClick)
        {
            Button btn = new Button
            {
                Text = text,
                Dock = DockStyle.Top,
                Height = 46,
                FlatStyle = FlatStyle.Flat,
                TextAlign = ContentAlignment.MiddleCenter,
                Padding = new Padding(0),
                Font = new Font("Segoe UI", 9.8F, FontStyle.Regular),
                ForeColor = Color.FromArgb(232, 230, 224),
                BackColor = _clrDarkNavy,
                Cursor = Cursors.Hand,
                RightToLeft = RightToLeft.Yes
            };
            btn.FlatAppearance.BorderSize = 0;
            btn.FlatAppearance.MouseOverBackColor = _clrSidebarHover;
            btn.Click += onClick;
            return btn;
        }

        private void _HighlightActiveButton(Button selectedBtn)
        {
            if (_activeButton != null)
            {
                _activeButton.BackColor = _clrDarkNavy;
                _activeButton.ForeColor = Color.FromArgb(232, 230, 224);
                _activeButton.Font = new Font("Segoe UI", 9.8F, FontStyle.Regular);
                _activeButton.FlatAppearance.MouseOverBackColor = _clrSidebarHover;
            }

            _activeButton = selectedBtn;
            if (_activeButton != null)
            {
                _activeButton.BackColor = _clrChampagneGold;
                _activeButton.ForeColor = Color.FromArgb(18, 26, 38);
                _activeButton.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
                _activeButton.FlatAppearance.MouseOverBackColor = _clrChampagneGold;
            }
        }

        private void _OpenChildForm(Form childForm)
        {
            pnlContent.Controls.Clear();
            childForm.TopLevel = false;
            childForm.FormBorderStyle = FormBorderStyle.None;
            childForm.Dock = DockStyle.Fill;
            pnlContent.Controls.Add(childForm);
            childForm.Show();
        }

        private void _NavigateTo(string route, int parameterID = -1)
        {
            switch (route)
            {
                case "Overview":
                    _HighlightActiveButton(btnOverview);
                    _OpenChildForm(new frmVehiclesOverview_AR());
                    break;

                case "VehiclesList":
                    _HighlightActiveButton(btnVehiclesList);
                    _OpenChildForm(new frmListVehicles_AR(
                        () => _NavigateTo("RegisterVehicle"),
                        vehicleID => _NavigateTo("EditVehicle", vehicleID)));
                    break;

                case "RegisterVehicle":
                    _HighlightActiveButton(btnRegisterVehicle);
                    _OpenChildForm(new frmAddUpdateVehicle_AR(() => _NavigateTo("VehiclesList")));
                    break;

                case "EditVehicle":
                    _HighlightActiveButton(btnVehiclesList);
                    _OpenChildForm(new frmAddUpdateVehicle_AR(parameterID, () => _NavigateTo("VehiclesList")));
                    break;

                case "TransferOwnership":
                    _HighlightActiveButton(btnTransferOwnership);
                    _OpenChildForm(new frmTransferVehicleOwnership_AR());
                    break;

                case "Inspections":
                    _HighlightActiveButton(btnInspections);
                    _OpenChildForm(new frmManageInspections_AR());
                    break;

                case "Violations":
                    _HighlightActiveButton(btnViolations);
                    _OpenChildForm(new frmManageViolations_AR());
                    break;

                case "DetainRelease":
                    _HighlightActiveButton(btnDetainRelease);
                    _OpenChildForm(new frmManageDetainedVehicles_AR());
                    break;

                case "Accidents":
                    _HighlightActiveButton(btnAccidents);
                    _OpenChildForm(new frmManageAccidents_AR());
                    break;

                case "FullHistory":
                    _HighlightActiveButton(btnFullHistory);
                    _OpenChildForm(new frmVehicleFullHistory_AR());
                    break;
            }
        }
    }
}