using DVLD_BussnessLayer;
using DVLD_PresentationLayer.GlobalClasses;
using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace DVLD_PresentationLayer._Arabic_Forms_.Vehicles
{
    public partial class frmManageDetainedVehicles_AR : Form
    {
        private clsVehicle _vehicleToDetain;
        private int _selectedDetainID = -1;
        private DataTable _dtDetained;

        private readonly Color _clrDarkNavy = Color.FromArgb(20, 30, 46);
        private readonly Color _clrChampagneGold = Color.FromArgb(212, 180, 120);
        private readonly Color _clrDeepGold = Color.FromArgb(148, 118, 62);
        private readonly Color _clrIvoryBg = Color.FromArgb(245, 244, 240);

        // عناصر الحجز
        private TextBox txtDetainPlate;
        private Button btnFindForDetain;
        private Label lblDetainVehicleVal;
        private TextBox txtDetainReason;
        private TextBox txtDetainNotes;
        private NumericUpDown numDetainFees;
        private Button btnDetainVehicle;

        // عناصر فك الحجز
        private Label lblSelectedDetainVal;
        private Label lblReleaseHint;
        private Button btnReleaseVehicle;

        // الفلترة والجدول
        private ComboBox cmbFilter;
        private DataGridView dgvDetained;

        public frmManageDetainedVehicles_AR()
        {
            InitializeComponent();
            _BuildUI();
            _LoadDetainedVehicles();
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
                Text = "إدارة حجز وفك حجز المركبات",
                Font = new Font("Segoe UI", 14.5F, FontStyle.Bold),
                ForeColor = _clrDarkNavy,
                Location = new Point(540, 4),
                Size = new Size(370, 30),
                TextAlign = ContentAlignment.MiddleRight,
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                RightToLeft = RightToLeft.Yes
            };
            pnlTitle.Controls.Add(lblTitle);

            // بطاقة العمليات العلوية المقسمة
            Panel pnlTopCards = new Panel
            {
                Dock = DockStyle.Top,
                Height = 225,
                Width = 920,
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                RightToLeft = RightToLeft.Yes
            };

            // القسم الأيمن: حجز مركبة
            Label lblDetainHdr = new Label
            {
                Text = "1. حجز مركبة",
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                ForeColor = _clrDeepGold,
                Location = new Point(600, 10),
                Size = new Size(300, 22),
                TextAlign = ContentAlignment.MiddleRight,
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                RightToLeft = RightToLeft.Yes
            };
            pnlTopCards.Controls.Add(lblDetainHdr);

            Label lblPlate = new Label
            {
                Text = "رقم اللوحة:",
                Font = new Font("Segoe UI", 9.5F),
                Location = new Point(810, 39),
                Size = new Size(90, 24),
                TextAlign = ContentAlignment.MiddleRight,
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                RightToLeft = RightToLeft.Yes
            };
            txtDetainPlate = new TextBox
            {
                Font = new Font("Segoe UI", 9.5F),
                Location = new Point(585, 38),
                Size = new Size(218, 26),
                RightToLeft = RightToLeft.No,
                TextAlign = HorizontalAlignment.Left,
                Anchor = AnchorStyles.Top | AnchorStyles.Right
            };
            btnFindForDetain = _CreateNavyButton("بحث", 485, 37, 90, BtnFindForDetain_Click);

            lblDetainVehicleVal = new Label
            {
                Text = "المركبة: غير محددة",
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                ForeColor = _clrDarkNavy,
                Location = new Point(485, 69),
                Size = new Size(415, 22),
                TextAlign = ContentAlignment.MiddleRight,
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                RightToLeft = RightToLeft.Yes
            };

            Label lblReason = new Label
            {
                Text = "السبب *:",
                Font = new Font("Segoe UI", 9.5F),
                Location = new Point(810, 97),
                Size = new Size(90, 24),
                TextAlign = ContentAlignment.MiddleRight,
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                RightToLeft = RightToLeft.Yes
            };
            txtDetainReason = new TextBox
            {
                Font = new Font("Segoe UI", 9.5F),
                Location = new Point(485, 96),
                Size = new Size(318, 26),
                RightToLeft = RightToLeft.Yes,
                TextAlign = HorizontalAlignment.Right,
                Anchor = AnchorStyles.Top | AnchorStyles.Right
            };

            Label lblNotes = new Label
            {
                Text = "ملاحظات:",
                Font = new Font("Segoe UI", 9.5F),
                Location = new Point(810, 133),
                Size = new Size(90, 24),
                TextAlign = ContentAlignment.MiddleRight,
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                RightToLeft = RightToLeft.Yes
            };
            txtDetainNotes = new TextBox
            {
                Font = new Font("Segoe UI", 9.5F),
                Location = new Point(485, 132),
                Size = new Size(318, 26),
                RightToLeft = RightToLeft.Yes,
                TextAlign = HorizontalAlignment.Right,
                Anchor = AnchorStyles.Top | AnchorStyles.Right
            };

            Label lblFees = new Label
            {
                Text = "الغرامة ($):",
                Font = new Font("Segoe UI", 9.5F),
                Location = new Point(810, 172),
                Size = new Size(90, 24),
                TextAlign = ContentAlignment.MiddleRight,
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                RightToLeft = RightToLeft.Yes
            };
            numDetainFees = new NumericUpDown
            {
                Font = new Font("Segoe UI", 9.5F),
                Location = new Point(678, 171),
                Size = new Size(125, 26),
                DecimalPlaces = 2,
                Minimum = 0,
                Maximum = 100000,
                Value = 150,
                RightToLeft = RightToLeft.No,
                TextAlign = HorizontalAlignment.Center,
                Anchor = AnchorStyles.Top | AnchorStyles.Right
            };

            btnDetainVehicle = _CreateNavyButton("حجز المركبة", 485, 169, 180, BtnDetainVehicle_Click);
            btnDetainVehicle.Height = 32;

            pnlTopCards.Controls.AddRange(new Control[]
            {
                lblPlate, txtDetainPlate, btnFindForDetain, lblDetainVehicleVal,
                lblReason, txtDetainReason, lblNotes, txtDetainNotes,
                lblFees, numDetainFees, btnDetainVehicle
            });

            // خط فاصل عمودي
            Panel pnlDiv = new Panel
            {
                Location = new Point(460, 12),
                Size = new Size(1, 198),
                BackColor = Color.LightGray,
                Anchor = AnchorStyles.Top | AnchorStyles.Right
            };
            pnlTopCards.Controls.Add(pnlDiv);

            // القسم الأيسر: فك حجز مركبة
            Label lblRelHdr = new Label
            {
                Text = "2. فك حجز مركبة (اختر سجلاً من الجدول)",
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                ForeColor = _clrDeepGold,
                Location = new Point(40, 10),
                Size = new Size(405, 22),
                TextAlign = ContentAlignment.MiddleRight,
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                RightToLeft = RightToLeft.Yes
            };
            pnlTopCards.Controls.Add(lblRelHdr);

            lblSelectedDetainVal = new Label
            {
                Text = "سجل الحجز المحدد: لا يوجد (اضغط على مركبة محجوزة فعّالة بالأسفل)",
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                ForeColor = _clrDarkNavy,
                Location = new Point(40, 46),
                Size = new Size(405, 38),
                TextAlign = ContentAlignment.TopRight,
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                RightToLeft = RightToLeft.Yes
            };
            pnlTopCards.Controls.Add(lblSelectedDetainVal);

            lblReleaseHint = new Label
            {
                Text = "يؤدي فك الحجز إلى تسجيل تاريخ الإفراج واسم الموظف المسؤول،\nوإعادة تفعيل أهلية نقل الملكية للمركبة تلقائياً.",
                Font = new Font("Segoe UI", 9F),
                ForeColor = Color.DimGray,
                Location = new Point(40, 92),
                Size = new Size(405, 44),
                TextAlign = ContentAlignment.TopRight,
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                RightToLeft = RightToLeft.Yes
            };
            pnlTopCards.Controls.Add(lblReleaseHint);

            btnReleaseVehicle = _CreateNavyButton("فك حجز المركبة المحددة", 215, 148, 230, BtnReleaseVehicle_Click);
            btnReleaseVehicle.Height = 36;
            pnlTopCards.Controls.Add(btnReleaseVehicle);

            // شريط التصفية
            Panel pnlBar = new Panel
            {
                Dock = DockStyle.Top,
                Height = 44,
                Width = 920,
                BackColor = Color.Transparent,
                RightToLeft = RightToLeft.Yes
            };
            Label lblFilter = new Label
            {
                Text = "تصفية السجل:",
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                ForeColor = _clrDarkNavy,
                Location = new Point(805, 12),
                Size = new Size(105, 24),
                TextAlign = ContentAlignment.MiddleRight,
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                RightToLeft = RightToLeft.Yes
            };
            cmbFilter = new ComboBox
            {
                Font = new Font("Segoe UI", 9.5F),
                Location = new Point(565, 9),
                Size = new Size(230, 26),
                DropDownStyle = ComboBoxStyle.DropDownList,
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                RightToLeft = RightToLeft.Yes
            };
            cmbFilter.Items.AddRange(new object[]
            {
                "جميع سجلات الحجز",
                "المركبات المحجوزة حالياً فقط",
                "المركبات المفرج عنها فقط"
            });
            cmbFilter.SelectedIndex = 0;
            cmbFilter.SelectedIndexChanged += (s, e) => _ApplyFilter();
            pnlBar.Controls.AddRange(new Control[] { lblFilter, cmbFilter });

            // الجدول
            dgvDetained = _CreateStyledGrid();
            dgvDetained.SelectionChanged += DgvDetained_SelectionChanged;

            this.Controls.Add(dgvDetained);
            this.Controls.Add(pnlBar);
            this.Controls.Add(pnlTopCards);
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

        private void BtnFindForDetain_Click(object sender, EventArgs e)
        {
            string plate = txtDetainPlate.Text.Trim();
            if (string.IsNullOrEmpty(plate))
            {
                MessageBox.Show("يرجى إدخال رقم اللوحة.", "بيانات مطلوبة", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            _vehicleToDetain = _FindVehicleByPlate(plate);
            if (_vehicleToDetain == null)
            {
                lblDetainVehicleVal.Text = "المركبة: غير موجودة";
                lblDetainVehicleVal.ForeColor = Color.FromArgb(185, 28, 28);
                MessageBox.Show("لم يتم العثور على المركبة.", "غير موجودة", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            bool alreadyDetained = clsDetainedVehicle.IsVehicleDetained(_vehicleToDetain.VehicleID);
            lblDetainVehicleVal.Text = alreadyDetained
                ? $"المركبة: {_vehicleToDetain.PlateNumber} [محجوزة مسبقاً]"
                : $"المركبة: {_vehicleToDetain.PlateNumber} ({_vehicleToDetain.Make} {_vehicleToDetain.Model}) - جاهزة للحجز";
            lblDetainVehicleVal.ForeColor = alreadyDetained ? Color.FromArgb(185, 28, 28) : Color.FromArgb(22, 101, 52);
        }

        private void BtnDetainVehicle_Click(object sender, EventArgs e)
        {
            if (_vehicleToDetain == null)
            {
                MessageBox.Show("يرجى البحث عن مركبة وتحديدها أولاً.", "خطأ في التحقق", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (clsDetainedVehicle.IsVehicleDetained(_vehicleToDetain.VehicleID))
            {
                MessageBox.Show("هذه المركبة محجوزة بالفعل.", "محجوزة مسبقاً", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtDetainReason.Text))
            {
                MessageBox.Show("يرجى إدخال سبب حجز المركبة.", "خطأ في التحقق", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            clsDetainedVehicle detain = new clsDetainedVehicle
            {
                VehicleID = _vehicleToDetain.VehicleID,
                DetainDate = DateTime.Now,
                DetainReason = txtDetainReason.Text.Trim(),
                FineFees = numDetainFees.Value,
                IsReleased = false,
                Notes = txtDetainNotes.Text.Trim(),
                DetainedByUserID = clsGlobal.CurrentUser != null ? clsGlobal.CurrentUser.UserID : 1
            };

            if (detain.Detain())
            {
                MessageBox.Show("تم حجز المركبة بنجاح.", "تم الحجز", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtDetainReason.Clear();
                txtDetainNotes.Clear();
                lblDetainVehicleVal.Text = $"المركبة: {_vehicleToDetain.PlateNumber} [محجوزة مسبقاً]";
                lblDetainVehicleVal.ForeColor = Color.FromArgb(185, 28, 28);
                _LoadDetainedVehicles();
            }
            else
            {
                MessageBox.Show("فشل تنفيذ عملية حجز المركبة.", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private string _FindColumnName(DataGridView dgv, params string[] candidates)
        {
            foreach (DataGridViewColumn col in dgv.Columns)
            {
                string normalized = col.Name.Replace(" ", "").Replace("_", "");
                foreach (string candidate in candidates)
                {
                    if (normalized.Equals(candidate, StringComparison.OrdinalIgnoreCase))
                        return col.Name;
                }
            }
            return null;
        }

        private string _FindDataTableColumnName(DataTable dt, params string[] candidates)
        {
            if (dt == null) return null;
            foreach (DataColumn col in dt.Columns)
            {
                string normalized = col.ColumnName.Replace(" ", "").Replace("_", "");
                foreach (string candidate in candidates)
                {
                    if (normalized.Equals(candidate, StringComparison.OrdinalIgnoreCase))
                        return col.ColumnName;
                }
            }
            return null;
        }

        private void _TranslateGridHeaders()
        {
            foreach (DataGridViewColumn col in dgvDetained.Columns)
            {
                col.Width = 145;
                string key = col.Name.Replace(" ", "").Replace("_", "").ToLowerInvariant();
                switch (key)
                {
                    case "detainid": col.HeaderText = "رقم الحجز"; col.Width = 95; break;
                    case "vehicleid": col.HeaderText = "رقم المركبة"; col.Width = 95; break;
                    case "platenumber":
                    case "plateno": col.HeaderText = "رقم اللوحة"; break;
                    case "ownerfullname":
                    case "ownername": col.HeaderText = "اسم المالك"; col.Width = 190; break;
                    case "detaindate": col.HeaderText = "تاريخ الحجز"; break;
                    case "detainreason": col.HeaderText = "سبب الحجز"; col.Width = 190; break;
                    case "finefees":
                    case "fine": col.HeaderText = "غرامة الحجز ($)"; break;
                    case "isreleased":
                    case "released": col.HeaderText = "تم فك الحجز"; col.Width = 105; break;
                    case "releasedate": col.HeaderText = "تاريخ فك الحجز"; break;
                    case "notes": col.HeaderText = "ملاحظات"; col.Width = 200; break;
                    case "detainedbyuserid":
                    case "detainedbyuser":
                    case "detainedbyusername": col.HeaderText = "الموظف الحاجز"; break;
                    case "releasedbyuserid":
                    case "releasedbyuser":
                    case "releasedbyusername": col.HeaderText = "الموظف المفرج"; break;
                }
            }
        }

        private void DgvDetained_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvDetained.CurrentRow == null || dgvDetained.Columns.Count == 0) return;

            string releasedCol = _FindColumnName(dgvDetained, "IsReleased", "Released");
            string releaseDateCol = _FindColumnName(dgvDetained, "ReleaseDate");
            string detainIdCol = _FindColumnName(dgvDetained, "DetainID", "ID");
            string plateCol = _FindColumnName(dgvDetained, "PlateNumber", "PlateNo");
            string vehicleIdCol = _FindColumnName(dgvDetained, "VehicleID");

            bool isReleased = false;
            if (releasedCol != null && dgvDetained.CurrentRow.Cells[releasedCol].Value != null && dgvDetained.CurrentRow.Cells[releasedCol].Value != DBNull.Value)
            {
                isReleased = Convert.ToBoolean(dgvDetained.CurrentRow.Cells[releasedCol].Value);
            }
            else if (releaseDateCol != null)
            {
                object relDateVal = dgvDetained.CurrentRow.Cells[releaseDateCol].Value;
                isReleased = (relDateVal != null && relDateVal != DBNull.Value && !string.IsNullOrWhiteSpace(relDateVal.ToString()));
            }

            object idVal = detainIdCol != null ? dgvDetained.CurrentRow.Cells[detainIdCol].Value : dgvDetained.CurrentRow.Cells[0].Value;
            int detainID = (idVal != null && idVal != DBNull.Value) ? Convert.ToInt32(idVal) : -1;

            string plate;
            if (plateCol != null && dgvDetained.CurrentRow.Cells[plateCol].Value != null)
                plate = dgvDetained.CurrentRow.Cells[plateCol].Value.ToString();
            else if (vehicleIdCol != null && dgvDetained.CurrentRow.Cells[vehicleIdCol].Value != null)
                plate = $"مركبة #{dgvDetained.CurrentRow.Cells[vehicleIdCol].Value}";
            else
                plate = "المركبة المحددة";

            if (!isReleased && detainID != -1)
            {
                _selectedDetainID = detainID;
                lblSelectedDetainVal.Text = $"سجل الحجز #{detainID} | اللوحة: {plate} (حجز فعّال)";
                lblSelectedDetainVal.ForeColor = Color.FromArgb(185, 28, 28);
                btnReleaseVehicle.Enabled = true;
            }
            else
            {
                _selectedDetainID = -1;
                lblSelectedDetainVal.Text = $"سجل الحجز #{detainID} | اللوحة: {plate} (مفرج عنها مسبقاً)";
                lblSelectedDetainVal.ForeColor = Color.FromArgb(22, 101, 52);
                btnReleaseVehicle.Enabled = false;
            }
        }

        private void BtnReleaseVehicle_Click(object sender, EventArgs e)
        {
            if (_selectedDetainID == -1)
            {
                MessageBox.Show("يرجى اختيار سجل مركبة محجوزة فعّالة من الجدول.", "تحديد مطلوب", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show($"هل تؤكد فك الحجز عن السجل رقم #{_selectedDetainID}؟", "تأكيد فك الحجز", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                int userID = clsGlobal.CurrentUser != null ? clsGlobal.CurrentUser.UserID : 1;
                if (clsDetainedVehicle.ReleaseByDetainID(_selectedDetainID, userID))
                {
                    MessageBox.Show("تم فك حجز المركبة بنجاح!", "تم فك الحجز", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    _selectedDetainID = -1;
                    _LoadDetainedVehicles();
                }
                else
                {
                    MessageBox.Show("فشل تنفيذ عملية فك الحجز.", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void _LoadDetainedVehicles()
        {
            _dtDetained = clsDetainedVehicle.GetAllDetainedVehicles();
            dgvDetained.DataSource = _dtDetained;
            _TranslateGridHeaders();
            _ApplyFilter();
        }

        private void _ApplyFilter()
        {
            if (_dtDetained == null) return;

            string releasedCol = _FindDataTableColumnName(_dtDetained, "IsReleased", "Released");
            string releaseDateCol = _FindDataTableColumnName(_dtDetained, "ReleaseDate");

            if (cmbFilter.SelectedIndex == 1)
            {
                if (releasedCol != null)
                    _dtDetained.DefaultView.RowFilter = $"[{releasedCol}] = false";
                else if (releaseDateCol != null)
                    _dtDetained.DefaultView.RowFilter = $"[{releaseDateCol}] IS NULL";
            }
            else if (cmbFilter.SelectedIndex == 2)
            {
                if (releasedCol != null)
                    _dtDetained.DefaultView.RowFilter = $"[{releasedCol}] = true";
                else if (releaseDateCol != null)
                    _dtDetained.DefaultView.RowFilter = $"[{releaseDateCol}] IS NOT NULL";
            }
            else
            {
                _dtDetained.DefaultView.RowFilter = "";
            }
        }
    }
}