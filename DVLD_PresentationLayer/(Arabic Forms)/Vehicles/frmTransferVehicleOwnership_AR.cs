using DVLD_BussnessLayer;
using DVLD_PresentationLayer.GlobalClasses;
using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace DVLD_PresentationLayer._Arabic_Forms_.Vehicles
{
    public partial class frmTransferVehicleOwnership_AR : Form
    {
        private clsVehicle _selectedVehicle;
        private clsPerson _buyerPerson;

        private readonly Color _clrDarkNavy = Color.FromArgb(20, 30, 46);
        private readonly Color _clrChampagneGold = Color.FromArgb(212, 180, 120);
        private readonly Color _clrDeepGold = Color.FromArgb(148, 118, 62);
        private readonly Color _clrIvoryBg = Color.FromArgb(245, 244, 240);

        // عناصر البحث عن المركبة
        private TextBox txtPlateSearch;
        private Button btnFindVehicle;
        private Label lblVehicleVal;
        private Label lblCurrentOwnerVal;
        private Label lblRequiredClassVal;

        // عناصر البحث عن المشتري
        private TextBox txtBuyerSearch;
        private Button btnFindBuyer;
        private Label lblBuyerNameVal;
        private Label lblBuyerNationalVal;
        private Label lblBuyerLicenseVal;

        // القواعد القانونية الخمس
        private Label lblRule1;
        private Label lblRule2;
        private Label lblRule3;
        private Label lblRule4;
        private Label lblRule5;

        // تنفيذ النقل
        private NumericUpDown numSalePrice;
        private TextBox txtNotes;
        private Button btnTransfer;

        // جدول سجل الملكية للمركبة
        private DataGridView dgvHistory;

        public frmTransferVehicleOwnership_AR()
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

            // عنوان الشاشة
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
                Text = "نقل ملكية مركبة والتحقق القانوني",
                Font = new Font("Segoe UI", 14.5F, FontStyle.Bold),
                ForeColor = _clrDarkNavy,
                Location = new Point(460, 4),
                Size = new Size(448, 30),
                TextAlign = ContentAlignment.MiddleLeft,
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                RightToLeft = RightToLeft.Yes
            };
            pnlTitle.Controls.Add(lblTitle);

            // البطاقة العلوية: اختيار المركبة والمشتري
            Panel pnlTop = new Panel
            {
                Dock = DockStyle.Top,
                Height = 186,
                Width = 920,
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                RightToLeft = RightToLeft.Yes
            };

            // اليمين: المركبة
            Label lblVehHdr = new Label
            {
                Text = "1. بيانات المركبة والبائع الحالي",
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                ForeColor = _clrDeepGold,
                Location = new Point(474, 10),
                Size = new Size(432, 22),
                TextAlign = ContentAlignment.MiddleLeft,
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                RightToLeft = RightToLeft.Yes
            };
            Label lblPlate = new Label
            {
                Text = "رقم اللوحة:",
                Font = new Font("Segoe UI", 9.5F),
                Location = new Point(816, 40),
                Size = new Size(90, 24),
                TextAlign = ContentAlignment.MiddleLeft,
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                RightToLeft = RightToLeft.Yes
            };
            txtPlateSearch = new TextBox
            {
                Font = new Font("Segoe UI", 9.5F),
                Location = new Point(590, 39),
                Size = new Size(220, 26),
                RightToLeft = RightToLeft.No,
                TextAlign = HorizontalAlignment.Left,
                Anchor = AnchorStyles.Top | AnchorStyles.Right
            };
            btnFindVehicle = _CreateNavyButton("بحث", 482, 38, 98, BtnFindVehicle_Click);

            lblVehicleVal = _CreateInfoLabel("المركبة: غير محددة", 482, 78, 424);
            lblCurrentOwnerVal = _CreateInfoLabel("المالك الحالي: ---", 482, 108, 424);
            lblRequiredClassVal = _CreateInfoLabel("فئة الرخصة المطلوبة: ---", 482, 138, 424);

            // خط فاصل عمودي
            Panel pnlDiv1 = new Panel
            {
                Location = new Point(460, 12),
                Size = new Size(1, 162),
                BackColor = Color.LightGray,
                Anchor = AnchorStyles.Top | AnchorStyles.Right
            };

            // اليسار: المشتري الجديد
            Label lblBuyHdr = new Label
            {
                Text = "2. بيانات المشتري (المالك الجديد)",
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                ForeColor = _clrDeepGold,
                Location = new Point(16, 10),
                Size = new Size(430, 22),
                TextAlign = ContentAlignment.MiddleLeft,
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                RightToLeft = RightToLeft.Yes
            };
            Label lblBuyerSearch = new Label
            {
                Text = "الرقم الوطني / المعرّف:",
                Font = new Font("Segoe UI", 9F),
                Location = new Point(304, 40),
                Size = new Size(142, 24),
                TextAlign = ContentAlignment.MiddleLeft,
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                RightToLeft = RightToLeft.Yes
            };
            txtBuyerSearch = new TextBox
            {
                Font = new Font("Segoe UI", 9.5F),
                Location = new Point(122, 39),
                Size = new Size(176, 26),
                RightToLeft = RightToLeft.No,
                TextAlign = HorizontalAlignment.Left,
                Anchor = AnchorStyles.Top | AnchorStyles.Right
            };
            btnFindBuyer = _CreateNavyButton("بحث", 20, 38, 94, BtnFindBuyer_Click);

            lblBuyerNameVal = _CreateInfoLabel("اسم المشتري: غير محدد", 20, 78, 426);
            lblBuyerNationalVal = _CreateInfoLabel("الرقم الوطني: ---", 20, 108, 426);
            lblBuyerLicenseVal = _CreateInfoLabel("حالة رخصة القيادة: ---", 20, 138, 426);

            pnlTop.Controls.AddRange(new Control[]
            {
                lblVehHdr, lblPlate, txtPlateSearch, btnFindVehicle,
                lblVehicleVal, lblCurrentOwnerVal, lblRequiredClassVal,
                pnlDiv1,
                lblBuyHdr, lblBuyerSearch, txtBuyerSearch, btnFindBuyer,
                lblBuyerNameVal, lblBuyerNationalVal, lblBuyerLicenseVal
            });

            Panel pnlSpacer1 = new Panel { Dock = DockStyle.Top, Height = 8, BackColor = Color.Transparent };

            // البطاقة الوسطى: القواعد الخمس + تنفيذ النقل
            Panel pnlMid = new Panel
            {
                Dock = DockStyle.Top,
                Height = 192,
                Width = 920,
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                RightToLeft = RightToLeft.Yes
            };

            Label lblRulesHdr = new Label
            {
                Text = "3. فحص الشروط القانونية الخمسة قبل النقل",
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                ForeColor = _clrDeepGold,
                Location = new Point(474, 10),
                Size = new Size(432, 22),
                TextAlign = ContentAlignment.MiddleLeft,
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                RightToLeft = RightToLeft.Yes
            };

            lblRule1 = _CreateRuleLabel("الشرط 1: المشتري ليس هو المالك الحالي للمركبة", 474, 40);
            lblRule2 = _CreateRuleLabel("الشرط 2: المركبة فعّالة وغير محجوزة حالياً", 474, 68);
            lblRule3 = _CreateRuleLabel("الشرط 3: لا توجد مخالفات مرورية غير مدفوعة", 474, 96);
            lblRule4 = _CreateRuleLabel("الشرط 4: وجود فحص فني دوري ساري المفعول", 474, 124);
            lblRule5 = _CreateRuleLabel("الشرط 5: امتلاك المشتري رخصة قيادة فعّالة لنفس الفئة", 474, 152);

            Panel pnlDiv2 = new Panel
            {
                Location = new Point(460, 12),
                Size = new Size(1, 168),
                BackColor = Color.LightGray,
                Anchor = AnchorStyles.Top | AnchorStyles.Right
            };

            Label lblExecHdr = new Label
            {
                Text = "4. تفاصيل عقد البيع وتأكيد النقل",
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                ForeColor = _clrDeepGold,
                Location = new Point(16, 10),
                Size = new Size(430, 22),
                TextAlign = ContentAlignment.MiddleLeft,
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                RightToLeft = RightToLeft.Yes
            };

            Label lblPrice = new Label
            {
                Text = "قيمة البيع ($):",
                Font = new Font("Segoe UI", 9.5F),
                Location = new Point(330, 44),
                Size = new Size(116, 24),
                TextAlign = ContentAlignment.MiddleLeft,
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                RightToLeft = RightToLeft.Yes
            };
            numSalePrice = new NumericUpDown
            {
                Font = new Font("Segoe UI", 9.5F),
                Location = new Point(140, 42),
                Size = new Size(184, 26),
                DecimalPlaces = 2,
                Minimum = 0,
                Maximum = 5000000,
                Value = 0,
                RightToLeft = RightToLeft.No,
                TextAlign = HorizontalAlignment.Center,
                Anchor = AnchorStyles.Top | AnchorStyles.Right
            };

            Label lblNotes = new Label
            {
                Text = "ملاحظات العقد:",
                Font = new Font("Segoe UI", 9.5F),
                Location = new Point(330, 84),
                Size = new Size(116, 24),
                TextAlign = ContentAlignment.MiddleLeft,
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                RightToLeft = RightToLeft.Yes
            };
            txtNotes = new TextBox
            {
                Font = new Font("Segoe UI", 9.5F),
                Location = new Point(20, 82),
                Size = new Size(304, 26),
                RightToLeft = RightToLeft.Yes,
                TextAlign = HorizontalAlignment.Right,
                Anchor = AnchorStyles.Top | AnchorStyles.Right
            };

            btnTransfer = _CreateNavyButton("تنفيذ نقل الملكية", 20, 128, 426, BtnTransfer_Click);
            btnTransfer.Height = 38;
            btnTransfer.Enabled = false;

            pnlMid.Controls.AddRange(new Control[]
            {
                lblRulesHdr, lblRule1, lblRule2, lblRule3, lblRule4, lblRule5,
                pnlDiv2,
                lblExecHdr, lblPrice, numSalePrice, lblNotes, txtNotes, btnTransfer
            });

            // عنوان جدول سجل الملكيات
            Panel pnlHistBar = new Panel
            {
                Dock = DockStyle.Top,
                Height = 34,
                Width = 920,
                BackColor = Color.Transparent,
                RightToLeft = RightToLeft.Yes
            };
            Label lblHistTitle = new Label
            {
                Text = "سجل الملكية السابق للمركبة المحددة",
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                ForeColor = _clrDarkNavy,
                Location = new Point(560, 8),
                Size = new Size(348, 22),
                TextAlign = ContentAlignment.MiddleLeft,
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                RightToLeft = RightToLeft.Yes
            };
            pnlHistBar.Controls.Add(lblHistTitle);

            dgvHistory = _CreateStyledGrid();

            this.Controls.Add(dgvHistory);
            this.Controls.Add(pnlHistBar);
            this.Controls.Add(pnlMid);
            this.Controls.Add(pnlSpacer1);
            this.Controls.Add(pnlTop);
            this.Controls.Add(pnlTitle);
        }

        private Button _CreateNavyButton(string text, int x, int y, int width, EventHandler onClick)
        {
            Button btn = new Button
            {
                Text = text,
                Font = new Font("Segoe UI", 9.2F, FontStyle.Bold),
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

        private Label _CreateInfoLabel(string text, int x, int y, int width)
        {
            return new Label
            {
                Text = text,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                ForeColor = _clrDarkNavy,
                Location = new Point(x, y),
                Size = new Size(width, 22),
                TextAlign = ContentAlignment.MiddleLeft,
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                RightToLeft = RightToLeft.Yes
            };
        }

        private Label _CreateRuleLabel(string text, int x, int y)
        {
            return new Label
            {
                Text = $"[ — ]  {text}",
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                ForeColor = Color.DimGray,
                Location = new Point(x, y),
                Size = new Size(432, 24),
                TextAlign = ContentAlignment.MiddleLeft,
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                RightToLeft = RightToLeft.Yes
            };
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

        private string _GetClassName(int classID)
        {
            DataTable dt = clsLicenseClass.GetAllLicenseClasses();
            foreach (DataRow row in dt.Rows)
            {
                if (Convert.ToInt32(row["LicenseClassID"]) == classID)
                    return row["ClassName"].ToString();
            }
            return $"فئة رقم #{classID}";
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
                lblCurrentOwnerVal.Text = "المالك الحالي: ---";
                lblRequiredClassVal.Text = "فئة الرخصة المطلوبة: ---";
                dgvHistory.DataSource = null;
                MessageBox.Show("لم يتم العثور على المركبة.", "غير موجودة", MessageBoxButtons.OK, MessageBoxIcon.Error);
                _EvaluateRulesPreview();
                return;
            }

            clsPerson owner = _selectedVehicle.OwnerInfo;
            string ownerName = owner != null ? $"{owner.FirstName} {owner.LastName}" : "غير معروف";
            lblVehicleVal.Text = $"المركبة: {_selectedVehicle.PlateNumber} ({_selectedVehicle.Make} {_selectedVehicle.Model} - {_selectedVehicle.ManufactureYear})";
            lblCurrentOwnerVal.Text = $"المالك الحالي: {ownerName} (الرقم الوطني: {(owner != null ? owner.NationalNo : "---")})";
            lblRequiredClassVal.Text = $"فئة الرخصة المطلوبة: {_GetClassName(_selectedVehicle.RequiredLicenseClassID)}";

            _LoadVehicleHistory();
            _EvaluateRulesPreview();
        }

        private void BtnFindBuyer_Click(object sender, EventArgs e)
        {
            string query = txtBuyerSearch.Text.Trim();
            if (string.IsNullOrEmpty(query))
            {
                MessageBox.Show("يرجى إدخال الرقم الوطني أو معرّف الشخص للمشتري.", "بيانات مطلوبة", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            clsPerson person = clsPerson.Find(query);
            if (person == null && int.TryParse(query, out int personID))
                person = clsPerson.Find(personID);

            if (person == null)
            {
                _buyerPerson = null;
                lblBuyerNameVal.Text = "اسم المشتري: غير موجود";
                lblBuyerNationalVal.Text = "الرقم الوطني: ---";
                lblBuyerLicenseVal.Text = "حالة رخصة القيادة: ---";
                MessageBox.Show("لم يتم العثور على شخص مطابق للبيانات المدخلة.", "المشتري غير موجود", MessageBoxButtons.OK, MessageBoxIcon.Error);
                _EvaluateRulesPreview();
                return;
            }

            _buyerPerson = person;
            lblBuyerNameVal.Text = $"اسم المشتري: {person.FirstName} {person.SecondName} {person.LastName}".Trim();
            lblBuyerNationalVal.Text = $"الرقم الوطني: {person.NationalNo}";
            _EvaluateRulesPreview();
        }

        private void _SetRuleDisplay(Label lbl, bool passed, string ruleText)
        {
            lbl.Text = passed ? $"[ ✓ ]  {ruleText}" : $"[ ✗ ]  {ruleText}";
            lbl.ForeColor = passed ? Color.FromArgb(22, 101, 52) : Color.FromArgb(185, 28, 28);
        }

        private void _EvaluateRulesPreview()
        {
            if (_selectedVehicle == null || _buyerPerson == null)
            {
                btnTransfer.Enabled = false;
                lblBuyerLicenseVal.Text = "حالة رخصة القيادة: بانتظار تحديد المركبة والمشتري";
                return;
            }

            bool rule1 = (_buyerPerson.PersonID != _selectedVehicle.CurrentOwnerPersonID);
            bool rule2 = (_selectedVehicle.IsActive && !clsDetainedVehicle.IsVehicleDetained(_selectedVehicle.VehicleID));
            bool rule3 = !clsTrafficViolation.HasUnpaidViolations(_selectedVehicle.VehicleID);
            bool rule4 = clsTechnicalInspection.HasValidTechnicalInspection(_selectedVehicle.VehicleID);
            int activeLicenseID = clsLicense.GetActiveLicenseIDByPersonID(_buyerPerson.PersonID, _selectedVehicle.RequiredLicenseClassID);
            bool rule5 = (activeLicenseID != -1);

            _SetRuleDisplay(lblRule1, rule1, rule1 ? "المشتري ليس هو المالك الحالي" : "المشتري هو نفسه المالك الحالي (مرفوض)");
            _SetRuleDisplay(lblRule2, rule2, rule2 ? "المركبة فعّالة وغير محجوزة" : "المركبة موقوفة أو محجوزة حالياً (مرفوض)");
            _SetRuleDisplay(lblRule3, rule3, rule3 ? "لا توجد مخالفات مرورية غير مدفوعة" : "توجد مخالفات غير مدفوعة يجب تسديدها أولاً");
            _SetRuleDisplay(lblRule4, rule4, rule4 ? "الفحص الفني الدوري ساري المفعول" : "الفحص الفني منتهي أو غير موجود");
            _SetRuleDisplay(lblRule5, rule5, rule5 ? $"المشتري يملك رخصة فعّالة (#{activeLicenseID})" : "المشتري لا يملك رخصة فعّالة من الفئة المطلوبة");

            lblBuyerLicenseVal.Text = rule5
                ? $"حالة رخصة القيادة: فعّالة ومطابقة (#{activeLicenseID})"
                : "حالة رخصة القيادة: غير مؤهلة للفئة المطلوبة";
            lblBuyerLicenseVal.ForeColor = rule5 ? Color.FromArgb(22, 101, 52) : Color.FromArgb(185, 28, 28);

            btnTransfer.Enabled = (rule1 && rule2 && rule3 && rule4 && rule5);
        }

        private void BtnTransfer_Click(object sender, EventArgs e)
        {
            if (_selectedVehicle == null || _buyerPerson == null)
            {
                MessageBox.Show("يرجى تحديد المركبة والمشتري أولاً.", "بيانات مطلوبة", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string confirmMsg = $"هل تؤكد نقل ملكية المركبة [{_selectedVehicle.PlateNumber}]\nإلى المشتري [{_buyerPerson.FirstName} {_buyerPerson.LastName}]\nبقيمة بيع: ${numSalePrice.Value:N2}؟";
            if (MessageBox.Show(confirmMsg, "تأكيد نقل الملكية", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            int userID = clsGlobal.CurrentUser != null ? clsGlobal.CurrentUser.UserID : 1;
            if (clsVehicleOwnership.TransferOwnership(_selectedVehicle.VehicleID, _buyerPerson.PersonID, numSalePrice.Value, txtNotes.Text.Trim(), userID, out string validationMessage))
            {
                MessageBox.Show("تم نقل ملكية المركبة بنجاح وتحديث سجل الملكية!", "تمت العملية", MessageBoxButtons.OK, MessageBoxIcon.Information);
                _selectedVehicle = clsVehicle.Find(_selectedVehicle.VehicleID);
                lblCurrentOwnerVal.Text = $"المالك الحالي: {_buyerPerson.FirstName} {_buyerPerson.LastName} (الرقم الوطني: {_buyerPerson.NationalNo})";
                txtNotes.Clear();
                numSalePrice.Value = 0;
                _LoadVehicleHistory();
                _EvaluateRulesPreview();
            }
            else
            {
                MessageBox.Show(
                    string.IsNullOrWhiteSpace(validationMessage) ? "تم رفض نقل الملكية. يرجى مراجعة الشروط القانونية." : validationMessage,
                    "رفض نقل الملكية",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Stop);
            }
        }

        private void _LoadVehicleHistory()
        {
            if (_selectedVehicle == null) return;
            dgvHistory.DataSource = clsVehicleOwnership.GetOwnershipHistory(_selectedVehicle.VehicleID);
            _FormatHistoryColumns();
        }

        private void _FormatHistoryColumns()
        {
            foreach (DataGridViewColumn col in dgvHistory.Columns)
            {
                col.Width = 150;
                string key = col.Name.Replace(" ", "").Replace("_", "").ToLowerInvariant();
                switch (key)
                {
                    case "ownershipid": col.HeaderText = "رقم السجل"; col.Width = 90; break;
                    case "vehicleid": col.HeaderText = "رقم المركبة"; col.Width = 90; break;
                    case "platenumber": col.HeaderText = "رقم اللوحة"; break;
                    case "ownerfullname":
                    case "ownername": col.HeaderText = "اسم المالك"; col.Width = 210; break;
                    case "ownernationalno":
                    case "nationalno": col.HeaderText = "الرقم الوطني"; break;
                    case "ownershipstartdate":
                    case "startdate": col.HeaderText = "تاريخ بدء الملكية"; break;
                    case "ownershipenddate":
                    case "enddate": col.HeaderText = "تاريخ انتهاء الملكية"; break;
                    case "saleprice": col.HeaderText = "قيمة البيع ($)"; break;
                    case "iscurrentowner": col.HeaderText = "المالك الحالي"; col.Width = 105; break;
                    case "notes": col.HeaderText = "ملاحظات"; col.Width = 220; break;
                }
            }
        }
    }
}