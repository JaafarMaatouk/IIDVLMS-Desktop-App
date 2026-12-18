using DVLD_BussnessLayer;
using DVLD_PresentationLayer.GlobalClasses;
using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace DVLD_PresentationLayer._Arabic_Forms_.Vehicles
{
    public partial class frmManageViolations_AR : Form
    {
        private clsVehicle _selectedVehicle;
        private DataTable _dtViolations;

        private readonly Color _clrDarkNavy = Color.FromArgb(20, 30, 46);
        private readonly Color _clrChampagneGold = Color.FromArgb(212, 180, 120);
        private readonly Color _clrDeepGold = Color.FromArgb(148, 118, 62);
        private readonly Color _clrIvoryBg = Color.FromArgb(245, 244, 240);

        private TextBox txtPlateSearch;
        private Button btnFindVehicle;
        private Label lblVehicleVal;

        private ComboBox cmbViolationType;
        private TextBox txtLocation;
        private NumericUpDown numFineAmount;
        private TextBox txtNotes;
        private Button btnIssueViolation;

        private ComboBox cmbStatusFilter;
        private Button btnPaySelected;
        private Button btnRefresh;
        private DataGridView dgvViolations;
        private ContextMenuStrip cmsViolations;

        public frmManageViolations_AR()
        {
            InitializeComponent();
            _BuildUI();
            _LoadViolations();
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
                Text = "إدارة المخالفات المرورية والغرامات",
                Font = new Font("Segoe UI", 14.5F, FontStyle.Bold),
                ForeColor = _clrDarkNavy,
                Location = new Point(470, 4),
                Size = new Size(438, 30),
                TextAlign = ContentAlignment.MiddleRight,
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                RightToLeft = RightToLeft.Yes
            };
            pnlTitle.Controls.Add(lblTitle);

            // بطاقة تسجيل مخالفة جديدة
            Panel pnlIssue = new Panel
            {
                Dock = DockStyle.Top,
                Height = 168,
                Width = 920,
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                RightToLeft = RightToLeft.Yes
            };

            Label lblHdr = new Label
            {
                Text = "إصدار مخالفة مرورية جديدة",
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                ForeColor = _clrDeepGold,
                Location = new Point(560, 10),
                Size = new Size(346, 22),
                TextAlign = ContentAlignment.MiddleRight,
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                RightToLeft = RightToLeft.Yes
            };
            pnlIssue.Controls.Add(lblHdr);

            // السطر 1: البحث عن المركبة
            Label lblPlate = new Label
            {
                Text = "رقم اللوحة *:",
                Font = new Font("Segoe UI", 9.5F),
                Location = new Point(802, 41),
                Size = new Size(104, 24),
                TextAlign = ContentAlignment.MiddleRight,
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                RightToLeft = RightToLeft.Yes
            };
            txtPlateSearch = new TextBox
            {
                Font = new Font("Segoe UI", 9.5F),
                Location = new Point(614, 39),
                Size = new Size(182, 26),
                RightToLeft = RightToLeft.No,
                TextAlign = HorizontalAlignment.Left,
                Anchor = AnchorStyles.Top | AnchorStyles.Right
            };
            btnFindVehicle = _CreateNavyButton("بحث", 522, 38, 84, BtnFindVehicle_Click);

            lblVehicleVal = new Label
            {
                Text = "المركبة: غير محددة",
                Font = new Font("Segoe UI", 9.2F, FontStyle.Bold),
                ForeColor = _clrDarkNavy,
                Location = new Point(20, 41),
                Size = new Size(492, 24),
                TextAlign = ContentAlignment.MiddleRight,
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                RightToLeft = RightToLeft.Yes
            };

            // السطر 2: نوع المخالفة + الموقع + الغرامة
            Label lblType = new Label
            {
                Text = "نوع المخالفة *:",
                Font = new Font("Segoe UI", 9.5F),
                Location = new Point(802, 80),
                Size = new Size(104, 24),
                TextAlign = ContentAlignment.MiddleRight,
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                RightToLeft = RightToLeft.Yes
            };
            cmbViolationType = new ComboBox
            {
                Font = new Font("Segoe UI", 9.5F),
                Location = new Point(560, 78),
                Size = new Size(236, 26),
                DropDownStyle = ComboBoxStyle.DropDownList,
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                RightToLeft = RightToLeft.Yes
            };
            cmbViolationType.Items.AddRange(new object[]
            {
                "تجاوز السرعة",
                "قطع الإشارة الحمراء",
                "الوقوف الممنوع",
                "انتهاء صلاحية الفحص الفني",
                "القيادة بدون حزام أمان",
                "القيادة المتهورة",
                "مخالفة مرورية أخرى"
            });
            cmbViolationType.SelectedIndex = 0;

            Label lblLoc = new Label
            {
                Text = "الموقع *:",
                Font = new Font("Segoe UI", 9.5F),
                Location = new Point(474, 80),
                Size = new Size(76, 24),
                TextAlign = ContentAlignment.MiddleRight,
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                RightToLeft = RightToLeft.Yes
            };
            txtLocation = new TextBox
            {
                Font = new Font("Segoe UI", 9.5F),
                Location = new Point(242, 78),
                Size = new Size(226, 26),
                RightToLeft = RightToLeft.Yes,
                TextAlign = HorizontalAlignment.Right,
                Anchor = AnchorStyles.Top | AnchorStyles.Right
            };

            Label lblFine = new Label
            {
                Text = "الغرامة ($):",
                Font = new Font("Segoe UI", 9.5F),
                Location = new Point(154, 80),
                Size = new Size(80, 24),
                TextAlign = ContentAlignment.MiddleRight,
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                RightToLeft = RightToLeft.Yes
            };
            numFineAmount = new NumericUpDown
            {
                Font = new Font("Segoe UI", 9.5F),
                Location = new Point(20, 78),
                Size = new Size(128, 26),
                DecimalPlaces = 2,
                Minimum = 1,
                Maximum = 100000,
                Value = 100,
                RightToLeft = RightToLeft.No,
                TextAlign = HorizontalAlignment.Center,
                Anchor = AnchorStyles.Top | AnchorStyles.Right
            };

            // السطر 3: الملاحظات + زر الإصدار
            Label lblNotes = new Label
            {
                Text = "ملاحظات:",
                Font = new Font("Segoe UI", 9.5F),
                Location = new Point(802, 120),
                Size = new Size(104, 24),
                TextAlign = ContentAlignment.MiddleRight,
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                RightToLeft = RightToLeft.Yes
            };
            txtNotes = new TextBox
            {
                Font = new Font("Segoe UI", 9.5F),
                Location = new Point(242, 118),
                Size = new Size(554, 26),
                RightToLeft = RightToLeft.Yes,
                TextAlign = HorizontalAlignment.Right,
                Anchor = AnchorStyles.Top | AnchorStyles.Right
            };

            btnIssueViolation = _CreateNavyButton("إصدار المخالفة", 20, 116, 208, BtnIssueViolation_Click);
            btnIssueViolation.Height = 32;

            pnlIssue.Controls.AddRange(new Control[]
            {
                lblPlate, txtPlateSearch, btnFindVehicle, lblVehicleVal,
                lblType, cmbViolationType, lblLoc, txtLocation, lblFine, numFineAmount,
                lblNotes, txtNotes, btnIssueViolation
            });

            // شريط التصفية والدفع
            Panel pnlBar = new Panel
            {
                Dock = DockStyle.Top,
                Height = 46,
                Width = 920,
                BackColor = Color.Transparent,
                RightToLeft = RightToLeft.Yes
            };

            Label lblFilter = new Label
            {
                Text = "عرض:",
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                ForeColor = _clrDarkNavy,
                Location = new Point(848, 13),
                Size = new Size(58, 24),
                TextAlign = ContentAlignment.MiddleRight,
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                RightToLeft = RightToLeft.Yes
            };
            cmbStatusFilter = new ComboBox
            {
                Font = new Font("Segoe UI", 9.5F),
                Location = new Point(606, 10),
                Size = new Size(236, 26),
                DropDownStyle = ComboBoxStyle.DropDownList,
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                RightToLeft = RightToLeft.Yes
            };
            cmbStatusFilter.Items.AddRange(new object[]
            {
                "جميع المخالفات",
                "المخالفات غير المدفوعة فقط",
                "المخالفات المدفوعة فقط"
            });
            cmbStatusFilter.SelectedIndex = 0;
            cmbStatusFilter.SelectedIndexChanged += (s, e) => _ApplyFilter();

            btnPaySelected = _CreateNavyButton("تسديد المخالفة المحددة", 376, 9, 214, (s, e) => _PaySelectedViolation());
            btnPaySelected.Height = 30;

            btnRefresh = new Button
            {
                Text = "تحديث",
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                BackColor = Color.White,
                ForeColor = _clrDarkNavy,
                FlatStyle = FlatStyle.Flat,
                Location = new Point(270, 9),
                Size = new Size(96, 30),
                Cursor = Cursors.Hand,
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                RightToLeft = RightToLeft.Yes
            };
            btnRefresh.FlatAppearance.BorderColor = Color.Gray;
            btnRefresh.FlatAppearance.BorderSize = 1;
            btnRefresh.Click += (s, e) => _LoadViolations();

            pnlBar.Controls.AddRange(new Control[] { lblFilter, cmbStatusFilter, btnPaySelected, btnRefresh });

            // القائمة المنبثقة بالزر الأيمن
            cmsViolations = new ContextMenuStrip { RightToLeft = RightToLeft.Yes };
            ToolStripMenuItem mnuPay = new ToolStripMenuItem("تسديد المخالفة المحددة");
            mnuPay.Click += (s, e) => _PaySelectedViolation();
            cmsViolations.Items.Add(mnuPay);

            dgvViolations = _CreateStyledGrid();
            dgvViolations.ContextMenuStrip = cmsViolations;

            this.Controls.Add(dgvViolations);
            this.Controls.Add(pnlBar);
            this.Controls.Add(pnlIssue);
            this.Controls.Add(pnlTitle);
        }

        private string _ViolationTypeToEnglish(string ar)
        {
            switch (ar)
            {
                case "تجاوز السرعة": return "Speeding Violation";
                case "قطع الإشارة الحمراء": return "Red Light Crossing";
                case "الوقوف الممنوع": return "Illegal Parking";
                case "انتهاء صلاحية الفحص الفني": return "Expired Technical Inspection";
                case "القيادة بدون حزام أمان": return "Driving Without Seatbelt";
                case "القيادة المتهورة": return "Reckless Driving";
                case "مخالفة مرورية أخرى": return "Other Traffic Offense";
                default: return ar;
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

        private void BtnIssueViolation_Click(object sender, EventArgs e)
        {
            if (_selectedVehicle == null)
            {
                MessageBox.Show("يرجى تحديد مركبة أولاً.", "خطأ في التحقق", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtLocation.Text))
            {
                MessageBox.Show("يرجى إدخال موقع المخالفة.", "خطأ في التحقق", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            clsDriver ownerDriver = clsDriver.FindByPersonID(_selectedVehicle.CurrentOwnerPersonID);

            clsTrafficViolation violation = new clsTrafficViolation
            {
                VehicleID = _selectedVehicle.VehicleID,
                DriverID = ownerDriver != null ? (int?)ownerDriver.DriverID : null,
                ViolationDate = DateTime.Now,
                ViolationType = _ViolationTypeToEnglish(cmbViolationType.SelectedItem.ToString()),
                Location = txtLocation.Text.Trim(),
                FineAmount = numFineAmount.Value,
                IsPaid = false,
                Notes = txtNotes.Text.Trim(),
                CreatedByUserID = clsGlobal.CurrentUser != null ? clsGlobal.CurrentUser.UserID : 1
            };

            if (violation.AddNew())
            {
                MessageBox.Show("تم تسجيل المخالفة المرورية بنجاح.", "تم التسجيل", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtLocation.Clear();
                txtNotes.Clear();
                _LoadViolations();
            }
            else
            {
                MessageBox.Show("فشل تسجيل المخالفة المرورية.", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private string _FindViolationsColumn(params string[] candidates)
        {
            if (_dtViolations == null) return null;
            foreach (DataColumn col in _dtViolations.Columns)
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

        private void _PaySelectedViolation()
        {
            if (dgvViolations.CurrentRow == null || _dtViolations == null)
            {
                MessageBox.Show("يرجى تحديد سجل مخالفة من الجدول.", "تحديد مطلوب", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string statusCol = _FindViolationsColumn("IsPaid", "Paid", "PaymentStatus", "Status", "PaymentDate");
            bool isPaid = false;

            if (statusCol != null)
            {
                object rawVal = dgvViolations.CurrentRow.Cells[statusCol].Value;
                Type colType = _dtViolations.Columns[statusCol].DataType;

                if (rawVal != null && rawVal != DBNull.Value)
                {
                    if (colType == typeof(bool))
                        isPaid = Convert.ToBoolean(rawVal);
                    else if (colType == typeof(DateTime))
                        isPaid = true;
                    else
                    {
                        string s = rawVal.ToString().Trim();
                        isPaid = s.Equals("Paid", StringComparison.OrdinalIgnoreCase)
                               || s.Equals("True", StringComparison.OrdinalIgnoreCase)
                               || s.Equals("Yes", StringComparison.OrdinalIgnoreCase)
                               || s == "1";
                    }
                }
            }

            if (isPaid)
            {
                MessageBox.Show("هذه المخالفة مدفوعة مسبقاً.", "مدفوعة مسبقاً", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string idCol = _FindViolationsColumn("ViolationID", "ID");
            object idVal = idCol != null ? dgvViolations.CurrentRow.Cells[idCol].Value : dgvViolations.CurrentRow.Cells[0].Value;
            int violationID = Convert.ToInt32(idVal);

            string fineCol = _FindViolationsColumn("FineAmount", "Fine", "Amount", "Fees");
            string fine = (fineCol != null && dgvViolations.CurrentRow.Cells[fineCol].Value != null)
                ? dgvViolations.CurrentRow.Cells[fineCol].Value.ToString()
                : "";

            string confirmMsg = string.IsNullOrEmpty(fine)
                ? $"هل تؤكد تسديد المخالفة رقم #{violationID}؟"
                : $"هل تؤكد تسديد مبلغ ${fine} للمخالفة رقم #{violationID}؟";

            if (MessageBox.Show(confirmMsg, "تأكيد التسديد", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                if (clsTrafficViolation.PayViolation(violationID))
                {
                    MessageBox.Show("تم تسديد غرامة المخالفة بنجاح!", "تم الدفع", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    _LoadViolations();
                }
                else
                {
                    MessageBox.Show("فشل تسجيل عملية تسديد المخالفة.", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void _TranslateGridHeaders()
        {
            foreach (DataGridViewColumn col in dgvViolations.Columns)
            {
                col.Width = 145;
                string key = col.Name.Replace(" ", "").Replace("_", "").ToLowerInvariant();
                switch (key)
                {
                    case "violationid": col.HeaderText = "رقم المخالفة"; col.Width = 95; break;
                    case "vehicleid": col.HeaderText = "رقم المركبة"; col.Width = 95; break;
                    case "driverid": col.HeaderText = "رقم السائق"; col.Width = 90; break;
                    case "platenumber":
                    case "plateno": col.HeaderText = "رقم اللوحة"; break;
                    case "ownername":
                    case "ownerfullname": col.HeaderText = "اسم المالك"; col.Width = 190; break;
                    case "violationdate": col.HeaderText = "تاريخ المخالفة"; break;
                    case "violationtype": col.HeaderText = "نوع المخالفة"; col.Width = 210; break;
                    case "location": col.HeaderText = "الموقع"; col.Width = 185; break;
                    case "fineamount":
                    case "fine": col.HeaderText = "الغرامة ($)"; col.Width = 105; break;
                    case "ispaid":
                    case "paid": col.HeaderText = "مدفوعة"; col.Width = 85; break;
                    case "paymentdate": col.HeaderText = "تاريخ الدفع"; break;
                    case "notes": col.HeaderText = "ملاحظات"; col.Width = 220; break;
                    case "createdbyuserid":
                    case "createdbyuser":
                    case "createdbyusername": col.HeaderText = "الموظف المسجل"; break;
                }
            }
        }

        private void _LoadViolations()
        {
            _dtViolations = clsTrafficViolation.GetAllViolations();
            dgvViolations.DataSource = _dtViolations;
            _TranslateGridHeaders();
            _ApplyFilter();
        }

        private void _ApplyFilter()
        {
            if (_dtViolations == null) return;

            string statusCol = _FindViolationsColumn("IsPaid", "Paid", "PaymentStatus", "Status", "PaymentDate");
            if (statusCol == null || cmbStatusFilter.SelectedIndex == 0)
            {
                _dtViolations.DefaultView.RowFilter = "";
                return;
            }

            Type colType = _dtViolations.Columns[statusCol].DataType;
            if (cmbStatusFilter.SelectedIndex == 1) // غير مدفوعة
            {
                if (colType == typeof(bool))
                    _dtViolations.DefaultView.RowFilter = $"[{statusCol}] = false";
                else if (colType == typeof(DateTime))
                    _dtViolations.DefaultView.RowFilter = $"[{statusCol}] IS NULL";
                else
                    _dtViolations.DefaultView.RowFilter = $"[{statusCol}] <> 'Paid'";
            }
            else if (cmbStatusFilter.SelectedIndex == 2) // مدفوعة
            {
                if (colType == typeof(bool))
                    _dtViolations.DefaultView.RowFilter = $"[{statusCol}] = true";
                else if (colType == typeof(DateTime))
                    _dtViolations.DefaultView.RowFilter = $"[{statusCol}] IS NOT NULL";
                else
                    _dtViolations.DefaultView.RowFilter = $"[{statusCol}] = 'Paid'";
            }
        }
    }
}