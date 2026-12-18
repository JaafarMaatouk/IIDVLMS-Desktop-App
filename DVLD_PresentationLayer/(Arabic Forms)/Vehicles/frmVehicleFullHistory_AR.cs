using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using DVLD_BussnessLayer;

namespace DVLD_PresentationLayer._Arabic_Forms_.Vehicles
{
    public partial class frmVehicleFullHistory_AR : Form
    {
        private clsVehicle _selectedVehicle;

        private readonly Color _clrDarkNavy = Color.FromArgb(20, 30, 46);
        private readonly Color _clrChampagneGold = Color.FromArgb(212, 180, 120);
        private readonly Color _clrDeepGold = Color.FromArgb(148, 118, 62);
        private readonly Color _clrIvoryBg = Color.FromArgb(245, 244, 240);

        private TextBox txtPlateSearch;
        private Button btnSearch;

        private Label lblVehicleTitleVal;
        private Label lblOwnerVal;
        private Label lblSpecsVal;
        private Label lblMechanicalSpecsVal;
        private Label lblStatusBadgesVal;
        private Label lblForensicBadgesVal;

        private TabControl tabHistory;
        private TabPage tpOwnership;
        private TabPage tpInspections;
        private TabPage tpViolations;
        private TabPage tpDetentions;
        private TabPage tpAccidents;

        private DataGridView dgvOwnership;
        private DataGridView dgvInspections;
        private DataGridView dgvViolations;
        private DataGridView dgvDetentions;
        private DataGridView dgvAccidents;

        public frmVehicleFullHistory_AR()
        {
            InitializeComponent();
            _BuildUI();
        }

        private void _BuildUI()
        {
            this.Size = new Size(960, 680);
            this.BackColor = _clrIvoryBg;
            this.Padding = new Padding(12, 10, 8, 10);
            this.RightToLeft = RightToLeft.Yes;
            this.RightToLeftLayout = false;

            Panel pnlTitle = new Panel
            {
                Dock = DockStyle.Top,
                Height = 38,
                Width = 940,
                BackColor = Color.Transparent,
                RightToLeft = RightToLeft.Yes
            };
            Label lblTitle = new Label
            {
                Text = "السجل الكامل لدورة حياة المركبة والتدقيق الجنائي",
                Font = new Font("Segoe UI", 14.5F, FontStyle.Bold),
                ForeColor = _clrDarkNavy,
                Location = new Point(14, 4),
                Size = new Size(912, 30),
                TextAlign = ContentAlignment.MiddleLeft,
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
                RightToLeft = RightToLeft.Yes
            };
            pnlTitle.Controls.Add(lblTitle);

            // بطاقة البحث والملخص
            Panel pnlSummary = new Panel
            {
                Dock = DockStyle.Top,
                Height = 220,
                Width = 940,
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                RightToLeft = RightToLeft.Yes
            };

            Label lblSearchPrompt = new Label
            {
                Text = "البحث عن مركبة برقم اللوحة:",
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                ForeColor = _clrDarkNavy,
                Location = new Point(716, 14),
                Size = new Size(210, 24),
                TextAlign = ContentAlignment.MiddleLeft,
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                RightToLeft = RightToLeft.Yes
            };

            txtPlateSearch = new TextBox
            {
                Font = new Font("Segoe UI", 10F),
                Location = new Point(510, 12),
                Size = new Size(198, 27),
                RightToLeft = RightToLeft.No,
                TextAlign = HorizontalAlignment.Left,
                Anchor = AnchorStyles.Top | AnchorStyles.Right
            };
            txtPlateSearch.KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Enter)
                {
                    e.SuppressKeyPress = true;
                    _LoadFullVehicleHistory();
                }
            };

            btnSearch = new Button
            {
                Text = "عرض السجل الكامل",
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                BackColor = _clrDarkNavy,
                ForeColor = _clrChampagneGold,
                FlatStyle = FlatStyle.Flat,
                Location = new Point(342, 11),
                Size = new Size(158, 29),
                Cursor = Cursors.Hand,
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                RightToLeft = RightToLeft.Yes
            };
            btnSearch.FlatAppearance.BorderColor = _clrChampagneGold;
            btnSearch.FlatAppearance.BorderSize = 1;
            btnSearch.Click += (s, e) => _LoadFullVehicleHistory();

            Panel pnlLine = new Panel
            {
                Location = new Point(14, 48),
                Size = new Size(912, 1),
                BackColor = Color.LightGray,
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
            };

            lblVehicleTitleVal = new Label
            {
                Text = "المركبة: أدخل رقم اللوحة أعلاه لعرض السجل الكامل.",
                Font = new Font("Segoe UI", 10.5F, FontStyle.Bold),
                ForeColor = _clrDeepGold,
                Location = new Point(14, 56),
                Size = new Size(912, 24),
                TextAlign = ContentAlignment.MiddleLeft,
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
                RightToLeft = RightToLeft.Yes
            };

            lblOwnerVal = new Label
            {
                Text = "المالك الحالي: ---",
                Font = new Font("Segoe UI", 9.3F, FontStyle.Bold),
                ForeColor = _clrDarkNavy,
                Location = new Point(14, 83),
                Size = new Size(912, 23),
                TextAlign = ContentAlignment.MiddleLeft,
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
                RightToLeft = RightToLeft.Yes
            };

            lblSpecsVal = new Label
            {
                Text = "بيانات التسجيل والهيكل: ---",
                Font = new Font("Segoe UI", 9.2F),
                ForeColor = Color.FromArgb(60, 60, 60),
                Location = new Point(14, 108),
                Size = new Size(912, 23),
                TextAlign = ContentAlignment.MiddleLeft,
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
                RightToLeft = RightToLeft.Yes
            };

            lblMechanicalSpecsVal = new Label
            {
                Text = "المواصفات الميكانيكية والمحرك: ---",
                Font = new Font("Segoe UI", 9.1F),
                ForeColor = Color.FromArgb(40, 55, 71),
                Location = new Point(14, 133),
                Size = new Size(912, 23),
                TextAlign = ContentAlignment.MiddleLeft,
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
                RightToLeft = RightToLeft.Yes
            };

            lblStatusBadgesVal = new Label
            {
                Text = "ملخص الامتثال القانوني: ---",
                Font = new Font("Segoe UI", 9.3F, FontStyle.Bold),
                ForeColor = Color.DimGray,
                Location = new Point(14, 160),
                Size = new Size(912, 24),
                TextAlign = ContentAlignment.MiddleLeft,
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
                RightToLeft = RightToLeft.Yes
            };

            lblForensicBadgesVal = new Label
            {
                Text = "التدقيق الجنائي والسلامة: ---",
                Font = new Font("Segoe UI", 9.3F, FontStyle.Bold),
                ForeColor = Color.DimGray,
                Location = new Point(14, 186),
                Size = new Size(912, 24),
                TextAlign = ContentAlignment.MiddleLeft,
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
                RightToLeft = RightToLeft.Yes
            };

            pnlSummary.Controls.AddRange(new Control[]
            {
                lblSearchPrompt, txtPlateSearch, btnSearch, pnlLine,
                lblVehicleTitleVal, lblOwnerVal, lblSpecsVal, lblMechanicalSpecsVal, lblStatusBadgesVal, lblForensicBadgesVal
            });

            Panel pnlSpacer = new Panel { Dock = DockStyle.Top, Height = 8, BackColor = Color.Transparent };

            // التبويبات الخمسة المصنفة
            tabHistory = new TabControl
            {
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                RightToLeft = RightToLeft.Yes,
                RightToLeftLayout = true
            };

            tpOwnership = new TabPage("1. نقل الملكية (0)") { BackColor = Color.White, RightToLeft = RightToLeft.Yes };
            tpInspections = new TabPage("2. الفحص الفني (0)") { BackColor = Color.White, RightToLeft = RightToLeft.Yes };
            tpViolations = new TabPage("3. المخالفات المرورية (0)") { BackColor = Color.White, RightToLeft = RightToLeft.Yes };
            tpDetentions = new TabPage("4. سجل الحجز وفك الحجز (0)") { BackColor = Color.White, RightToLeft = RightToLeft.Yes };
            tpAccidents = new TabPage("5. سجل الحوادث (0)") { BackColor = Color.White, RightToLeft = RightToLeft.Yes };

            dgvOwnership = _CreateStyledGrid();
            dgvInspections = _CreateStyledGrid();
            dgvViolations = _CreateStyledGrid();
            dgvDetentions = _CreateStyledGrid();
            dgvAccidents = _CreateStyledGrid();

            tpOwnership.Controls.Add(dgvOwnership);
            tpInspections.Controls.Add(dgvInspections);
            tpViolations.Controls.Add(dgvViolations);
            tpDetentions.Controls.Add(dgvDetentions);
            tpAccidents.Controls.Add(dgvAccidents);

            tabHistory.TabPages.AddRange(new TabPage[] { tpOwnership, tpInspections, tpViolations, tpDetentions, tpAccidents });

            this.Controls.Add(tabHistory);
            this.Controls.Add(pnlSpacer);
            this.Controls.Add(pnlSummary);
            this.Controls.Add(pnlTitle);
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

        private string _FuelTypeToArabic(string en)
        {
            if (string.IsNullOrEmpty(en)) return "---";
            switch (en.Trim())
            {
                case "Gasoline": return "بنزين";
                case "Diesel": return "ديزل (مازوت)";
                case "Hybrid": return "هجين (هايبرد)";
                case "Electric": return "كهربائي";
                case "LPG / Gas": return "غاز (LPG)";
                default: return en;
            }
        }

        private string _BodyTypeToArabic(string en)
        {
            if (string.IsNullOrEmpty(en)) return "---";
            switch (en.Trim())
            {
                case "Sedan": return "سيدان";
                case "SUV": return "دفع رباعي (SUV)";
                case "Hatchback": return "هاتشباك";
                case "Coupe": return "كوبيه";
                case "Pickup": return "بيك أب";
                case "Van / Minibus": return "فان / ميني باص";
                case "Truck": return "شاحنة";
                case "Bus": return "باص (حافلة)";
                case "Motorcycle": return "دراجة نارية";
                default: return en;
            }
        }

        private string _TransmissionToArabic(string en)
        {
            if (string.IsNullOrEmpty(en)) return "---";
            switch (en.Trim())
            {
                case "Automatic": return "أوتوماتيك";
                case "Manual": return "عادي (يدوي)";
                case "CVT": return "متغير باستمرار (CVT)";
                case "Dual-Clutch (DCT)": return "قابض مزدوج (DCT)";
                default: return en;
            }
        }

        private string _DriveTypeToArabic(string en)
        {
            if (string.IsNullOrEmpty(en)) return "---";
            switch (en.Trim())
            {
                case "FWD": return "أمامي (FWD)";
                case "RWD": return "خلفي (RWD)";
                case "AWD": return "كلي (AWD)";
                case "4WD": return "رباعي (4WD)";
                default: return en;
            }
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

        private void _LoadFullVehicleHistory()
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
                lblVehicleTitleVal.Text = "المركبة: غير موجودة";
                lblVehicleTitleVal.ForeColor = Color.FromArgb(185, 28, 28);
                lblOwnerVal.Text = "المالك الحالي: ---";
                lblSpecsVal.Text = "بيانات التسجيل والهيكل: ---";
                lblMechanicalSpecsVal.Text = "المواصفات الميكانيكية والمحرك: ---";
                lblStatusBadgesVal.Text = "ملخص الامتثال القانوني: ---";
                lblStatusBadgesVal.ForeColor = Color.DimGray;
                lblForensicBadgesVal.Text = "التدقيق الجنائي والسلامة: ---";
                lblForensicBadgesVal.ForeColor = Color.DimGray;

                dgvOwnership.DataSource = null;
                dgvInspections.DataSource = null;
                dgvViolations.DataSource = null;
                dgvDetentions.DataSource = null;
                dgvAccidents.DataSource = null;

                tpOwnership.Text = "1. نقل الملكية (0)";
                tpInspections.Text = "2. الفحص الفني (0)";
                tpViolations.Text = "3. المخالفات المرورية (0)";
                tpDetentions.Text = "4. سجل الحجز وفك الحجز (0)";
                tpAccidents.Text = "5. سجل الحوادث (0)";

                MessageBox.Show("لم يتم العثور على مركبة مطابقة لرقم اللوحة المدخل.", "غير موجودة", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            int vid = _selectedVehicle.VehicleID;
            clsPerson owner = _selectedVehicle.OwnerInfo;
            clsLicenseClass lc = clsLicenseClass.Find(_selectedVehicle.RequiredLicenseClassID);

            lblVehicleTitleVal.ForeColor = _clrDeepGold;
            lblVehicleTitleVal.Text = $"المركبة #{vid}: [{_selectedVehicle.PlateNumber}]  {_selectedVehicle.Make} {_selectedVehicle.Model} ({_selectedVehicle.ManufactureYear})";
            lblOwnerVal.Text = owner != null
                ? $"المالك الحالي: {owner.FirstName} {owner.SecondName} {owner.LastName}  |  الرقم الوطني: {owner.NationalNo}  |  الهاتف: {owner.Phone}"
                : $"معرّف المالك الحالي: {_selectedVehicle.CurrentOwnerPersonID}";

            lblSpecsVal.Text =
                $"الشاصيه (VIN): {_selectedVehicle.ChassisNumber}  |  اللون: {_selectedVehicle.Color}  |  " +
                $"الهيكل: {_BodyTypeToArabic(_selectedVehicle.BodyType)} ({_selectedVehicle.NumberOfDoors} أبواب، {_selectedVehicle.SeatingCapacity} مقاعد)  |  " +
                $"الفئة: {(lc != null ? lc.ClassName : "غير متوفر")}";

            string engineSummary = string.Equals(_selectedVehicle.FuelType, "Electric", StringComparison.OrdinalIgnoreCase)
                ? "محرك كهربائي"
                : $"{_selectedVehicle.EngineCapacityCC} سم³ ({_selectedVehicle.CylindersCount} أسطوانات)";

            lblMechanicalSpecsVal.Text =
                $"المحرك: {engineSummary}  |  القدرة: {_selectedVehicle.HorsepowerHP} حصان  |  العزم: {_selectedVehicle.TorqueNm} ن.م  |  " +
                $"الوقود: {_FuelTypeToArabic(_selectedVehicle.FuelType)} ({_selectedVehicle.FuelTankCapacityLiters} لتر)  |  " +
                $"الناقل: {_TransmissionToArabic(_selectedVehicle.TransmissionType)} ({_DriveTypeToArabic(_selectedVehicle.DriveType)})  |  " +
                $"الوزن: {_selectedVehicle.CurbWeightKg:N0} كغ";

            bool isDetained = clsDetainedVehicle.IsVehicleDetained(vid);
            bool hasUnpaid = clsTrafficViolation.HasUnpaidViolations(vid);
            bool hasInspection = clsTechnicalInspection.HasValidTechnicalInspection(vid);

            lblStatusBadgesVal.Text =
                $"الحالة: {(_selectedVehicle.IsActive ? "فعّالة" : "موقوفة (مشطوبة)")}   |   " +
                $"الحجز: {(isDetained ? "محجوزة حالياً" : "سليمة")}   |   " +
                $"المخالفات: {(hasUnpaid ? "توجد غرامات غير مدفوعة" : "خالية من المخالفات")}   |   " +
                $"الفحص الفني: {(hasInspection ? "ساري المفعول" : "منتهي / لا يوجد")}";
            lblStatusBadgesVal.ForeColor = (_selectedVehicle.IsActive && !isDetained && !hasUnpaid && hasInspection)
                ? Color.FromArgb(22, 101, 52)
                : Color.FromArgb(185, 28, 28);

            // تحميل الجداول الخمسة من طبقة الأعمال فقط (3-Tier)
            DataTable dtOwn = clsVehicleOwnership.GetOwnershipHistory(vid);
            DataTable dtInsp = clsTechnicalInspection.GetVehicleInspections(vid);
            DataTable dtViol = clsTrafficViolation.GetVehicleViolations(vid);
            DataTable dtDet = clsDetainedVehicle.GetVehicleDetainHistory(vid);
            DataTable dtAcc = clsVehicleAccident.GetVehicleAccidents(vid);

            int lastMileage = clsTechnicalInspection.GetLastRecordedMileage(vid);
            bool isTampered = clsTechnicalInspection.IsOdometerTampered(vid);

            lblForensicBadgesVal.Text =
                $"الحوادث المسجلة: {dtAcc.Rows.Count}   |   " +
                $"آخر قراءة عداد: {lastMileage:N0} كم   |   " +
                $"سلامة العداد: {(isTampered ? "متلاعب به (مُرجَع للخلف!)" : "سليم")}";
            lblForensicBadgesVal.ForeColor = isTampered ? Color.FromArgb(185, 28, 28) : Color.FromArgb(22, 101, 52);

            dgvOwnership.DataSource = dtOwn;
            dgvInspections.DataSource = dtInsp;
            dgvViolations.DataSource = dtViol;
            dgvDetentions.DataSource = dtDet;
            dgvAccidents.DataSource = dtAcc;

            _FormatColumns(dgvOwnership);
            _FormatColumns(dgvInspections);
            _FormatColumns(dgvViolations);
            _FormatColumns(dgvDetentions);
            _FormatColumns(dgvAccidents);

            if (dgvAccidents.Columns.Contains("SeverityLevel"))
                dgvAccidents.Columns["SeverityLevel"].Visible = false;

            tpOwnership.Text = $"1. نقل الملكية ({dtOwn.Rows.Count})";
            tpInspections.Text = $"2. الفحص الفني ({dtInsp.Rows.Count})";
            tpViolations.Text = $"3. المخالفات المرورية ({dtViol.Rows.Count})";
            tpDetentions.Text = $"4. سجل الحجز وفك الحجز ({dtDet.Rows.Count})";
            tpAccidents.Text = $"5. سجل الحوادث ({dtAcc.Rows.Count})";
        }

        private void _FormatColumns(DataGridView dgv)
        {
            foreach (DataGridViewColumn col in dgv.Columns)
            {
                col.Width = 160;
                string key = col.Name.Replace(" ", "").Replace("_", "").ToLowerInvariant();
                switch (key)
                {
                    case "ownershipid": col.HeaderText = "رقم الملكية"; col.Width = 100; break;
                    case "inspectionid": col.HeaderText = "رقم الفحص"; col.Width = 95; break;
                    case "violationid": col.HeaderText = "رقم المخالفة"; col.Width = 100; break;
                    case "detainid": col.HeaderText = "رقم الحجز"; col.Width = 95; break;
                    case "accidentid": col.HeaderText = "رقم الحادث"; col.Width = 95; break;
                    case "vehicleid": col.HeaderText = "رقم المركبة"; col.Width = 95; break;
                    case "driverid": col.HeaderText = "رقم السائق"; col.Width = 90; break;
                    case "platenumber":
                    case "plateno": col.HeaderText = "رقم اللوحة"; break;
                    case "ownerfullname":
                    case "ownername": col.HeaderText = "اسم المالك"; col.Width = 200; break;
                    case "ownernationalno":
                    case "nationalno": col.HeaderText = "الرقم الوطني"; break;
                    case "ownershipstartdate":
                    case "startdate": col.HeaderText = "تاريخ بدء الملكية"; break;
                    case "ownershipenddate":
                    case "enddate": col.HeaderText = "تاريخ الانتهاء"; break;
                    case "saleprice": col.HeaderText = "قيمة البيع ($)"; break;
                    case "iscurrentowner": col.HeaderText = "المالك الحالي"; col.Width = 105; break;
                    case "inspectiondate": col.HeaderText = "تاريخ الفحص"; break;
                    case "expirydate": col.HeaderText = "تاريخ الانتهاء"; break;
                    case "inspectionresult":
                    case "result": col.HeaderText = "النتيجة"; col.Width = 110; break;
                    case "testcentername": col.HeaderText = "مركز الفحص"; col.Width = 210; break;
                    case "paidfees": col.HeaderText = "الرسوم ($)"; col.Width = 110; break;
                    case "mileage": col.HeaderText = "قراءة العداد (كم)"; break;
                    case "ismileagetampered":
                    case "isodometertampered": col.HeaderText = "تلاعب بالعداد"; col.Width = 120; break;
                    case "violationdate": col.HeaderText = "تاريخ المخالفة"; break;
                    case "violationtype": col.HeaderText = "نوع المخالفة"; col.Width = 200; break;
                    case "location": col.HeaderText = "الموقع"; col.Width = 180; break;
                    case "fineamount":
                    case "finefees": col.HeaderText = "الغرامة ($)"; col.Width = 115; break;
                    case "ispaid": col.HeaderText = "مدفوعة"; col.Width = 85; break;
                    case "paymentdate": col.HeaderText = "تاريخ الدفع"; break;
                    case "detaindate": col.HeaderText = "تاريخ الحجز"; break;
                    case "detainreason": col.HeaderText = "سبب الحجز"; col.Width = 190; break;
                    case "isreleased": col.HeaderText = "تم فك الحجز"; col.Width = 105; break;
                    case "releasedate": col.HeaderText = "تاريخ فك الحجز"; break;
                    case "accidentdate": col.HeaderText = "تاريخ الحادث"; break;
                    case "impactpoint": col.HeaderText = "جهة الضرر"; col.Width = 120; break;
                    case "severityname":
                    case "severitytext":
                    case "severity":
                    case "severitydescription": col.HeaderText = "درجة الخطورة"; col.Width = 140; break;
                    case "repaircost": col.HeaderText = "تكلفة الإصلاح ($)"; col.Width = 135; break;
                    case "policereportno": col.HeaderText = "رقم ضبط الشرطة"; break;
                    case "description": col.HeaderText = "الوصف"; col.Width = 220; break;
                    case "notes": col.HeaderText = "ملاحظات"; col.Width = 210; break;
                    case "drivername":
                    case "driverfullname": col.HeaderText = "اسم السائق"; col.Width = 190; break;
                    case "createdbyuser":
                    case "createdbyusername":
                    case "createdbyuserid": col.HeaderText = "الموظف المسجل"; break;
                    case "detainedbyuser":
                    case "detainedbyusername":
                    case "detainedbyuserid": col.HeaderText = "الموظف الحاجز"; break;
                    case "releasedbyuser":
                    case "releasedbyusername":
                    case "releasedbyuserid": col.HeaderText = "الموظف المفرج"; break;
                }
            }
        }
    }
}