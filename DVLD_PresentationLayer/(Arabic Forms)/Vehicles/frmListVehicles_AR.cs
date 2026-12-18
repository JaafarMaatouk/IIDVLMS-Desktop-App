using DVLD_BussnessLayer;
using DVLD_PresentationLayer._Arabic_Forms_.Vehicles;
using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace DVLD_PresentationLayer._Arabic_Forms_.Vehicles
{
    public partial class frmListVehicles_AR : Form
    {
        private DataTable _dtVehicles;
        private readonly Action<int> _editVehicleCallback;
        private readonly Action _addVehicleCallback;

        private Panel pnlTop;
        private Panel pnlBottom;
        private Label lblTitle;
        private Label lblFilter;
        private ComboBox cmbFilterBy;
        private TextBox txtFilterValue;
        private Button btnAddNew;
        private Button btnRefresh;
        private DataGridView dgvVehicles;
        private Label lblRecordsCount;
        private ContextMenuStrip cmsVehicles;

        private readonly Color _clrDarkNavy = Color.FromArgb(20, 30, 46);
        private readonly Color _clrChampagneGold = Color.FromArgb(212, 180, 120);
        private readonly Color _clrIvoryBg = Color.FromArgb(245, 244, 240);

        public frmListVehicles_AR(Action addVehicleCallback = null, Action<int> editVehicleCallback = null)
        {
            InitializeComponent();
            _addVehicleCallback = addVehicleCallback;
            _editVehicleCallback = editVehicleCallback;
            _BuildUI();
            _LoadVehiclesData();
        }

        private void _BuildUI()
        {
            this.BackColor = _clrIvoryBg;
            this.Padding = new Padding(12, 10, 8, 10);
            this.RightToLeft = RightToLeft.Yes;
            this.RightToLeftLayout = false;

            // الشريط العلوي: العنوان والفلترة
            pnlTop = new Panel
            {
                Dock = DockStyle.Top,
                Height = 86,
                Width = 920,
                BackColor = Color.Transparent,
                RightToLeft = RightToLeft.Yes
            };

            lblTitle = new Label
            {
                Text = "دليل المركبات المسجلة",
                Font = new Font("Segoe UI", 15F, FontStyle.Bold),
                ForeColor = _clrDarkNavy,
                Size = new Size(340, 32),
                TextAlign = ContentAlignment.MiddleRight,
                RightToLeft = RightToLeft.Yes
            };
            pnlTop.Controls.Add(lblTitle);

            lblFilter = new Label
            {
                Text = "تصفية حسب:",
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                ForeColor = _clrDarkNavy,
                Size = new Size(85, 26),
                TextAlign = ContentAlignment.MiddleRight,
                RightToLeft = RightToLeft.Yes
            };
            pnlTop.Controls.Add(lblFilter);

            cmbFilterBy = new ComboBox
            {
                Font = new Font("Segoe UI", 9.5F),
                Size = new Size(180, 26),
                DropDownStyle = ComboBoxStyle.DropDownList,
                RightToLeft = RightToLeft.Yes
            };
            cmbFilterBy.Items.AddRange(new object[]
            {
                "بدون تصفية",
                "رقم اللوحة",
                "رقم الشاصيه (VIN)",
                "الرقم الوطني للمالك",
                "اسم المالك الكامل",
                "الشركة الصانعة",
                "نوع الهيكل",
                "نوع الوقود"
            });
            cmbFilterBy.SelectedIndex = 0;
            cmbFilterBy.SelectedIndexChanged += (s, e) =>
            {
                txtFilterValue.Visible = cmbFilterBy.SelectedIndex != 0;
                txtFilterValue.Clear();

                // تفعيل الاتجاه اللاتيني لحقول الأرقام واللوحات
                bool isCodeField = (cmbFilterBy.SelectedIndex == 1 || cmbFilterBy.SelectedIndex == 2 || cmbFilterBy.SelectedIndex == 3);
                txtFilterValue.RightToLeft = isCodeField ? RightToLeft.No : RightToLeft.Yes;
                txtFilterValue.TextAlign = isCodeField ? HorizontalAlignment.Left : HorizontalAlignment.Right;

                _ApplyFilter();
            };
            pnlTop.Controls.Add(cmbFilterBy);

            txtFilterValue = new TextBox
            {
                Font = new Font("Segoe UI", 9.5F),
                Size = new Size(210, 26),
                Visible = false
            };
            txtFilterValue.TextChanged += (s, e) => _ApplyFilter();
            pnlTop.Controls.Add(txtFilterValue);

            btnAddNew = new Button
            {
                Text = "+ تسجيل مركبة",
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                BackColor = _clrDarkNavy,
                ForeColor = _clrChampagneGold,
                FlatStyle = FlatStyle.Flat,
                Size = new Size(145, 32),
                Cursor = Cursors.Hand,
                RightToLeft = RightToLeft.Yes
            };
            btnAddNew.FlatAppearance.BorderColor = _clrChampagneGold;
            btnAddNew.FlatAppearance.BorderSize = 1;
            btnAddNew.Click += (s, e) =>
            {
                if (_addVehicleCallback != null)
                    _addVehicleCallback.Invoke();
                else
                {
                    frmAddUpdateVehicle_AR frm = new frmAddUpdateVehicle_AR(_LoadVehiclesData);
                    frm.ShowDialog();
                }
            };
            pnlTop.Controls.Add(btnAddNew);

            btnRefresh = new Button
            {
                Text = "تحديث",
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                BackColor = Color.White,
                ForeColor = _clrDarkNavy,
                FlatStyle = FlatStyle.Flat,
                Size = new Size(90, 32),
                Cursor = Cursors.Hand,
                RightToLeft = RightToLeft.Yes
            };
            btnRefresh.FlatAppearance.BorderColor = Color.FromArgb(165, 160, 150);
            btnRefresh.FlatAppearance.BorderSize = 1;
            btnRefresh.Click += (s, e) => _LoadVehiclesData();
            pnlTop.Controls.Add(btnRefresh);

            pnlTop.Resize += (s, e) => _PositionTopControls();

            // الشريط السفلي: عدد السجلات
            pnlBottom = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 32,
                Width = 920,
                BackColor = Color.Transparent,
                RightToLeft = RightToLeft.Yes
            };

            lblRecordsCount = new Label
            {
                Text = "إجمالي السجلات: 0",
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                ForeColor = _clrDarkNavy,
                Size = new Size(260, 24),
                TextAlign = ContentAlignment.MiddleRight,
                RightToLeft = RightToLeft.Yes
            };
            pnlBottom.Controls.Add(lblRecordsCount);
            pnlBottom.Resize += (s, e) =>
            {
                lblRecordsCount.Location = new Point(pnlBottom.Width - lblRecordsCount.Width - 2, 5);
            };

            // القائمة المنبثقة بالزر الأيمن
            cmsVehicles = new ContextMenuStrip { RightToLeft = RightToLeft.Yes };
            ToolStripMenuItem mnuEdit = new ToolStripMenuItem("تعديل بيانات المركبة");
            mnuEdit.Click += (s, e) => _EditSelectedVehicle();

            ToolStripMenuItem mnuDelete = new ToolStripMenuItem("حذف المركبة");
            mnuDelete.Click += (s, e) => _DeleteSelectedVehicle();

            ToolStripMenuItem mnuRefresh = new ToolStripMenuItem("تحديث القائمة");
            mnuRefresh.Click += (s, e) => _LoadVehiclesData();

            cmsVehicles.Items.AddRange(new ToolStripItem[] { mnuEdit, mnuDelete, new ToolStripSeparator(), mnuRefresh });

            // جدول المركبات
            dgvVehicles = new DataGridView
            {
                Dock = DockStyle.Fill,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None,
                ScrollBars = ScrollBars.Both,
                RowHeadersVisible = false,
                ContextMenuStrip = cmsVehicles,
                Font = new Font("Segoe UI", 9.5F),
                RightToLeft = RightToLeft.Yes
            };
            dgvVehicles.ColumnHeadersDefaultCellStyle.BackColor = _clrDarkNavy;
            dgvVehicles.ColumnHeadersDefaultCellStyle.ForeColor = _clrChampagneGold;
            dgvVehicles.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            dgvVehicles.ColumnHeadersDefaultCellStyle.WrapMode = DataGridViewTriState.False;
            dgvVehicles.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            dgvVehicles.DefaultCellStyle.WrapMode = DataGridViewTriState.False;
            dgvVehicles.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            dgvVehicles.DefaultCellStyle.SelectionBackColor = Color.FromArgb(228, 218, 196);
            dgvVehicles.DefaultCellStyle.SelectionForeColor = Color.FromArgb(20, 30, 46);
            dgvVehicles.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 247, 244);
            dgvVehicles.EnableHeadersVisualStyles = false;
            dgvVehicles.ColumnHeadersHeight = 38;
            dgvVehicles.RowTemplate.Height = 30;
            dgvVehicles.DoubleClick += (s, e) => _EditSelectedVehicle();

            this.Controls.Add(dgvVehicles);
            this.Controls.Add(pnlBottom);
            this.Controls.Add(pnlTop);

            _PositionTopControls();
            lblRecordsCount.Location = new Point(pnlBottom.Width - lblRecordsCount.Width - 2, 5);
        }

        private void _PositionTopControls()
        {
            lblTitle.Location = new Point(pnlTop.Width - lblTitle.Width - 2, 4);
            lblFilter.Location = new Point(pnlTop.Width - lblFilter.Width - 2, 44);
            cmbFilterBy.Location = new Point(lblFilter.Left - cmbFilterBy.Width - 6, 44);
            txtFilterValue.Location = new Point(cmbFilterBy.Left - txtFilterValue.Width - 8, 44);

            btnAddNew.Location = new Point(0, 41);
            btnRefresh.Location = new Point(btnAddNew.Right + 8, 41);
        }

        public void _LoadVehiclesData()
        {
            _dtVehicles = clsVehicle.GetAllVehicles();
            dgvVehicles.DataSource = _dtVehicles;
            _FormatGridColumns();
            lblRecordsCount.Text = $"إجمالي السجلات: {dgvVehicles.Rows.Count}";
        }

        private void _FormatGridColumns()
        {
            if (dgvVehicles.Columns.Count == 0) return;

            _SetColumn("VehicleID", "المعرّف", 70);
            _SetColumn("PlateNumber", "رقم اللوحة", 130);
            _SetColumn("ChassisNumber", "رقم الشاصيه (VIN)", 190);
            _SetColumn("Make", "الشركة الصانعة", 130);
            _SetColumn("Model", "الطراز", 125);
            _SetColumn("ManufactureYear", "سنة الصنع", 85);
            _SetColumn("Color", "اللون", 95);
            _SetColumn("BodyType", "نوع الهيكل", 115);
            _SetColumn("NumberOfDoors", "الأبواب", 75);
            _SetColumn("SeatingCapacity", "المقاعد", 75);
            _SetColumn("EngineCapacityCC", "المحرك (سم³)", 110);
            _SetColumn("CylindersCount", "الأسطوانات", 95);
            _SetColumn("HorsepowerHP", "القدرة (حصان)", 105);
            _SetColumn("TorqueNm", "العزم (نيوتن.م)", 110);
            _SetColumn("FuelType", "نوع الوقود", 105);
            _SetColumn("FuelTankCapacityLiters", "الخزان (لتر)", 95);
            _SetColumn("TransmissionType", "ناقل الحركة", 120);
            _SetColumn("DriveType", "نظام الدفع", 95);
            _SetColumn("CurbWeightKg", "الوزن (كغ)", 95);
            _SetColumn("RequiredLicenseClass", "فئة الرخصة المطلوبة", 240);
            _SetColumn("OwnerNationalNo", "الرقم الوطني للمالك", 150);
            _SetColumn("OwnerFullName", "اسم المالك الحالي", 230);
            _SetColumn("RegistrationDate", "تاريخ التسجيل", 145);
            _SetColumn("IsActive", "فعّالة", 70);
            _SetColumn("IsDetained", "محجوزة", 75);
            _SetColumn("UnpaidViolationsCount", "مخالفات غير مدفوعة", 145);
            _SetColumn("AccidentsCount", "الحوادث", 80);
            _SetColumn("LastRecordedMileage", "آخر قراءة عداد (كم)", 145);
            _SetColumn("IsOdometerTampered", "تلاعب بالعداد", 120);
        }

        private void _SetColumn(string colName, string headerText, int width)
        {
            if (dgvVehicles.Columns.Contains(colName))
            {
                dgvVehicles.Columns[colName].HeaderText = headerText;
                dgvVehicles.Columns[colName].Width = width;
            }
        }

        private string _NormalizeFilterValue(string filterColumn, string val)
        {
            if (filterColumn == "FuelType")
            {
                if (val.Contains("بنزين")) return "Gasoline";
                if (val.Contains("ديزل") || val.Contains("مازوت")) return "Diesel";
                if (val.Contains("هجين") || val.Contains("هايبرد")) return "Hybrid";
                if (val.Contains("كهرب")) return "Electric";
                if (val.Contains("غاز")) return "LPG";
            }
            else if (filterColumn == "BodyType")
            {
                if (val.Contains("سيدان")) return "Sedan";
                if (val.Contains("دفع رباعي")) return "SUV";
                if (val.Contains("هاتشباك")) return "Hatchback";
                if (val.Contains("كوبيه")) return "Coupe";
                if (val.Contains("بيك")) return "Pickup";
                if (val.Contains("فان") || val.Contains("ميني")) return "Van";
                if (val.Contains("شاحن")) return "Truck";
                if (val.Contains("باص") || val.Contains("حافل")) return "Bus";
                if (val.Contains("دراج")) return "Motorcycle";
            }
            return val;
        }

        private void _ApplyFilter()
        {
            if (_dtVehicles == null || cmbFilterBy.SelectedItem == null) return;

            string filterColumn = "";
            switch (cmbFilterBy.SelectedItem.ToString())
            {
                case "رقم اللوحة": filterColumn = "PlateNumber"; break;
                case "رقم الشاصيه (VIN)": filterColumn = "ChassisNumber"; break;
                case "الرقم الوطني للمالك": filterColumn = "OwnerNationalNo"; break;
                case "اسم المالك الكامل": filterColumn = "OwnerFullName"; break;
                case "الشركة الصانعة": filterColumn = "Make"; break;
                case "نوع الهيكل": filterColumn = "BodyType"; break;
                case "نوع الوقود": filterColumn = "FuelType"; break;
            }

            string rawVal = txtFilterValue.Text.Trim();
            string val = _NormalizeFilterValue(filterColumn, rawVal).Replace("'", "''");

            if (string.IsNullOrEmpty(filterColumn) || string.IsNullOrEmpty(val))
                _dtVehicles.DefaultView.RowFilter = "";
            else
                _dtVehicles.DefaultView.RowFilter = $"{filterColumn} LIKE '%{val}%'";

            lblRecordsCount.Text = $"إجمالي السجلات: {dgvVehicles.Rows.Count}";
        }

        private void _EditSelectedVehicle()
        {
            if (dgvVehicles.CurrentRow == null) return;
            int vehicleID = Convert.ToInt32(dgvVehicles.CurrentRow.Cells["VehicleID"].Value);

            if (_editVehicleCallback != null)
                _editVehicleCallback.Invoke(vehicleID);
            else
            {
                frmAddUpdateVehicle_AR frm = new frmAddUpdateVehicle_AR(vehicleID, _LoadVehiclesData);
                frm.ShowDialog();
            }
        }

        private void _DeleteSelectedVehicle()
        {
            if (dgvVehicles.CurrentRow == null) return;
            int vehicleID = Convert.ToInt32(dgvVehicles.CurrentRow.Cells["VehicleID"].Value);
            string plate = dgvVehicles.CurrentRow.Cells["PlateNumber"].Value.ToString();

            DialogResult confirm = MessageBox.Show(
                $"هل أنت متأكد من حذف المركبة ذات اللوحة [{plate}]؟",
                "تأكيد الحذف",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm == DialogResult.Yes)
            {
                if (clsVehicle.DeleteVehicle(vehicleID))
                {
                    MessageBox.Show("تم حذف المركبة بنجاح.", "تم الحذف", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    _LoadVehiclesData();
                }
                else
                {
                    MessageBox.Show("لا يمكن حذف هذه المركبة لأنها مرتبطة بسجلات ملكية أو فحص أو مخالفات.", "حذف مقيّد", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }
    }
}