using DVLD_BussnessLayer;
using DVLD_PresentationLayer.GlobalClasses;
using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace DVLD_PresentationLayer.Vehicles
{
    public partial class frmManageAccidents : Form
    {
        private clsVehicle _selectedVehicle;
        private int? _selectedDriverID = null;

        private readonly Color _clrDarkCharcoal = Color.FromArgb(28, 34, 42);
        private readonly Color _clrWarmGold = Color.FromArgb(212, 163, 89);
        private readonly Color _clrDeepGold = Color.FromArgb(166, 120, 46);
        private readonly Color _clrIvoryBg = Color.FromArgb(247, 246, 242);

        private TextBox txtPlateSearch;
        private Button btnFindVehicle;
        private Label lblVehicleDetailsVal;
        private Label lblVehicleActiveVal;

        private DateTimePicker dtpAccidentDate;
        private TextBox txtLocation;
        private ComboBox cmbImpactPoint;
        private ComboBox cmbSeverity;
        private NumericUpDown numRepairCost;
        private TextBox txtPoliceReportNo;

        private TextBox txtDriverNationalNo;
        private Button btnFindDriver;
        private Button btnUseOwnerDriver;
        private Label lblDriverNameVal;

        private TextBox txtDescription;
        private Button btnSaveAccident;
        private Button btnShowAll;
        private DataGridView dgvAccidents;

        public frmManageAccidents()
        {
            InitializeComponent();
            _BuildUI();
            _LoadAccidents();
        }

        private void _BuildUI()
        {
            this.BackColor = _clrIvoryBg;
            this.Padding = new Padding(8, 10, 12, 10);

            Panel pnlTitle = new Panel { Dock = DockStyle.Top, Height = 38, BackColor = Color.Transparent };
            Label lblTitle = new Label
            {
                Text = "Vehicle Accidents & Damage Investigation Log",
                Font = new Font("Segoe UI", 14.5F, FontStyle.Bold),
                ForeColor = _clrDarkCharcoal,
                Location = new Point(2, 4),
                AutoSize = true
            };
            pnlTitle.Controls.Add(lblTitle);

            // Top Form Card
            Panel pnlForm = new Panel
            {
                Dock = DockStyle.Top,
                Height = 275,
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };

            // Step 1: Vehicle Lookup
            Label lblStep1 = new Label
            {
                Text = "1. Vehicle Lookup",
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                ForeColor = _clrDeepGold,
                Location = new Point(14, 10),
                AutoSize = true
            };
            pnlForm.Controls.Add(lblStep1);

            Label lblPlate = new Label { Text = "Plate Number:", Font = new Font("Segoe UI", 9.5F), Location = new Point(14, 38), AutoSize = true };
            txtPlateSearch = new TextBox { Font = new Font("Segoe UI", 9.5F), Location = new Point(115, 35), Size = new Size(165, 26) };
            btnFindVehicle = _CreateGoldButton("Find Vehicle", 288, 34, 115, BtnFindVehicle_Click);

            lblVehicleDetailsVal = new Label
            {
                Text = "Vehicle: Not Selected",
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                ForeColor = _clrDarkCharcoal,
                Location = new Point(420, 38),
                AutoSize = true
            };

            lblVehicleActiveVal = new Label
            {
                Text = "Status: ---",
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                ForeColor = Color.DimGray,
                Location = new Point(760, 38),
                AutoSize = true
            };

            pnlForm.Controls.AddRange(new Control[] { lblPlate, txtPlateSearch, btnFindVehicle, lblVehicleDetailsVal, lblVehicleActiveVal });

            Panel pnlLine = new Panel { Location = new Point(14, 70), Size = new Size(950, 1), BackColor = Color.LightGray };
            pnlForm.Controls.Add(pnlLine);

            // Step 2: Record Accident Details
            Label lblStep2 = new Label
            {
                Text = "2. Record Traffic Accident Details",
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                ForeColor = _clrDeepGold,
                Location = new Point(14, 78),
                AutoSize = true
            };
            pnlForm.Controls.Add(lblStep2);

            // Row 1: Date, Location, Impact Point
            Label lblDate = new Label { Text = "Accident Date *:", Font = new Font("Segoe UI", 9.5F), Location = new Point(14, 110), AutoSize = true };
            dtpAccidentDate = new DateTimePicker { Font = new Font("Segoe UI", 9.5F), Location = new Point(135, 107), Size = new Size(180, 26), Format = DateTimePickerFormat.Short, MaxDate = DateTime.Now };

            Label lblLoc = new Label { Text = "Location *:", Font = new Font("Segoe UI", 9.5F), Location = new Point(335, 110), AutoSize = true };
            txtLocation = new TextBox { Font = new Font("Segoe UI", 9.5F), Location = new Point(415, 107), Size = new Size(220, 26) };

            Label lblImpact = new Label { Text = "Impact Point *:", Font = new Font("Segoe UI", 9.5F), Location = new Point(655, 110), AutoSize = true };
            cmbImpactPoint = new ComboBox { Font = new Font("Segoe UI", 9.5F), Location = new Point(760, 107), Size = new Size(175, 26), DropDownStyle = ComboBoxStyle.DropDownList };
            cmbImpactPoint.Items.AddRange(new object[] { "Front", "Rear", "Left Side", "Right Side", "Rollover", "Multiple" });
            cmbImpactPoint.SelectedIndex = 0;

            pnlForm.Controls.AddRange(new Control[] { lblDate, dtpAccidentDate, lblLoc, txtLocation, lblImpact, cmbImpactPoint });

            // Row 2: Severity Level, Repair Cost, Police Report No
            Label lblSev = new Label { Text = "Severity Level *:", Font = new Font("Segoe UI", 9.5F), Location = new Point(14, 148), AutoSize = true };
            cmbSeverity = new ComboBox { Font = new Font("Segoe UI", 9.5F), Location = new Point(135, 145), Size = new Size(245, 26), DropDownStyle = ComboBoxStyle.DropDownList };
            cmbSeverity.Items.AddRange(new object[]
            {
                "1 - Minor (Scratches / Light)",
                "2 - Moderate (Repairable Body)",
                "3 - Severe (Major Structural)",
                "4 - Total Loss (Scrapped / Deactivate)"
            });
            cmbSeverity.SelectedIndex = 0;

            Label lblCost = new Label { Text = "Repair Cost ($):", Font = new Font("Segoe UI", 9.5F), Location = new Point(400, 148), AutoSize = true };
            numRepairCost = new NumericUpDown { Font = new Font("Segoe UI", 9.5F), Location = new Point(510, 145), Size = new Size(125, 26), DecimalPlaces = 2, Maximum = 1000000, ThousandsSeparator = true };

            Label lblPolice = new Label { Text = "Police Report #:", Font = new Font("Segoe UI", 9.5F), Location = new Point(655, 148), AutoSize = true };
            txtPoliceReportNo = new TextBox { Font = new Font("Segoe UI", 9.5F), Location = new Point(760, 145), Size = new Size(175, 26) };

            pnlForm.Controls.AddRange(new Control[] { lblSev, cmbSeverity, lblCost, numRepairCost, lblPolice, txtPoliceReportNo });

            // Row 3: Driver Lookup (Optional)
            Label lblDriver = new Label { Text = "Driver National No:", Font = new Font("Segoe UI", 9.5F), Location = new Point(14, 186), AutoSize = true };
            txtDriverNationalNo = new TextBox { Font = new Font("Segoe UI", 9.5F), Location = new Point(135, 183), Size = new Size(150, 26) };
            btnFindDriver = _CreateGoldButton("Find Driver", 293, 182, 100, BtnFindDriver_Click);
            btnUseOwnerDriver = _CreateGoldButton("Owner Was Driving", 400, 182, 145, BtnUseOwnerDriver_Click);

            lblDriverNameVal = new Label
            {
                Text = "Driver: Not Specified (Optional)",
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                ForeColor = Color.DimGray,
                Location = new Point(560, 186),
                AutoSize = true
            };

            pnlForm.Controls.AddRange(new Control[] { lblDriver, txtDriverNationalNo, btnFindDriver, btnUseOwnerDriver, lblDriverNameVal });

            // Row 4: Description + Save & Show All Buttons
            Label lblDesc = new Label { Text = "Description *:", Font = new Font("Segoe UI", 9.5F), Location = new Point(14, 226), AutoSize = true };
            txtDescription = new TextBox { Font = new Font("Segoe UI", 9.5F), Location = new Point(135, 223), Size = new Size(505, 26) };

            btnSaveAccident = _CreateGoldButton("Save Accident", 655, 221, 150, BtnSaveAccident_Click);
            btnSaveAccident.Height = 32;

            btnShowAll = new Button
            {
                Text = "Show All",
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                BackColor = Color.White,
                ForeColor = _clrDarkCharcoal,
                FlatStyle = FlatStyle.Flat,
                Location = new Point(815, 221),
                Size = new Size(120, 32),
                Cursor = Cursors.Hand
            };
            btnShowAll.FlatAppearance.BorderColor = Color.Gray;
            btnShowAll.FlatAppearance.BorderSize = 1;
            btnShowAll.Click += (s, e) =>
            {
                _selectedVehicle = null;
                _selectedDriverID = null;
                txtPlateSearch.Clear();
                txtDriverNationalNo.Clear();
                lblVehicleDetailsVal.Text = "Vehicle: All Vehicles";
                lblVehicleActiveVal.Text = "Status: ---";
                lblVehicleActiveVal.ForeColor = Color.DimGray;
                lblDriverNameVal.Text = "Driver: Not Specified (Optional)";
                lblDriverNameVal.ForeColor = Color.DimGray;
                _LoadAccidents();
            };

            pnlForm.Controls.AddRange(new Control[] { lblDesc, txtDescription, btnSaveAccident, btnShowAll });

            Panel pnlSpacer = new Panel { Dock = DockStyle.Top, Height = 8, BackColor = Color.Transparent };
            dgvAccidents = _CreateStyledGrid();

            this.Controls.Add(dgvAccidents);
            this.Controls.Add(pnlSpacer);
            this.Controls.Add(pnlForm);
            this.Controls.Add(pnlTitle);
        }

        private Button _CreateGoldButton(string text, int x, int y, int width, EventHandler onClick)
        {
            Button btn = new Button
            {
                Text = text,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                BackColor = _clrDarkCharcoal,
                ForeColor = _clrWarmGold,
                FlatStyle = FlatStyle.Flat,
                Location = new Point(x, y),
                Size = new Size(width, 28),
                Cursor = Cursors.Hand
            };
            btn.FlatAppearance.BorderColor = _clrWarmGold;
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
                Font = new Font("Segoe UI", 9F)
            };
            dgv.ColumnHeadersDefaultCellStyle.BackColor = _clrDarkCharcoal;
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = _clrWarmGold;
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            dgv.ColumnHeadersDefaultCellStyle.WrapMode = DataGridViewTriState.False;
            dgv.DefaultCellStyle.WrapMode = DataGridViewTriState.False;
            dgv.DefaultCellStyle.SelectionBackColor = Color.FromArgb(236, 222, 196);
            dgv.DefaultCellStyle.SelectionForeColor = Color.Black;
            dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(250, 249, 246);
            dgv.EnableHeadersVisualStyles = false;
            dgv.ColumnHeadersHeight = 34;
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
                MessageBox.Show("Please enter a Plate Number.", "Input Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            _selectedVehicle = _FindVehicleByPlate(plate);
            if (_selectedVehicle == null)
            {
                lblVehicleDetailsVal.Text = "Vehicle: Not Found";
                lblVehicleActiveVal.Text = "Status: ---";
                MessageBox.Show("Vehicle not found.", "Not Found", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            lblVehicleDetailsVal.Text = $"Vehicle: {_selectedVehicle.PlateNumber} ({_selectedVehicle.Make} {_selectedVehicle.Model})";
            lblVehicleActiveVal.Text = _selectedVehicle.IsActive ? "Status: ACTIVE" : "Status: INACTIVE (SCRAPPED)";
            lblVehicleActiveVal.ForeColor = _selectedVehicle.IsActive ? Color.FromArgb(22, 101, 52) : Color.FromArgb(185, 28, 28);

            _LoadAccidents(_selectedVehicle.VehicleID);
        }

        private void BtnFindDriver_Click(object sender, EventArgs e)
        {
            string natNo = txtDriverNationalNo.Text.Trim();
            if (string.IsNullOrEmpty(natNo))
            {
                _selectedDriverID = null;
                lblDriverNameVal.Text = "Driver: Not Specified (Optional)";
                lblDriverNameVal.ForeColor = Color.DimGray;
                return;
            }

            string driverName = "";
            int driverID = clsVehicleAccident.FindDriverByNationalNo(natNo, ref driverName);
            if (driverID == -1)
            {
                _selectedDriverID = null;
                lblDriverNameVal.Text = "Driver: Not Registered in Drivers Table";
                lblDriverNameVal.ForeColor = Color.FromArgb(185, 28, 28);
                MessageBox.Show("No registered driver found with this National No.", "Driver Not Found", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            _selectedDriverID = driverID;
            lblDriverNameVal.Text = $"Driver: {driverName} (ID: {driverID})";
            lblDriverNameVal.ForeColor = Color.FromArgb(22, 101, 52);
        }

        private void BtnUseOwnerDriver_Click(object sender, EventArgs e)
        {
            if (_selectedVehicle == null || _selectedVehicle.OwnerInfo == null)
            {
                MessageBox.Show("Please find a vehicle first.", "Vehicle Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            txtDriverNationalNo.Text = _selectedVehicle.OwnerInfo.NationalNo;
            BtnFindDriver_Click(sender, e);
        }

        private void BtnSaveAccident_Click(object sender, EventArgs e)
        {
            if (_selectedVehicle == null)
            {
                MessageBox.Show("Please find and select a vehicle first.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtLocation.Text))
            {
                MessageBox.Show("Please enter the accident location.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtDescription.Text))
            {
                MessageBox.Show("Please enter the accident description and damage details.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            byte severityValue = (byte)(cmbSeverity.SelectedIndex + 1);
            if (severityValue == 4)
            {
                DialogResult confirm = MessageBox.Show(
                    "WARNING: Selecting '4 - Total Loss (Scrapped)' will permanently mark this vehicle as INACTIVE and block future ownership transfers.\n\nAre you sure you want to proceed?",
                    "Confirm Total Loss / Scrapped Vehicle",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

                if (confirm != DialogResult.Yes)
                    return;
            }

            clsVehicleAccident accident = new clsVehicleAccident
            {
                VehicleID = _selectedVehicle.VehicleID,
                DriverID = _selectedDriverID,
                AccidentDate = dtpAccidentDate.Value,
                Location = txtLocation.Text.Trim(),
                ImpactPoint = cmbImpactPoint.SelectedItem.ToString(),
                SeverityLevel = (clsVehicleAccident.enSeverityLevel)severityValue,
                RepairCost = numRepairCost.Value,
                PoliceReportNo = txtPoliceReportNo.Text.Trim(),
                Description = txtDescription.Text.Trim(),
                CreatedByUserID = clsGlobal.CurrentUser != null ? clsGlobal.CurrentUser.UserID : 1
            };

            if (accident.AddNew())
            {
                if (severityValue == 4)
                {
                    _selectedVehicle = clsVehicle.Find(_selectedVehicle.VehicleID);
                    lblVehicleActiveVal.Text = "Status: INACTIVE (SCRAPPED)";
                    lblVehicleActiveVal.ForeColor = Color.FromArgb(185, 28, 28);
                    MessageBox.Show(
                        "Total Loss accident recorded! The vehicle has been automatically deactivated (IsActive = False).",
                        "Accident Recorded & Vehicle Deactivated",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("Traffic accident recorded successfully!", "Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                txtLocation.Clear();
                txtPoliceReportNo.Clear();
                txtDescription.Clear();
                numRepairCost.Value = 0;
                _LoadAccidents(_selectedVehicle.VehicleID);
            }
            else
            {
                MessageBox.Show("Failed to save accident record.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void _LoadAccidents(int vehicleID = -1)
        {
            if (vehicleID != -1)
                dgvAccidents.DataSource = clsVehicleAccident.GetVehicleAccidents(vehicleID);
            else
                dgvAccidents.DataSource = clsVehicleAccident.GetAllAccidents();

            foreach (DataGridViewColumn col in dgvAccidents.Columns)
                col.Width = 145;

            if (dgvAccidents.Columns.Contains("AccidentID")) dgvAccidents.Columns["AccidentID"].Width = 90;
            if (dgvAccidents.Columns.Contains("SeverityLevel")) dgvAccidents.Columns["SeverityLevel"].Visible = false;
            if (dgvAccidents.Columns.Contains("Severity")) dgvAccidents.Columns["Severity"].Width = 185;
            if (dgvAccidents.Columns.Contains("Location")) dgvAccidents.Columns["Location"].Width = 180;
            if (dgvAccidents.Columns.Contains("Description")) dgvAccidents.Columns["Description"].Width = 260;
        }
    }
}