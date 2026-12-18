using DVLD_BussnessLayer;
using DVLD_PresentationLayer.GlobalClasses;
using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace DVLD_PresentationLayer._Arabic_Forms_.Vehicles
{
    public partial class frmManageInspections_AR : Form
    {
        private clsVehicle _selectedVehicle;
        private int _lastRecordedMileage = 0;

        private readonly Color _clrDarkNavy = Color.FromArgb(20, 30, 46);
        private readonly Color _clrChampagneGold = Color.FromArgb(212, 180, 120);
        private readonly Color _clrDeepGold = Color.FromArgb(148, 118, 62);
        private readonly Color _clrIvoryBg = Color.FromArgb(245, 244, 240);

        private TextBox txtPlateSearch;
        private Button btnFindVehicle;
        private Label lblVehicleVal;

        private TextBox txtTestCenter;
        private ComboBox cmbResult;
        private NumericUpDown numFees;
        private NumericUpDown numMileage;
        private Label lblLastMileageVal;
        private TextBox txtNotes;
        private Button btnSaveInspection;

        private Label lblValidityBanner;
        private DataGridView dgvInspections;

        public frmManageInspections_AR()
        {
            InitializeComponent();
            _BuildUI();
        }

        private void _BuildUI()
        {
            this.BackColor = _clrIvoryBg;
            this.Padding = new Padding(12, 10, 8, 10);
            this.RightToLeft = RightToLeft.Yes;
            this.RightToLeftLayout = false;

            Panel pnlTitle = new Panel
            {
                Dock = DockStyle.Top,
                Height = 40,
                Width = 920,
                BackColor = Color.Transparent,
                RightToLeft = RightToLeft.Yes
            };
            Label lblTitle = new Label
            {
                Text = "إدارة الفحص الفني الدوري وفحص العداد",
                Font = new Font("Segoe UI", 14.5F, FontStyle.Bold),
                ForeColor = _clrDarkNavy,
                Location = new Point(450, 4),
                Size = new Size(458, 30),
                TextAlign = ContentAlignment.MiddleRight,
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                RightToLeft = RightToLeft.Yes
            };
            pnlTitle.Controls.Add(lblTitle);

            // بطاقة تسجيل فحص فني جديد
            Panel pnlForm = new Panel
            {
                Dock = DockStyle.Top,
                Height = 205,
                Width = 920,
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                RightToLeft = RightToLeft.Yes
            };

            Label lblHdr = new Label
            {
                Text = "تسجيل نتيجة فحص فني دوري جديد",
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                ForeColor = _clrDeepGold,
                Location = new Point(540, 10),
                Size = new Size(366, 22),
                TextAlign = ContentAlignment.MiddleRight,
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                RightToLeft = RightToLeft.Yes
            };

            // السطر 1: البحث عن المركبة
            Label lblPlate = new Label
            {
                Text = "رقم اللوحة *:",
                Font = new Font("Segoe UI", 9.5F),
                Location = new Point(808, 41),
                Size = new Size(98, 24),
                TextAlign = ContentAlignment.MiddleRight,
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                RightToLeft = RightToLeft.Yes
            };
            txtPlateSearch = new TextBox
            {
                Font = new Font("Segoe UI", 9.5F),
                Location = new Point(610, 39),
                Size = new Size(192, 26),
                RightToLeft = RightToLeft.No,
                TextAlign = HorizontalAlignment.Left,
                Anchor = AnchorStyles.Top | AnchorStyles.Right
            };
            btnFindVehicle = _CreateNavyButton("بحث", 512, 38, 88, BtnFindVehicle_Click);

            lblVehicleVal = new Label
            {
                Text = "المركبة: غير محددة",
                Font = new Font("Segoe UI", 9.2F, FontStyle.Bold),
                ForeColor = _clrDarkNavy,
                Location = new Point(20, 41),
                Size = new Size(480, 24),
                TextAlign = ContentAlignment.MiddleRight,
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                RightToLeft = RightToLeft.Yes
            };

            // السطر 2: المركز + النتيجة + الرسوم
            Label lblCenter = new Label
            {
                Text = "مركز الفحص *:",
                Font = new Font("Segoe UI", 9.5F),
                Location = new Point(808, 79),
                Size = new Size(98, 24),
                TextAlign = ContentAlignment.MiddleRight,
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                RightToLeft = RightToLeft.Yes
            };
            txtTestCenter = new TextBox
            {
                Text = "Main Technical Inspection Center",
                Font = new Font("Segoe UI", 9.5F),
                Location = new Point(550, 77),
                Size = new Size(252, 26),
                RightToLeft = RightToLeft.No,
                TextAlign = HorizontalAlignment.Left,
                Anchor = AnchorStyles.Top | AnchorStyles.Right
            };

            Label lblRes = new Label
            {
                Text = "النتيجة *:",
                Font = new Font("Segoe UI", 9.5F),
                Location = new Point(458, 79),
                Size = new Size(82, 24),
                TextAlign = ContentAlignment.MiddleRight,
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                RightToLeft = RightToLeft.Yes
            };
            cmbResult = new ComboBox
            {
                Font = new Font("Segoe UI", 9.5F),
                Location = new Point(242, 77),
                Size = new Size(210, 26),
                DropDownStyle = ComboBoxStyle.DropDownList,
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                RightToLeft = RightToLeft.Yes
            };
            cmbResult.Items.AddRange(new object[]
            {
                "ناجح (صالح لمدة سنة)",
                "راسب"
            });
            cmbResult.SelectedIndex = 0;

            Label lblFees = new Label
            {
                Text = "الرسوم ($):",
                Font = new Font("Segoe UI", 9.5F),
                Location = new Point(150, 79),
                Size = new Size(82, 24),
                TextAlign = ContentAlignment.MiddleRight,
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                RightToLeft = RightToLeft.Yes
            };
            numFees = new NumericUpDown
            {
                Font = new Font("Segoe UI", 9.5F),
                Location = new Point(20, 77),
                Size = new Size(124, 26),
                DecimalPlaces = 2,
                Minimum = 0,
                Maximum = 50000,
                Value = 50,
                RightToLeft = RightToLeft.No,
                TextAlign = HorizontalAlignment.Center,
                Anchor = AnchorStyles.Top | AnchorStyles.Right
            };

            // السطر 3: عداد المسافات والتحذير من التلاعب
            Label lblMileage = new Label
            {
                Text = "قراءة العداد (كم) *:",
                Font = new Font("Segoe UI", 9.5F),
                Location = new Point(766, 118),
                Size = new Size(140, 24),
                TextAlign = ContentAlignment.MiddleRight,
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                RightToLeft = RightToLeft.Yes
            };
            numMileage = new NumericUpDown
            {
                Font = new Font("Segoe UI", 9.5F),
                Location = new Point(606, 116),
                Size = new Size(154, 26),
                Minimum = 0,
                Maximum = 5000000,
                Value = 0,
                ThousandsSeparator = true,
                RightToLeft = RightToLeft.No,
                TextAlign = HorizontalAlignment.Center,
                Anchor = AnchorStyles.Top | AnchorStyles.Right
            };
            numMileage.ValueChanged += (s, e) => _UpdateTamperPreview();

            lblLastMileageVal = new Label
            {
                Text = "آخر قراءة مسجلة: بانتظار اختيار المركبة",
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                ForeColor = Color.DimGray,
                Location = new Point(20, 118),
                Size = new Size(572, 24),
                TextAlign = ContentAlignment.MiddleRight,
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                RightToLeft = RightToLeft.Yes
            };

            // السطر 4: الملاحظات وزر الحفظ
            Label lblNotes = new Label
            {
                Text = "ملاحظات:",
                Font = new Font("Segoe UI", 9.5F),
                Location = new Point(808, 158),
                Size = new Size(98, 24),
                TextAlign = ContentAlignment.MiddleRight,
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                RightToLeft = RightToLeft.Yes
            };
            txtNotes = new TextBox
            {
                Font = new Font("Segoe UI", 9.5F),
                Location = new Point(236, 156),
                Size = new Size(566, 26),
                RightToLeft = RightToLeft.Yes,
                TextAlign = HorizontalAlignment.Right,
                Anchor = AnchorStyles.Top | AnchorStyles.Right
            };

            btnSaveInspection = _CreateNavyButton("حفظ سجل الفحص", 20, 154, 202, BtnSaveInspection_Click);
            btnSaveInspection.Height = 32;

            pnlForm.Controls.AddRange(new Control[]
            {
                lblHdr, lblPlate, txtPlateSearch, btnFindVehicle, lblVehicleVal,
                lblCenter, txtTestCenter, lblRes, cmbResult, lblFees, numFees,
                lblMileage, numMileage, lblLastMileageVal,
                lblNotes, txtNotes, btnSaveInspection
            });

            // شريط الحالة فوق الجدول
            Panel pnlBar = new Panel
            {
                Dock = DockStyle.Top,
                Height = 38,
                Width = 920,
                BackColor = Color.Transparent,
                RightToLeft = RightToLeft.Yes
            };
            lblValidityBanner = new Label
            {
                Text = "سجل الفحوصات الفنية للمركبة المحددة",
                Font = new Font("Segoe UI", 9.8F, FontStyle.Bold),
                ForeColor = _clrDarkNavy,
                Location = new Point(300, 9),
                Size = new Size(608, 24),
                TextAlign = ContentAlignment.MiddleRight,
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                RightToLeft = RightToLeft.Yes
            };
            pnlBar.Controls.Add(lblValidityBanner);

            dgvInspections = _CreateStyledGrid();

            this.Controls.Add(dgvInspections);
            this.Controls.Add(pnlBar);
            this.Controls.Add(pnlForm);
            this.Controls.Add(pnlTitle);
        }

        private Button _CreateNavyButton(string text, int x, int y, int width, EventHandler onClick)
        {
            Button btn = new Button
            {
                Text = text,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                BackColor = _clrDarkNavy,
                ForeColor = _clrChampagneGold,
                FlatStyle = FlatStyle.Flat,
                Location = new Point(x, y),
                Size = new Size(width, 28),
                Cursor = Cursors.Hand,
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                RightToLeft = RightToLeft.Yes
            };
            btn.FlatAppearance.BorderColor = _clrChampagneGold;
            btn.FlatAppearance.BorderSize = 1;
            btn.Click += onClick;
            return btn;
        }

        private DataGridView _CreateStyledGrid()
        {
            DataGridView dgv = new DataGridView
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
                Font = new Font("Segoe UI", 9F),
                RightToLeft = RightToLeft.Yes
            };
            dgv.ColumnHeadersDefaultCellStyle.BackColor = _clrDarkNavy;
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = _clrChampagneGold;
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            dgv.ColumnHeadersDefaultCellStyle.WrapMode = DataGridViewTriState.False;
            dgv.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            dgv.DefaultCellStyle.WrapMode = DataGridViewTriState.False;
            dgv.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            dgv.DefaultCellStyle.SelectionBackColor = Color.FromArgb(228, 218, 196);
            dgv.DefaultCellStyle.SelectionForeColor = Color.FromArgb(20, 30, 46);
            dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 247, 244);
            dgv.EnableHeadersVisualStyles = false;
            dgv.ColumnHeadersHeight = 36;
            dgv.RowTemplate.Height = 28;
            return dgv;
        }

        private clsVehicle _FindVehicleByPlate(string plate)
        {
            DataTable dt = clsVehicle.GetAllVehicles();
            foreach (DataRow row in dt.Rows)
            {
                if (row["PlateNumber"].ToString().Equals(plate, StringComparison.OrdinalIgnoreCase))
                    return clsVehicle.Find(Convert.ToInt32(row["VehicleID"]));
            }
            return null;
        }

        private void BtnFindVehicle_Click(object sender, EventArgs e)
        {
            string plate = txtPlateSearch.Text.Trim();
            if (string.IsNullOrEmpty(plate))
            {
                MessageBox.Show("يرجى إدخال رقم اللوحة.", "بيانات مطلوبة", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            _selectedVehicle = _FindVehicleByPlate(plate);
            if (_selectedVehicle == null)
            {
                lblVehicleVal.Text = "المركبة: غير موجودة";
                lblLastMileageVal.Text = "آخر قراءة مسجلة: ---";
                lblValidityBanner.Text = "سجل الفحوصات الفنية للمركبة المحددة";
                dgvInspections.DataSource = null;
                MessageBox.Show("لم يتم العثور على المركبة.", "غير موجودة", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            lblVehicleVal.Text = $"المركبة: {_selectedVehicle.PlateNumber} ({_selectedVehicle.Make} {_selectedVehicle.Model})";
            _lastRecordedMileage = clsTechnicalInspection.GetLastRecordedMileage(_selectedVehicle.VehicleID);
            if (numMileage.Value == 0 && _lastRecordedMileage > 0)
                numMileage.Value = _lastRecordedMileage;

            _UpdateTamperPreview();
            _LoadInspections();
        }

        private void _UpdateTamperPreview()
        {
            if (_selectedVehicle == null) return;
            int currentVal = (int)numMileage.Value;
            if (_lastRecordedMileage > 0 && currentVal < _lastRecordedMileage)
            {
                lblLastMileageVal.Text = $"تنبيه تلاعب! القراءة أقل من آخر قراءة مسجلة ({_lastRecordedMileage:N0} كم)";
                lblLastMileageVal.ForeColor = Color.FromArgb(185, 28, 28);
            }
            else
            {
                lblLastMileageVal.Text = $"آخر قراءة مسجلة بالنظام: {_lastRecordedMileage:N0} كم (سليمة)";
                lblLastMileageVal.ForeColor = Color.FromArgb(22, 101, 52);
            }
        }

        private void BtnSaveInspection_Click(object sender, EventArgs e)
        {
            if (_selectedVehicle == null)
            {
                MessageBox.Show("يرجى البحث عن مركبة وتحديدها أولاً.", "خطأ في التحقق", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtTestCenter.Text))
            {
                MessageBox.Show("يرجى إدخال اسم مركز الفحص الفني.", "خطأ في التحقق", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            bool isPassed = (cmbResult.SelectedIndex == 0); // 0 = Passed (Valid 1 Year), 1 = Failed
            int newMileage = (int)numMileage.Value;
            bool isTampered = (_lastRecordedMileage > 0 && newMileage < _lastRecordedMileage);

            if (isTampered)
            {
                DialogResult warn = MessageBox.Show(
                    $"تحذير أمني: القراءة المدخلة ({newMileage:N0} كم) أقل من آخر قراءة مسجلة ({_lastRecordedMileage:N0} كم).\nسيتم وسم هذا الفحص بعلم (تلاعب بالعداد).\nهل تريد المتابعة وحفظ السجل؟",
                    "كشف تلاعب محتمل بعداد المسافات",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);
                if (warn != DialogResult.Yes) return;
            }

            clsTechnicalInspection inspection = new clsTechnicalInspection
            {
                VehicleID = _selectedVehicle.VehicleID,
                InspectionDate = DateTime.Now,
                ExpiryDate = isPassed ? DateTime.Now.AddYears(1) : DateTime.Now,
                InspectionResult = isPassed,
                TestCenterName = txtTestCenter.Text.Trim(),
                PaidFees = numFees.Value,
                Mileage = newMileage,
                IsMileageTampered = isTampered,
                Notes = txtNotes.Text.Trim(),
                CreatedByUserID = clsGlobal.CurrentUser != null ? clsGlobal.CurrentUser.UserID : 1
            };

            if (inspection.AddNew())
            {
                MessageBox.Show(
                    isPassed
                        ? "تم حفظ نتيجة الفحص بنجاح (ناجح - صالح لمدة سنة واحدة)."
                        : "تم تسجيل نتيجة الفحص الفني (راسب).",
                    "تم الحفظ",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                txtNotes.Clear();
                _lastRecordedMileage = clsTechnicalInspection.GetLastRecordedMileage(_selectedVehicle.VehicleID);
                _UpdateTamperPreview();
                _LoadInspections();
            }
            else
            {
                MessageBox.Show("فشل حفظ سجل الفحص الفني في قاعدة البيانات.", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void _LoadInspections()
        {
            if (_selectedVehicle == null) return;

            bool hasValid = clsTechnicalInspection.HasValidTechnicalInspection(_selectedVehicle.VehicleID);
            lblValidityBanner.Text = hasValid
                ? $"سجل الفحوصات للمركبة [{_selectedVehicle.PlateNumber}] — الحالة الحالية: الفحص ساري المفعول ✓"
                : $"سجل الفحوصات للمركبة [{_selectedVehicle.PlateNumber}] — الحالة الحالية: لا يوجد فحص ساري ✗";
            lblValidityBanner.ForeColor = hasValid ? Color.FromArgb(22, 101, 52) : Color.FromArgb(185, 28, 28);

            dgvInspections.DataSource = clsTechnicalInspection.GetVehicleInspections(_selectedVehicle.VehicleID);
            foreach (DataGridViewColumn col in dgvInspections.Columns)
            {
                col.Width = 145;
                string key = col.Name.Replace(" ", "").Replace("_", "").ToLowerInvariant();
                switch (key)
                {
                    case "inspectionid": col.HeaderText = "رقم الفحص"; col.Width = 95; break;
                    case "vehicleid": col.HeaderText = "رقم المركبة"; col.Width = 95; break;
                    case "inspectiondate": col.HeaderText = "تاريخ الفحص"; break;
                    case "expirydate": col.HeaderText = "تاريخ الانتهاء"; break;
                    case "inspectionresult":
                    case "result": col.HeaderText = "نتيجة الفحص"; col.Width = 110; break;
                    case "testcentername": col.HeaderText = "مركز الفحص"; col.Width = 210; break;
                    case "paidfees": col.HeaderText = "الرسوم ($)"; col.Width = 105; break;
                    case "mileage": col.HeaderText = "قراءة العداد (كم)"; break;
                    case "ismileagetampered":
                    case "isodometertampered": col.HeaderText = "تلاعب بالعداد"; col.Width = 115; break;
                    case "notes": col.HeaderText = "ملاحظات"; col.Width = 220; break;
                }
            }
        }
    }
}