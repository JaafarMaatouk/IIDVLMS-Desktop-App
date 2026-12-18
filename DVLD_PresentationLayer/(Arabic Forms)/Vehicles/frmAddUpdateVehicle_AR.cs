using DVLD_BussnessLayer;
using DVLD_PresentationLayer.GlobalClasses;
using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace DVLD_PresentationLayer._Arabic_Forms_.Vehicles
{
    public partial class frmAddUpdateVehicle_AR : Form
    {
        public enum enMode { AddNew = 0, Update = 1 }
        private enMode _mode = enMode.AddNew;

        private int _vehicleID = -1;
        private clsVehicle _vehicle;
        private clsPerson _selectedOwner;

        private readonly Action _onSavedCallback;

        private readonly Color _clrDarkNavy = Color.FromArgb(20, 30, 46);
        private readonly Color _clrChampagneGold = Color.FromArgb(212, 180, 120);
        private readonly Color _clrDeepGold = Color.FromArgb(148, 118, 62);
        private readonly Color _clrIvoryBg = Color.FromArgb(245, 244, 240);

        private Label lblFormTitle;
        private TextBox txtOwnerSearch;
        private Button btnFindOwner;
        private Label lblOwnerNameVal;
        private Label lblOwnerNationalNoVal;
        private Label lblOwnerPhoneVal;

        // البطاقة 2: البيانات الأساسية والتسجيلية
        private TextBox txtPlateNumber;
        private TextBox txtChassisNumber;
        private TextBox txtMake;
        private TextBox txtModel;
        private NumericUpDown numYear;
        private TextBox txtColor;
        private ComboBox cmbFuelType;
        private ComboBox cmbLicenseClass;
        private CheckBox chkIsActive;

        // البطاقة 3: المواصفات الفنية والميكانيكية
        private ComboBox cmbBodyType;
        private NumericUpDown numDoors;
        private NumericUpDown numSeats;
        private NumericUpDown numEngineCC;
        private Label lblEngineLimitHint;
        private NumericUpDown numCylinders;
        private NumericUpDown numHorsepower;
        private NumericUpDown numTorque;
        private ComboBox cmbTransmission;
        private ComboBox cmbDriveType;
        private NumericUpDown numFuelTank;
        private NumericUpDown numCurbWeight;

        private Button btnSave;
        private Button btnReset;

        public frmAddUpdateVehicle_AR(Action onSavedCallback = null)
        {
            InitializeComponent();
            _mode = enMode.AddNew;
            _onSavedCallback = onSavedCallback;
            _BuildUI();
            _LoadLicenseClasses();
            _ResetDefaultValues();
        }

        public frmAddUpdateVehicle_AR(int vehicleID, Action onSavedCallback = null)
        {
            InitializeComponent();
            _mode = enMode.Update;
            _vehicleID = vehicleID;
            _onSavedCallback = onSavedCallback;
            _BuildUI();
            _LoadLicenseClasses();
            _LoadVehicleData();
        }

        private void _BuildUI()
        {
            this.BackColor = _clrIvoryBg;
            this.AutoScroll = true;
            this.Padding = new Padding(12, 10, 8, 16);
            this.RightToLeft = RightToLeft.Yes;
            this.RightToLeftLayout = false;

            // عنوان الشاشة
            Panel pnlHeader = new Panel
            {
                Dock = DockStyle.Top,
                Height = 42,
                Width = 920,
                BackColor = Color.Transparent,
                RightToLeft = RightToLeft.Yes
            };

            lblFormTitle = new Label
            {
                Text = _mode == enMode.AddNew ? "تسجيل مركبة جديدة" : $"تعديل بيانات المركبة (المعرّف: {_vehicleID})",
                Font = new Font("Segoe UI", 15F, FontStyle.Bold),
                ForeColor = _clrDarkNavy,
                Location = new Point(480, 4),
                Size = new Size(430, 32),
                TextAlign = ContentAlignment.MiddleRight,
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                RightToLeft = RightToLeft.Yes
            };
            pnlHeader.Controls.Add(lblFormTitle);

            // ==========================================
            // 1. بطاقة تعريف مالك المركبة
            // ==========================================
            Panel pnlOwner = new Panel
            {
                Dock = DockStyle.Top,
                Height = 136,
                Width = 920,
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                RightToLeft = RightToLeft.Yes
            };

            Label lblOwnerHeader = new Label
            {
                Text = "1. تحديد مالك المركبة",
                Font = new Font("Segoe UI", 10.5F, FontStyle.Bold),
                ForeColor = _clrDeepGold,
                Location = new Point(580, 10),
                Size = new Size(320, 24),
                TextAlign = ContentAlignment.MiddleRight,
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                RightToLeft = RightToLeft.Yes
            };
            pnlOwner.Controls.Add(lblOwnerHeader);

            Label lblSearchPrompt = new Label
            {
                Text = "الرقم الوطني أو رقم الشخص:",
                Font = new Font("Segoe UI", 9.5F),
                ForeColor = _clrDarkNavy,
                Location = new Point(710, 45),
                Size = new Size(190, 25),
                TextAlign = ContentAlignment.MiddleRight,
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                RightToLeft = RightToLeft.Yes
            };
            pnlOwner.Controls.Add(lblSearchPrompt);

            txtOwnerSearch = new TextBox
            {
                Font = new Font("Segoe UI", 10F),
                Location = new Point(500, 44),
                Size = new Size(200, 27),
                RightToLeft = RightToLeft.No,
                TextAlign = HorizontalAlignment.Left,
                Anchor = AnchorStyles.Top | AnchorStyles.Right
            };
            pnlOwner.Controls.Add(txtOwnerSearch);

            btnFindOwner = new Button
            {
                Text = "بحث عن المالك",
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                BackColor = _clrDarkNavy,
                ForeColor = _clrChampagneGold,
                FlatStyle = FlatStyle.Flat,
                Location = new Point(370, 43),
                Size = new Size(120, 29),
                Cursor = Cursors.Hand,
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                RightToLeft = RightToLeft.Yes
            };
            btnFindOwner.FlatAppearance.BorderColor = _clrChampagneGold;
            btnFindOwner.FlatAppearance.BorderSize = 1;
            btnFindOwner.Click += BtnFindOwner_Click;
            pnlOwner.Controls.Add(btnFindOwner);

            lblOwnerNameVal = _AddInfoField(pnlOwner, "الاسم الكامل:", "غير محدد", 810, 90, 90, 255, RightToLeft.Yes);
            lblOwnerNationalNoVal = _AddInfoField(pnlOwner, "الرقم الوطني:", "---", 450, 90, 90, 135, RightToLeft.No);
            lblOwnerPhoneVal = _AddInfoField(pnlOwner, "الهاتف:", "---", 240, 90, 60, 195, RightToLeft.No);

            Panel pnlSpacer1 = new Panel { Dock = DockStyle.Top, Height = 10, BackColor = Color.Transparent };

            // ==========================================
            // 2. بطاقة البيانات الأساسية والتسجيلية
            // ==========================================
            Panel pnlSpecs = new Panel
            {
                Dock = DockStyle.Top,
                Height = 248,
                Width = 920,
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                RightToLeft = RightToLeft.Yes
            };

            Label lblSpecsHeader = new Label
            {
                Text = "2. بيانات التسجيل والهوية الأساسية",
                Font = new Font("Segoe UI", 10.5F, FontStyle.Bold),
                ForeColor = _clrDeepGold,
                Location = new Point(560, 10),
                Size = new Size(340, 24),
                TextAlign = ContentAlignment.MiddleRight,
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                RightToLeft = RightToLeft.Yes
            };
            pnlSpecs.Controls.Add(lblSpecsHeader);

            // العمود الأيمن (حافة 900)
            txtPlateNumber = _AddTextInput(pnlSpecs, "رقم اللوحة *:", 900, 45, true);
            txtChassisNumber = _AddTextInput(pnlSpecs, "رقم الشاصيه (VIN) *:", 900, 90, true);
            txtMake = _AddTextInput(pnlSpecs, "الشركة الصانعة *:", 900, 135, false);
            txtModel = _AddTextInput(pnlSpecs, "الطراز (الموديل) *:", 900, 180, false);

            // العمود الأيسر (حافة 470)
            numYear = _AddNumericInput(pnlSpecs, "سنة الصنع *:", 470, 45, 1970, DateTime.Now.Year + 1, DateTime.Now.Year);
            txtColor = _AddTextInput(pnlSpecs, "اللون *:", 470, 90, false);

            cmbFuelType = _AddComboInput(pnlSpecs, "نوع الوقود *:", 470, 135, new object[]
            {
                "بنزين",
                "ديزل (مازوت)",
                "هجين (هايبرد)",
                "كهربائي",
                "غاز (LPG)"
            });
            cmbFuelType.SelectedIndexChanged += CmbFuelType_SelectedIndexChanged;

            cmbLicenseClass = _AddComboInput(pnlSpecs, "فئة الرخصة المطلوبة *:", 470, 180, null);

            Panel pnlSpacer2 = new Panel { Dock = DockStyle.Top, Height = 10, BackColor = Color.Transparent };

            // ==========================================
            // 3. بطاقة المواصفات الفنية والميكانيكية والهيكلية
            // ==========================================
            Panel pnlTech = new Panel
            {
                Dock = DockStyle.Top,
                Height = 382,
                Width = 920,
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                RightToLeft = RightToLeft.Yes
            };

            Label lblTechHeader = new Label
            {
                Text = "3. المواصفات الميكانيكية والمحرك والهيكل",
                Font = new Font("Segoe UI", 10.5F, FontStyle.Bold),
                ForeColor = _clrDeepGold,
                Location = new Point(520, 10),
                Size = new Size(380, 24),
                TextAlign = ContentAlignment.MiddleRight,
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                RightToLeft = RightToLeft.Yes
            };
            pnlTech.Controls.Add(lblTechHeader);

            // العمود الأيمن (المواصفات الهيكلية + القير والدفع)
            cmbBodyType = _AddComboInput(pnlTech, "نوع الهيكل *:", 900, 46, new object[]
            {
                "سيدان",
                "دفع رباعي (SUV)",
                "هاتشباك",
                "كوبيه",
                "بيك أب",
                "فان / ميني باص",
                "شاحنة",
                "باص (حافلة)",
                "دراجة نارية"
            });

            numDoors = _AddNumericInput(pnlTech, "عدد الأبواب *:", 900, 102, 0, 6, 4);
            numSeats = _AddNumericInput(pnlTech, "عدد المقاعد *:", 900, 147, 1, 65, 5);

            cmbTransmission = _AddComboInput(pnlTech, "ناقل الحركة *:", 900, 192, new object[]
            {
                "أوتوماتيك",
                "عادي (يدوي)",
                "متغير باستمرار (CVT)",
                "قابض مزدوج (DCT)"
            });

            cmbDriveType = _AddComboInput(pnlTech, "نظام الدفع *:", 900, 237, new object[]
            {
                "دفع أمامي (FWD)",
                "دفع خلفي (RWD)",
                "دفع كلي (AWD)",
                "دفع رباعي (4WD)"
            });

            numCurbWeight = _AddNumericInput(pnlTech, "الوزن الصافي (كغ) *:", 900, 282, 100, 35000, 1350);

            // العمود الأيسر (مواصفات المحرك والأداء والوقود)
            numEngineCC = _AddNumericInput(pnlTech, "سعة المحرك (سم³) *:", 470, 46, 0, 12000, 1600);
            numEngineCC.Increment = 100;

            lblEngineLimitHint = new Label
            {
                Text = "الحد المصنعي / القانوني: تسجيل قياسي",
                Font = new Font("Segoe UI", 8F, FontStyle.Italic),
                ForeColor = Color.FromArgb(115, 110, 102),
                Location = new Point(40, 76),
                Size = new Size(430, 20),
                TextAlign = ContentAlignment.MiddleRight,
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                RightToLeft = RightToLeft.Yes
            };
            pnlTech.Controls.Add(lblEngineLimitHint);

            numCylinders = _AddNumericInput(pnlTech, "عدد الأسطوانات *:", 470, 102, 0, 16, 4);
            numHorsepower = _AddNumericInput(pnlTech, "القدرة (حصان HP) *:", 470, 147, 10, 1500, 120);
            numTorque = _AddNumericInput(pnlTech, "العزم (نيوتن.م Nm) *:", 470, 192, 15, 2500, 160);
            numFuelTank = _AddNumericInput(pnlTech, "سعة خزان الوقود (لتر) *:", 470, 237, 0, 600, 55);

            // الحالة وأزرار الحفظ
            chkIsActive = new CheckBox
            {
                Text = "تسجيل المركبة فعّال (نشط)",
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                ForeColor = _clrDarkNavy,
                Location = new Point(620, 330),
                Size = new Size(280, 26),
                Checked = true,
                CheckAlign = ContentAlignment.MiddleRight,
                TextAlign = ContentAlignment.MiddleRight,
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                RightToLeft = RightToLeft.Yes
            };
            pnlTech.Controls.Add(chkIsActive);

            btnSave = new Button
            {
                Text = _mode == enMode.AddNew ? "حفظ المركبة" : "تحديث البيانات",
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                BackColor = _clrDarkNavy,
                ForeColor = _clrChampagneGold,
                FlatStyle = FlatStyle.Flat,
                Location = new Point(80, 326),
                Size = new Size(145, 36),
                Cursor = Cursors.Hand,
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                RightToLeft = RightToLeft.Yes
            };
            btnSave.FlatAppearance.BorderColor = _clrChampagneGold;
            btnSave.FlatAppearance.BorderSize = 1;
            btnSave.Click += BtnSave_Click;
            pnlTech.Controls.Add(btnSave);

            btnReset = new Button
            {
                Text = "تفريغ الحقول",
                Font = new Font("Segoe UI", 9.5F),
                BackColor = Color.White,
                ForeColor = _clrDarkNavy,
                FlatStyle = FlatStyle.Flat,
                Location = new Point(235, 326),
                Size = new Size(120, 36),
                Cursor = Cursors.Hand,
                Visible = (_mode == enMode.AddNew),
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                RightToLeft = RightToLeft.Yes
            };
            btnReset.FlatAppearance.BorderColor = Color.FromArgb(165, 160, 150);
            btnReset.FlatAppearance.BorderSize = 1;
            btnReset.Click += (s, e) => _ResetDefaultValues();
            pnlTech.Controls.Add(btnReset);

            // الترتيب العكسي للإضافة مع DockStyle.Top
            this.Controls.Add(pnlTech);
            this.Controls.Add(pnlSpacer2);
            this.Controls.Add(pnlSpecs);
            this.Controls.Add(pnlSpacer1);
            this.Controls.Add(pnlOwner);
            this.Controls.Add(pnlHeader);
        }

        // ==========================================
        // دوال التحويل (عرض عربي <-> تخزين إنكليزي)
        // ==========================================
        private string _FuelTypeToEnglish(string ar)
        {
            switch (ar)
            {
                case "بنزين": return "Gasoline";
                case "ديزل (مازوت)": return "Diesel";
                case "هجين (هايبرد)": return "Hybrid";
                case "كهربائي": return "Electric";
                case "غاز (LPG)": return "LPG / Gas";
                default: return ar;
            }
        }

        private string _FuelTypeToArabic(string en)
        {
            if (string.IsNullOrEmpty(en)) return "بنزين";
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

        private string _BodyTypeToEnglish(string ar)
        {
            switch (ar)
            {
                case "سيدان": return "Sedan";
                case "دفع رباعي (SUV)": return "SUV";
                case "هاتشباك": return "Hatchback";
                case "كوبيه": return "Coupe";
                case "بيك أب": return "Pickup";
                case "فان / ميني باص": return "Van / Minibus";
                case "شاحنة": return "Truck";
                case "باص (حافلة)": return "Bus";
                case "دراجة نارية": return "Motorcycle";
                default: return ar;
            }
        }

        private string _BodyTypeToArabic(string en)
        {
            if (string.IsNullOrEmpty(en)) return "سيدان";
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

        private string _TransmissionToEnglish(string ar)
        {
            switch (ar)
            {
                case "أوتوماتيك": return "Automatic";
                case "عادي (يدوي)": return "Manual";
                case "متغير باستمرار (CVT)": return "CVT";
                case "قابض مزدوج (DCT)": return "Dual-Clutch (DCT)";
                default: return ar;
            }
        }

        private string _TransmissionToArabic(string en)
        {
            if (string.IsNullOrEmpty(en)) return "أوتوماتيك";
            switch (en.Trim())
            {
                case "Automatic": return "أوتوماتيك";
                case "Manual": return "عادي (يدوي)";
                case "CVT": return "متغير باستمرار (CVT)";
                case "Dual-Clutch (DCT)": return "قابض مزدوج (DCT)";
                default: return en;
            }
        }

        private string _DriveTypeToEnglish(string ar)
        {
            switch (ar)
            {
                case "دفع أمامي (FWD)": return "FWD";
                case "دفع خلفي (RWD)": return "RWD";
                case "دفع كلي (AWD)": return "AWD";
                case "دفع رباعي (4WD)": return "4WD";
                default: return ar;
            }
        }

        private string _DriveTypeToArabic(string en)
        {
            if (string.IsNullOrEmpty(en)) return "دفع أمامي (FWD)";
            switch (en.Trim())
            {
                case "FWD": return "دفع أمامي (FWD)";
                case "RWD": return "دفع خلفي (RWD)";
                case "AWD": return "دفع كلي (AWD)";
                case "4WD": return "دفع رباعي (4WD)";
                default: return en;
            }
        }

        private void CmbFuelType_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbFuelType.SelectedItem == null) return;
            string fuelEn = _FuelTypeToEnglish(cmbFuelType.SelectedItem.ToString());
            bool isElectric = fuelEn.Equals("Electric", StringComparison.OrdinalIgnoreCase);

            if (isElectric)
            {
                numEngineCC.Value = 0;
                numCylinders.Value = 0;
                numFuelTank.Value = 0;
                numEngineCC.Enabled = false;
                numCylinders.Enabled = false;
                numFuelTank.Enabled = false;
            }
            else
            {
                numEngineCC.Enabled = true;
                numCylinders.Enabled = true;
                numFuelTank.Enabled = true;
                if (numEngineCC.Value == 0) numEngineCC.Value = 1600;
                if (numCylinders.Value == 0) numCylinders.Value = 4;
                if (numFuelTank.Value == 0) numFuelTank.Value = 55;
            }
        }

        private TextBox _AddTextInput(Panel parent, string labelText, int rightEdge, int y, bool isLtr)
        {
            Label lbl = new Label
            {
                Text = labelText,
                Font = new Font("Segoe UI", 9.5F),
                ForeColor = _clrDarkNavy,
                Location = new Point(rightEdge - 165, y + 1),
                Size = new Size(165, 25),
                TextAlign = ContentAlignment.MiddleRight,
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                RightToLeft = RightToLeft.Yes
            };
            TextBox txt = new TextBox
            {
                Font = new Font("Segoe UI", 10F),
                Location = new Point(rightEdge - 165 - 10 - 215, y),
                Size = new Size(215, 27),
                RightToLeft = isLtr ? RightToLeft.No : RightToLeft.Yes,
                TextAlign = isLtr ? HorizontalAlignment.Left : HorizontalAlignment.Right,
                Anchor = AnchorStyles.Top | AnchorStyles.Right
            };
            parent.Controls.Add(lbl);
            parent.Controls.Add(txt);
            return txt;
        }

        private NumericUpDown _AddNumericInput(Panel parent, string labelText, int rightEdge, int y, decimal min, decimal max, decimal defaultVal)
        {
            Label lbl = new Label
            {
                Text = labelText,
                Font = new Font("Segoe UI", 9.5F),
                ForeColor = _clrDarkNavy,
                Location = new Point(rightEdge - 165, y + 1),
                Size = new Size(165, 25),
                TextAlign = ContentAlignment.MiddleRight,
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                RightToLeft = RightToLeft.Yes
            };
            NumericUpDown num = new NumericUpDown
            {
                Font = new Font("Segoe UI", 10F),
                Location = new Point(rightEdge - 165 - 10 - 215, y),
                Size = new Size(215, 27),
                Minimum = min,
                Maximum = max,
                Value = defaultVal,
                RightToLeft = RightToLeft.No,
                TextAlign = HorizontalAlignment.Center,
                Anchor = AnchorStyles.Top | AnchorStyles.Right
            };
            parent.Controls.Add(lbl);
            parent.Controls.Add(num);
            return num;
        }

        private ComboBox _AddComboInput(Panel parent, string labelText, int rightEdge, int y, object[] items)
        {
            Label lbl = new Label
            {
                Text = labelText,
                Font = new Font("Segoe UI", 9.5F),
                ForeColor = _clrDarkNavy,
                Location = new Point(rightEdge - 165, y + 1),
                Size = new Size(165, 25),
                TextAlign = ContentAlignment.MiddleRight,
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                RightToLeft = RightToLeft.Yes
            };
            ComboBox cmb = new ComboBox
            {
                Font = new Font("Segoe UI", 10F),
                Location = new Point(rightEdge - 165 - 10 - 215, y),
                Size = new Size(215, 28),
                DropDownStyle = ComboBoxStyle.DropDownList,
                RightToLeft = RightToLeft.Yes,
                Anchor = AnchorStyles.Top | AnchorStyles.Right
            };
            if (items != null)
            {
                cmb.Items.AddRange(items);
                if (cmb.Items.Count > 0) cmb.SelectedIndex = 0;
            }
            parent.Controls.Add(lbl);
            parent.Controls.Add(cmb);
            return cmb;
        }

        private Label _AddInfoField(Panel parent, string title, string initialVal, int titleX, int y, int titleWidth, int valWidth, RightToLeft valRtl)
        {
            Label lblT = new Label
            {
                Text = title,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                ForeColor = Color.FromArgb(100, 100, 100),
                Location = new Point(titleX, y),
                Size = new Size(titleWidth, 24),
                TextAlign = ContentAlignment.MiddleRight,
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                RightToLeft = RightToLeft.Yes
            };
            Label lblV = new Label
            {
                Text = initialVal,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                ForeColor = _clrDarkNavy,
                Location = new Point(titleX - valWidth - 5, y),
                Size = new Size(valWidth, 24),
                TextAlign = ContentAlignment.MiddleRight,
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                RightToLeft = valRtl
            };
            parent.Controls.Add(lblT);
            parent.Controls.Add(lblV);
            return lblV;
        }

        private void _LoadLicenseClasses()
        {
            DataTable dtClasses = clsLicenseClass.GetAllLicenseClasses();
            cmbLicenseClass.DataSource = dtClasses;
            cmbLicenseClass.DisplayMember = "ClassName";
            cmbLicenseClass.ValueMember = "LicenseClassID";
        }

        private void _ResetDefaultValues()
        {
            _vehicle = new clsVehicle();
            _selectedOwner = null;
            txtOwnerSearch.Clear();
            lblOwnerNameVal.Text = "غير محدد";
            lblOwnerNationalNoVal.Text = "---";
            lblOwnerPhoneVal.Text = "---";

            txtPlateNumber.Clear();
            txtChassisNumber.Clear();
            txtMake.Clear();
            txtModel.Clear();
            numYear.Value = DateTime.Now.Year;
            txtColor.Clear();
            cmbFuelType.SelectedIndex = 0;
            if (cmbLicenseClass.Items.Count > 2)
                cmbLicenseClass.SelectedIndex = 2;

            cmbBodyType.SelectedIndex = 0;
            numDoors.Value = 4;
            numSeats.Value = 5;
            numEngineCC.Value = 1600;
            numCylinders.Value = 4;
            numHorsepower.Value = 120;
            numTorque.Value = 160;
            cmbTransmission.SelectedIndex = 0;
            cmbDriveType.SelectedIndex = 0;
            numFuelTank.Value = 55;
            numCurbWeight.Value = 1350;

            chkIsActive.Checked = true;
        }

        private void _LoadVehicleData()
        {
            _vehicle = clsVehicle.Find(_vehicleID);
            if (_vehicle == null)
            {
                MessageBox.Show("لم يتم العثور على سجل المركبة.", "غير موجود", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            _selectedOwner = _vehicle.OwnerInfo;
            if (_selectedOwner != null)
            {
                txtOwnerSearch.Text = _selectedOwner.NationalNo;
                lblOwnerNameVal.Text = _GetFullName(_selectedOwner);
                lblOwnerNationalNoVal.Text = _selectedOwner.NationalNo;
                lblOwnerPhoneVal.Text = _selectedOwner.Phone;
            }

            txtOwnerSearch.Enabled = false;
            btnFindOwner.Enabled = false;

            txtPlateNumber.Text = _vehicle.PlateNumber;
            txtChassisNumber.Text = _vehicle.ChassisNumber;
            txtMake.Text = _vehicle.Make;
            txtModel.Text = _vehicle.Model;
            numYear.Value = _vehicle.ManufactureYear;
            txtColor.Text = _vehicle.Color;
            cmbFuelType.SelectedItem = _FuelTypeToArabic(_vehicle.FuelType);
            cmbLicenseClass.SelectedValue = _vehicle.RequiredLicenseClassID;
            chkIsActive.Checked = _vehicle.IsActive;

            // تعبئة المواصفات الهيكلية والميكانيكية (مع تحويل القيم الإنكليزية للعرض بالعربي)
            cmbBodyType.SelectedItem = _BodyTypeToArabic(_vehicle.BodyType);
            numDoors.Value = _vehicle.NumberOfDoors;
            numSeats.Value = _vehicle.SeatingCapacity;
            numEngineCC.Value = _vehicle.EngineCapacityCC;
            numCylinders.Value = _vehicle.CylindersCount;
            numHorsepower.Value = _vehicle.HorsepowerHP;
            numTorque.Value = _vehicle.TorqueNm;
            cmbTransmission.SelectedItem = _TransmissionToArabic(_vehicle.TransmissionType);
            cmbDriveType.SelectedItem = _DriveTypeToArabic(_vehicle.DriveType);
            numFuelTank.Value = _vehicle.FuelTankCapacityLiters;
            numCurbWeight.Value = _vehicle.CurbWeightKg;

            // قفل المواصفات الهيكلية الثابتة في وضع التعديل
            cmbBodyType.Enabled = false;
            numDoors.Enabled = false;
            numSeats.Enabled = false;

            // إظهار الحدود القانونية المسموحة لسعة المحرك
            if (_vehicle.OriginalEngineCC > 0)
            {
                int minCC = (int)Math.Floor(_vehicle.OriginalEngineCC * 0.80);
                int maxCC = (int)Math.Ceiling(_vehicle.OriginalEngineCC * 1.25);
                lblEngineLimitHint.Text = $"حد التعديل القانوني: {minCC} — {maxCC} سم³ (الأصلي: {_vehicle.OriginalEngineCC} سم³)";
                lblEngineLimitHint.ForeColor = _clrDeepGold;
            }
        }

        private string _GetFullName(clsPerson p)
        {
            return $"{p.FirstName} {p.SecondName} {(string.IsNullOrWhiteSpace(p.ThirdName) ? "" : p.ThirdName + " ")}{p.LastName}".Trim();
        }

        private void BtnFindOwner_Click(object sender, EventArgs e)
        {
            string query = txtOwnerSearch.Text.Trim();
            if (string.IsNullOrEmpty(query))
            {
                MessageBox.Show("يرجى إدخال الرقم الوطني أو رقم الشخص للمالك.", "بيانات مطلوبة", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            clsPerson person = clsPerson.Find(query);
            if (person == null && int.TryParse(query, out int personID))
                person = clsPerson.Find(personID);

            if (person == null)
            {
                _selectedOwner = null;
                lblOwnerNameVal.Text = "غير موجود";
                lblOwnerNationalNoVal.Text = "---";
                lblOwnerPhoneVal.Text = "---";
                MessageBox.Show("لم يتم العثور على شخص مطابق للمعرّف المدخل.", "المالك غير موجود", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            _selectedOwner = person;
            lblOwnerNameVal.Text = _GetFullName(person);
            lblOwnerNationalNoVal.Text = person.NationalNo;
            lblOwnerPhoneVal.Text = person.Phone;
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            if (_selectedOwner == null)
            {
                MessageBox.Show("يرجى تحديد مالك صالح للمركبة أولاً.", "خطأ في التحقق", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtOwnerSearch.Focus();
                return;
            }

            string plate = txtPlateNumber.Text.Trim().ToUpper();
            string chassis = txtChassisNumber.Text.Trim().ToUpper();
            string make = txtMake.Text.Trim();
            string model = txtModel.Text.Trim();
            string color = txtColor.Text.Trim();

            if (string.IsNullOrEmpty(plate) || string.IsNullOrEmpty(chassis) ||
                string.IsNullOrEmpty(make) || string.IsNullOrEmpty(model) || string.IsNullOrEmpty(color))
            {
                MessageBox.Show("يرجى تعبئة جميع الحقول المطلوبة المميزة بعلامة (*).", "خطأ في التحقق", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int excludeID = _mode == enMode.Update ? _vehicle.VehicleID : -1;

            if (clsVehicle.IsPlateNumberExist(plate, excludeID))
            {
                MessageBox.Show("رقم اللوحة هذا مسجل مسبقاً لمركبة أخرى.", "لوحة مكررة", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtPlateNumber.Focus();
                return;
            }

            if (clsVehicle.IsChassisNumberExist(chassis, excludeID))
            {
                MessageBox.Show("رقم الشاصيه (VIN) هذا موجود مسبقاً في النظام.", "شاصيه مكرر", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtChassisNumber.Focus();
                return;
            }

            // تعبئة البيانات الأساسية (تخزين القيم المنسدلة بالإنكليزي في قاعدة البيانات)
            _vehicle.PlateNumber = plate;
            _vehicle.ChassisNumber = chassis;
            _vehicle.Make = make;
            _vehicle.Model = model;
            _vehicle.ManufactureYear = (int)numYear.Value;
            _vehicle.Color = color;
            _vehicle.FuelType = _FuelTypeToEnglish(cmbFuelType.SelectedItem.ToString());
            _vehicle.RequiredLicenseClassID = Convert.ToInt32(cmbLicenseClass.SelectedValue);
            _vehicle.CurrentOwnerPersonID = _selectedOwner.PersonID;
            _vehicle.IsActive = chkIsActive.Checked;

            // تعبئة المواصفات الفنية والهيكلية
            _vehicle.BodyType = _BodyTypeToEnglish(cmbBodyType.SelectedItem.ToString());
            _vehicle.NumberOfDoors = (int)numDoors.Value;
            _vehicle.SeatingCapacity = (int)numSeats.Value;
            _vehicle.EngineCapacityCC = (int)numEngineCC.Value;
            _vehicle.CylindersCount = (int)numCylinders.Value;
            _vehicle.HorsepowerHP = (int)numHorsepower.Value;
            _vehicle.TorqueNm = (int)numTorque.Value;
            _vehicle.TransmissionType = _TransmissionToEnglish(cmbTransmission.SelectedItem.ToString());
            _vehicle.DriveType = _DriveTypeToEnglish(cmbDriveType.SelectedItem.ToString());
            _vehicle.FuelTankCapacityLiters = (int)numFuelTank.Value;
            _vehicle.CurbWeightKg = (int)numCurbWeight.Value;

            // فحص القيود الهندسية والقانونية قبل الحفظ في وضع التعديل
            if (_mode == enMode.Update)
            {
                if (!_vehicle.ValidateModificationLimits(out string limitError))
                {
                    MessageBox.Show(limitError, "تم منع تعديل غير قانوني للمركبة", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    return;
                }
            }

            if (_mode == enMode.AddNew)
            {
                _vehicle.RegistrationDate = DateTime.Now;
                _vehicle.CreatedByUserID = clsGlobal.CurrentUser != null ? clsGlobal.CurrentUser.UserID : 1;
            }

            if (_vehicle.Save())
            {
                _mode = enMode.Update;
                _vehicleID = _vehicle.VehicleID;
                lblFormTitle.Text = $"تعديل بيانات المركبة (المعرّف: {_vehicleID})";
                btnSave.Text = "تحديث البيانات";
                txtOwnerSearch.Enabled = false;
                btnFindOwner.Enabled = false;
                cmbBodyType.Enabled = false;
                numDoors.Enabled = false;
                numSeats.Enabled = false;
                btnReset.Visible = false;

                if (_vehicle.OriginalEngineCC > 0)
                {
                    int minCC = (int)Math.Floor(_vehicle.OriginalEngineCC * 0.80);
                    int maxCC = (int)Math.Ceiling(_vehicle.OriginalEngineCC * 1.25);
                    lblEngineLimitHint.Text = $"حد التعديل القانوني: {minCC} — {maxCC} سم³ (الأصلي: {_vehicle.OriginalEngineCC} سم³)";
                    lblEngineLimitHint.ForeColor = _clrDeepGold;
                }

                MessageBox.Show($"تم حفظ بيانات المركبة بنجاح!\nرقم المركبة: {_vehicle.VehicleID}", "تم الحفظ", MessageBoxButtons.OK, MessageBoxIcon.Information);
                _onSavedCallback?.Invoke();
            }
            else
            {
                MessageBox.Show("فشل حفظ سجل المركبة في قاعدة البيانات.", "خطأ في قاعدة البيانات", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}