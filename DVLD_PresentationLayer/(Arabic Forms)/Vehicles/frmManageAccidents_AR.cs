using DVLD_BussnessLayer;
using DVLD_PresentationLayer.GlobalClasses;
using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace DVLD_PresentationLayer._Arabic_Forms_.Vehicles
{
    public partial class frmManageAccidents_AR : Form
    {
        private clsVehicle _selectedVehicle;
        private clsDriver _selectedDriver;
        private DataTable _dtAccidents;

        private readonly Color _clrDarkNavy = Color.FromArgb(20, 30, 46);
        private readonly Color _clrChampagneGold = Color.FromArgb(212, 180, 120);
        private readonly Color _clrDeepGold = Color.FromArgb(148, 118, 62);
        private readonly Color _clrIvoryBg = Color.FromArgb(245, 244, 240);

        private TextBox txtPlateSearch;
        private Button btnFindVehicle;
        private Label lblVehicleVal;

        private TextBox txtDriverSearch;
        private Button btnFindDriver;
        private Button btnUseOwnerDriver;
        private Label lblDriverVal;

        private DateTimePicker dtpAccidentDate;
        private TextBox txtLocation;
        private TextBox txtPoliceReportNo;
        private ComboBox cmbImpactPoint;
        private ComboBox cmbSeverity;
        private NumericUpDown numRepairCost;
        private TextBox txtDescription;
        private Button btnSaveAccident;

        private Button btnRefresh;
        private DataGridView dgvAccidents;

        public frmManageAccidents_AR()
        {
            InitializeComponent();
            _BuildUI();
            _LoadAccidents();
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
                Text = "إدارة سجل الحوادث وتقييم الأضرار",
                Font = new Font("Segoe UI", 14.5F, FontStyle.Bold),
                ForeColor = _clrDarkNavy,
                Location = new Point(470, 4),
                Size = new Size(438, 30),
                TextAlign = ContentAlignment.MiddleRight,
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                RightToLeft = RightToLeft.Yes
            };
            pnlTitle.Controls.Add(lblTitle);

            // بطاقة تسجيل حادث جديد
            Panel pnlForm = new Panel
            {
                Dock = DockStyle.Top,
                Height = 250,
                Width = 920,
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                RightToLeft = RightToLeft.Yes
            };

            Label lblHdr = new Label
            {
                Text = "تسجيل حادث مروري جديد للمركبة",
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
                Location = new Point(806, 40),
                Size = new Size(100, 24),
                TextAlign = ContentAlignment.MiddleRight,
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                RightToLeft = RightToLeft.Yes
            };
            txtPlateSearch = new TextBox
            {
                Font = new Font("Segoe UI", 9.5F),
                Location = new Point(626, 38),
                Size = new Size(174, 26),
                RightToLeft = RightToLeft.No,
                TextAlign = HorizontalAlignment.Left,
                Anchor = AnchorStyles.Top | AnchorStyles.Right
            };
            btnFindVehicle = _CreateNavyButton("بحث", 536, 37, 82, BtnFindVehicle_Click);

            lblVehicleVal = new Label
            {
                Text = "المركبة: غير محددة",
                Font = new Font("Segoe UI", 9.2F, FontStyle.Bold),
                ForeColor = _clrDarkNavy,
                Location = new Point(20, 40),
                Size = new Size(506, 24),
                TextAlign = ContentAlignment.MiddleRight,
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                RightToLeft = RightToLeft.Yes
            };

            // السطر 2: البحث عن السائق (اختياري)
            Label lblDriver = new Label
            {
                Text = "وطني السائق (اختياري):",
                Font = new Font("Segoe UI", 9F),
                Location = new Point(768, 78),
                Size = new Size(138, 24),
                TextAlign = ContentAlignment.MiddleRight,
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                RightToLeft = RightToLeft.Yes
            };
            txtDriverSearch = new TextBox
            {
                Font = new Font("Segoe UI", 9.5F),
                Location = new Point(594, 76),
                Size = new Size(168, 26),
                RightToLeft = RightToLeft.No,
                TextAlign = HorizontalAlignment.Left,
                Anchor = AnchorStyles.Top | AnchorStyles.Right
            };
            btnFindDriver = _CreateNavyButton("بحث", 506, 75, 80, BtnFindDriver_Click);
            btnUseOwnerDriver = _CreateNavyButton("مالك المركبة", 374, 75, 124, BtnUseOwnerDriver_Click);

            lblDriverVal = new Label
            {
                Text = "السائق: غير محدد",
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                ForeColor = Color.DimGray,
                Location = new Point(20, 78),
                Size = new Size(344, 24),
                TextAlign = ContentAlignment.MiddleRight,
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                RightToLeft = RightToLeft.Yes
            };

            // السطر 3: التاريخ + الموقع + رقم ضبط الشرطة
            Label lblDate = new Label
            {
                Text = "التاريخ *:",
                Font = new Font("Segoe UI", 9.5F),
                Location = new Point(834, 117),
                Size = new Size(72, 24),
                TextAlign = ContentAlignment.MiddleRight,
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                RightToLeft = RightToLeft.Yes
            };
            dtpAccidentDate = new DateTimePicker
            {
                Font = new Font("Segoe UI", 9.5F),
                Location = new Point(646, 115),
                Size = new Size(182, 26),
                Format = DateTimePickerFormat.Short,
                MaxDate = DateTime.Now,
                Anchor = AnchorStyles.Top | AnchorStyles.Right
            };

            Label lblLoc = new Label
            {
                Text = "الموقع *:",
                Font = new Font("Segoe UI", 9.5F),
                Location = new Point(566, 117),
                Size = new Size(72, 24),
                TextAlign = ContentAlignment.MiddleRight,
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                RightToLeft = RightToLeft.Yes
            };
            txtLocation = new TextBox
            {
                Font = new Font("Segoe UI", 9.5F),
                Location = new Point(340, 115),
                Size = new Size(220, 26),
                RightToLeft = RightToLeft.Yes,
                TextAlign = HorizontalAlignment.Right,
                Anchor = AnchorStyles.Top | AnchorStyles.Right
            };

            Label lblReport = new Label
            {
                Text = "رقم ضبط الشرطة:",
                Font = new Font("Segoe UI", 9F),
                Location = new Point(226, 117),
                Size = new Size(106, 24),
                TextAlign = ContentAlignment.MiddleRight,
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                RightToLeft = RightToLeft.Yes
            };
            txtPoliceReportNo = new TextBox
            {
                Font = new Font("Segoe UI", 9.5F),
                Location = new Point(20, 115),
                Size = new Size(200, 26),
                RightToLeft = RightToLeft.No,
                TextAlign = HorizontalAlignment.Left,
                Anchor = AnchorStyles.Top | AnchorStyles.Right
            };

            // السطر 4: جهة الضرر + شدة الحادث + تكلفة الإصلاح
            Label lblImpact = new Label
            {
                Text = "جهة الضرر *:",
                Font = new Font("Segoe UI", 9.5F),
                Location = new Point(806, 156),
                Size = new Size(100, 24),
                TextAlign = ContentAlignment.MiddleRight,
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                RightToLeft = RightToLeft.Yes
            };
            cmbImpactPoint = new ComboBox
            {
                Font = new Font("Segoe UI", 9.5F),
                Location = new Point(636, 154),
                Size = new Size(164, 26),
                DropDownStyle = ComboBoxStyle.DropDownList,
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                RightToLeft = RightToLeft.Yes
            };
            cmbImpactPoint.Items.AddRange(new object[]
            {
                "أمامي",
                "خلفي",
                "جانب أيسر",
                "جانب أيمن",
                "انقلاب",
                "متعدد الجهات"
            });
            cmbImpactPoint.SelectedIndex = 0;

            Label lblSeverity = new Label
            {
                Text = "الشدة *:",
                Font = new Font("Segoe UI", 9.5F),
                Location = new Point(558, 156),
                Size = new Size(70, 24),
                TextAlign = ContentAlignment.MiddleRight,
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                RightToLeft = RightToLeft.Yes
            };
            cmbSeverity = new ComboBox
            {
                Font = new Font("Segoe UI", 9F),
                Location = new Point(296, 154),
                Size = new Size(256, 26),
                DropDownStyle = ComboBoxStyle.DropDownList,
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                RightToLeft = RightToLeft.Yes
            };
            cmbSeverity.Items.AddRange(new object[]
            {
                "1 - بسيط (خدوش / أضرار خفيفة)",
                "2 - متوسط (أضرار هيكل قابلة للإصلاح)",
                "3 - شديد (أضرار هيكلية جسيمة)",
                "4 - خسارة كلية (شطب / إيقاف المركبة)"
            });
            cmbSeverity.SelectedIndex = 0;

            Label lblCost = new Label
            {
                Text = "تكلفة الإصلاح ($):",
                Font = new Font("Segoe UI", 9F),
                Location = new Point(176, 156),
                Size = new Size(112, 24),
                TextAlign = ContentAlignment.MiddleRight,
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                RightToLeft = RightToLeft.Yes
            };
            numRepairCost = new NumericUpDown
            {
                Font = new Font("Segoe UI", 9.5F),
                Location = new Point(20, 154),
                Size = new Size(150, 26),
                DecimalPlaces = 2,
                Minimum = 0,
                Maximum = 500000,
                Value = 0,
                RightToLeft = RightToLeft.No,
                TextAlign = HorizontalAlignment.Center,
                Anchor = AnchorStyles.Top | AnchorStyles.Right
            };

            // السطر 5: الوصف وزر الحفظ
            Label lblDesc = new Label
            {
                Text = "وصف الحادث:",
                Font = new Font("Segoe UI", 9.5F),
                Location = new Point(806, 198),
                Size = new Size(100, 24),
                TextAlign = ContentAlignment.MiddleRight,
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                RightToLeft = RightToLeft.Yes
            };
            txtDescription = new TextBox
            {
                Font = new Font("Segoe UI", 9.5F),
                Location = new Point(236, 196),
                Size = new Size(564, 26),
                RightToLeft = RightToLeft.Yes,
                TextAlign = HorizontalAlignment.Right,
                Anchor = AnchorStyles.Top | AnchorStyles.Right
            };

            btnSaveAccident = _CreateNavyButton("تسجيل الحادث", 20, 193, 202, BtnSaveAccident_Click);
            btnSaveAccident.Height = 34;

            pnlForm.Controls.AddRange(new Control[]
            {
                lblHdr, lblPlate, txtPlateSearch, btnFindVehicle, lblVehicleVal,
                lblDriver, txtDriverSearch, btnFindDriver, btnUseOwnerDriver, lblDriverVal,
                lblDate, dtpAccidentDate, lblLoc, txtLocation, lblReport, txtPoliceReportNo,
                lblImpact, cmbImpactPoint, lblSeverity, cmbSeverity, lblCost, numRepairCost,
                lblDesc, txtDescription, btnSaveAccident
            });

            // شريط علوي للجدول
            Panel pnlBar = new Panel
            {
                Dock = DockStyle.Top,
                Height = 42,
                Width = 920,
                BackColor = Color.Transparent,
                RightToLeft = RightToLeft.Yes
            };
            Label lblGridTitle = new Label
            {
                Text = "جميع سجلات الحوادث المسجلة بالنظام",
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                ForeColor = _clrDarkNavy,
                Location = new Point(550, 10),
                Size = new Size(358, 24),
                TextAlign = ContentAlignment.MiddleRight,
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                RightToLeft = RightToLeft.Yes
            };
            btnRefresh = new Button
            {
                Text = "تحديث",
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                BackColor = Color.White,
                ForeColor = _clrDarkNavy,
                FlatStyle = FlatStyle.Flat,
                Location = new Point(20, 7),
                Size = new Size(95, 28),
                Cursor = Cursors.Hand,
                Anchor = AnchorStyles.Top | AnchorStyles.Left,
                RightToLeft = RightToLeft.Yes
            };
            btnRefresh.FlatAppearance.BorderColor = Color.Gray;
            btnRefresh.FlatAppearance.BorderSize = 1;
            btnRefresh.Click += (s, e) => _LoadAccidents();

            pnlBar.Controls.AddRange(new Control[] { lblGridTitle, btnRefresh });

            dgvAccidents = _CreateStyledGrid();

            this.Controls.Add(dgvAccidents);
            this.Controls.Add(pnlBar);
            this.Controls.Add(pnlForm);
            this.Controls.Add(pnlTitle);
        }

        private string _ImpactPointToEnglish(string ar)
        {
            switch (ar)
            {
                case "أمامي": return "Front";
                case "خلفي": return "Rear";
                case "جانب أيسر": return "Left Side";
                case "جانب أيمن": return "Right Side";
                case "انقلاب": return "Rollover";
                case "متعدد الجهات": return "Multiple";
                default: return ar;
            }
        }

        private clsVehicleAccident.enSeverityLevel _GetSelectedSeverity()
        {
            switch (cmbSeverity.SelectedIndex)
            {
                case 0: return clsVehicleAccident.enSeverityLevel.Minor;
                case 1: return clsVehicleAccident.enSeverityLevel.Moderate;
                case 2: return clsVehicleAccident.enSeverityLevel.Severe;
                case 3: return clsVehicleAccident.enSeverityLevel.TotalLoss;
                default: return clsVehicleAccident.enSeverityLevel.Minor;
            }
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
                lblVehicleVal.ForeColor = Color.FromArgb(185, 28, 28);
                MessageBox.Show("لم يتم العثور على المركبة.", "غير موجودة", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            clsPerson owner = _selectedVehicle.OwnerInfo;
            string ownerName = owner != null ? $"{owner.FirstName} {owner.LastName}" : "غير معروف";
            lblVehicleVal.Text = $"المركبة: {_selectedVehicle.PlateNumber} ({_selectedVehicle.Make} {_selectedVehicle.Model}) | المالك: {ownerName}";
            lblVehicleVal.ForeColor = _clrDarkNavy;
        }

        private void BtnFindDriver_Click(object sender, EventArgs e)
        {
            string query = txtDriverSearch.Text.Trim();
            if (string.IsNullOrEmpty(query))
            {
                MessageBox.Show("يرجى إدخال الرقم الوطني أو رقم الشخص للسائق.", "بيانات مطلوبة", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            clsPerson person = clsPerson.Find(query);
            if (person == null && int.TryParse(query, out int personID))
                person = clsPerson.Find(personID);

            if (person == null)
            {
                _selectedDriver = null;
                lblDriverVal.Text = "السائق: غير موجود";
                lblDriverVal.ForeColor = Color.FromArgb(185, 28, 28);
                return;
            }

            clsDriver driver = clsDriver.FindByPersonID(person.PersonID);
            if (driver == null)
            {
                _selectedDriver = null;
                lblDriverVal.Text = "هذا الشخص غير مسجل كسائق";
                lblDriverVal.ForeColor = Color.FromArgb(185, 28, 28);
                return;
            }

            _selectedDriver = driver;
            lblDriverVal.Text = $"السائق: {person.FirstName} {person.LastName} (#{driver.DriverID})";
            lblDriverVal.ForeColor = Color.FromArgb(22, 101, 52);
        }

        private void BtnUseOwnerDriver_Click(object sender, EventArgs e)
        {
            if (_selectedVehicle == null)
            {
                MessageBox.Show("يرجى اختيار المركبة أولاً.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            clsDriver ownerDriver = clsDriver.FindByPersonID(_selectedVehicle.CurrentOwnerPersonID);
            if (ownerDriver == null)
            {
                _selectedDriver = null;
                lblDriverVal.Text = "مالك المركبة غير مسجل كسائق";
                lblDriverVal.ForeColor = Color.FromArgb(185, 28, 28);
                return;
            }

            _selectedDriver = ownerDriver;
            clsPerson owner = _selectedVehicle.OwnerInfo;
            lblDriverVal.Text = $"السائق (المالك): {(owner != null ? owner.FirstName + " " + owner.LastName : "")} (#{ownerDriver.DriverID})";
            lblDriverVal.ForeColor = Color.FromArgb(22, 101, 52);
        }

        private void BtnSaveAccident_Click(object sender, EventArgs e)
        {
            if (_selectedVehicle == null)
            {
                MessageBox.Show("يرجى تحديد المركبة أولاً.", "خطأ في التحقق", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtLocation.Text))
            {
                MessageBox.Show("يرجى إدخال موقع الحادث.", "خطأ في التحقق", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            clsVehicleAccident.enSeverityLevel severity = _GetSelectedSeverity();
            if (severity == clsVehicleAccident.enSeverityLevel.TotalLoss)
            {
                DialogResult warn = MessageBox.Show(
                    "تنبيه: تسجيل الحادث بدرجة (خسارة كلية) سيؤدي إلى إيقاف/شطب المركبة تلقائياً.\nهل أنت متأكد من المتابعة؟",
                    "تأكيد خسارة كلية",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);
                if (warn != DialogResult.Yes) return;
            }

            clsVehicleAccident accident = new clsVehicleAccident
            {
                VehicleID = _selectedVehicle.VehicleID,
                DriverID = _selectedDriver != null ? (int?)_selectedDriver.DriverID : null,
                AccidentDate = dtpAccidentDate.Value,
                Location = txtLocation.Text.Trim(),
                ImpactPoint = _ImpactPointToEnglish(cmbImpactPoint.SelectedItem.ToString()),
                SeverityLevel = severity,
                RepairCost = numRepairCost.Value,
                PoliceReportNo = txtPoliceReportNo.Text.Trim(),
                Description = txtDescription.Text.Trim(),
                CreatedByUserID = clsGlobal.CurrentUser != null ? clsGlobal.CurrentUser.UserID : 1
            };

            if (accident.AddNew())
            {
                MessageBox.Show("تم تسجيل سجل الحادث بنجاح.", "تم الحفظ", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtLocation.Clear();
                txtPoliceReportNo.Clear();
                txtDescription.Clear();
                numRepairCost.Value = 0;
                _LoadAccidents();
            }
            else
            {
                MessageBox.Show("فشل تسجيل الحادث في قاعدة البيانات.", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void _LoadAccidents()
        {
            _dtAccidents = clsVehicleAccident.GetAllAccidents();
            dgvAccidents.DataSource = _dtAccidents;
            foreach (DataGridViewColumn col in dgvAccidents.Columns)
            {
                col.Width = 145;
                string key = col.Name.Replace(" ", "").Replace("_", "").ToLowerInvariant();
                switch (key)
                {
                    case "accidentid": col.HeaderText = "رقم الحادث"; col.Width = 95; break;
                    case "vehicleid": col.HeaderText = "رقم المركبة"; col.Width = 95; break;
                    case "driverid": col.HeaderText = "رقم السائق"; col.Width = 90; break;
                    case "platenumber":
                    case "plateno": col.HeaderText = "رقم اللوحة"; break;
                    case "accidentdate": col.HeaderText = "تاريخ الحادث"; break;
                    case "location": col.HeaderText = "الموقع"; col.Width = 180; break;
                    case "impactpoint": col.HeaderText = "جهة الضرر"; col.Width = 120; break;
                    case "severitylevel":
                    case "severity": col.HeaderText = "درجة الخطورة"; col.Width = 125; break;
                    case "repaircost": col.HeaderText = "تكلفة الإصلاح ($)"; col.Width = 130; break;
                    case "policereportno": col.HeaderText = "رقم ضبط الشرطة"; col.Width = 140; break;
                    case "description": col.HeaderText = "الوصف"; col.Width = 230; break;
                }
            }
        }
    }
}