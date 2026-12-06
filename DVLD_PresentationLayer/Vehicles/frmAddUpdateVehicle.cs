using DVLD_BussnessLayer;
using DVLD_PresentationLayer.GlobalClasses;
using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace DVLD_PresentationLayer.Vehicles
{
    public partial class frmAddUpdateVehicle : Form
    {
        public enum enMode { AddNew = 0, Update = 1 }
        private enMode _mode = enMode.AddNew;

        private int _vehicleID = -1;
        private clsVehicle _vehicle;
        private clsPerson _selectedOwner;

        private readonly Action _onSavedCallback;

        private readonly Color _clrDarkCharcoal = Color.FromArgb(28, 34, 42);
        private readonly Color _clrWarmGold = Color.FromArgb(212, 163, 89);
        private readonly Color _clrIvoryBg = Color.FromArgb(247, 246, 242);

        private Label lblFormTitle;
        private TextBox txtOwnerSearch;
        private Button btnFindOwner;
        private Label lblOwnerNameVal;
        private Label lblOwnerNationalNoVal;
        private Label lblOwnerPhoneVal;

        // البطاقة 2: البيانات الأساسية الموجودة مسبقاً
        private TextBox txtPlateNumber;
        private TextBox txtChassisNumber;
        private TextBox txtMake;
        private TextBox txtModel;
        private NumericUpDown numYear;
        private TextBox txtColor;
        private ComboBox cmbFuelType;
        private ComboBox cmbLicenseClass;
        private CheckBox chkIsActive;

        // البطاقة 3: المواصفات الفنية والميكانيكية الجديدة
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

        public frmAddUpdateVehicle(Action onSavedCallback = null)
        {
            InitializeComponent();
            _mode = enMode.AddNew;
            _onSavedCallback = onSavedCallback;
            _BuildUI();
            _LoadLicenseClasses();
            _ResetDefaultValues();
        }

        public frmAddUpdateVehicle(int vehicleID, Action onSavedCallback = null)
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
            this.Padding = new Padding(8, 10, 12, 16);

            Panel pnlHeader = new Panel
            {
                Dock = DockStyle.Top,
                Height = 42,
                BackColor = Color.Transparent
            };

            lblFormTitle = new Label
            {
                Text = _mode == enMode.AddNew ? "Register New Vehicle" : $"Update Vehicle Info (ID: {_vehicleID})",
                Font = new Font("Segoe UI", 15F, FontStyle.Bold),
                ForeColor = _clrDarkCharcoal,
                Location = new Point(2, 4),
                AutoSize = true
            };
            pnlHeader.Controls.Add(lblFormTitle);

            // ==========================================
            // 1. بطاقة تعريف مالك المركبة
            // ==========================================
            Panel pnlOwner = new Panel
            {
                Dock = DockStyle.Top,
                Height = 132,
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };

            Label lblOwnerHeader = new Label
            {
                Text = "1. Vehicle Owner Identification",
                Font = new Font("Segoe UI", 10.5F, FontStyle.Bold),
                ForeColor = Color.FromArgb(166, 120, 46),
                Location = new Point(15, 10),
                AutoSize = true
            };
            pnlOwner.Controls.Add(lblOwnerHeader);

            Label lblSearchPrompt = new Label
            {
                Text = "Owner National No or Person ID:",
                Font = new Font("Segoe UI", 9.5F),
                ForeColor = _clrDarkCharcoal,
                Location = new Point(15, 45),
                AutoSize = true
            };
            pnlOwner.Controls.Add(lblSearchPrompt);

            txtOwnerSearch = new TextBox
            {
                Font = new Font("Segoe UI", 10F),
                Location = new Point(220, 42),
                Size = new Size(200, 27)
            };
            pnlOwner.Controls.Add(txtOwnerSearch);

            btnFindOwner = new Button
            {
                Text = "Find Owner",
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                BackColor = _clrDarkCharcoal,
                ForeColor = _clrWarmGold,
                FlatStyle = FlatStyle.Flat,
                Location = new Point(430, 41),
                Size = new Size(115, 29),
                Cursor = Cursors.Hand
            };
            btnFindOwner.FlatAppearance.BorderColor = _clrWarmGold;
            btnFindOwner.FlatAppearance.BorderSize = 1;
            btnFindOwner.Click += BtnFindOwner_Click;
            pnlOwner.Controls.Add(btnFindOwner);

            lblOwnerNameVal = _AddInfoField(pnlOwner, "Full Name:", "Not Selected", 15, 88, 340);
            lblOwnerNationalNoVal = _AddInfoField(pnlOwner, "National No:", "---", 380, 88, 210);
            lblOwnerPhoneVal = _AddInfoField(pnlOwner, "Phone:", "---", 610, 88, 220);

            Panel pnlSpacer1 = new Panel { Dock = DockStyle.Top, Height = 10, BackColor = Color.Transparent };

            // ==========================================
            // 2. بطاقة البيانات الأساسية والتسجيلية (بدون حذف أي حقل)
            // ==========================================
            Panel pnlSpecs = new Panel
            {
                Dock = DockStyle.Top,
                Height = 250,
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };

            Label lblSpecsHeader = new Label
            {
                Text = "2. Registration & Identity Specifications",
                Font = new Font("Segoe UI", 10.5F, FontStyle.Bold),
                ForeColor = Color.FromArgb(166, 120, 46),
                Location = new Point(15, 10),
                AutoSize = true
            };
            pnlSpecs.Controls.Add(lblSpecsHeader);

            txtPlateNumber = _AddTextInput(pnlSpecs, "Plate Number *:", 15, 45);
            txtChassisNumber = _AddTextInput(pnlSpecs, "Chassis Number (VIN) *:", 15, 90);
            txtMake = _AddTextInput(pnlSpecs, "Manufacturer (Make) *:", 15, 135);
            txtModel = _AddTextInput(pnlSpecs, "Model *:", 15, 180);

            numYear = _AddNumericInput(pnlSpecs, "Manufacture Year *:", 460, 45, 1970, DateTime.Now.Year + 1, DateTime.Now.Year);
            txtColor = _AddTextInput(pnlSpecs, "Color *:", 460, 90);

            cmbFuelType = _AddComboInput(pnlSpecs, "Fuel Type *:", 460, 135, new object[]
            {
                "Gasoline",
                "Diesel",
                "Hybrid",
                "Electric",
                "LPG / Gas"
            });
            cmbFuelType.SelectedIndexChanged += CmbFuelType_SelectedIndexChanged;

            cmbLicenseClass = _AddComboInput(pnlSpecs, "Required License Class *:", 460, 180, null);

            Panel pnlSpacer2 = new Panel { Dock = DockStyle.Top, Height = 10, BackColor = Color.Transparent };

            // ==========================================
            // 3. بطاقة المواصفات الفنية والميكانيكية والهيكلية الكاملة
            // ==========================================
            Panel pnlTech = new Panel
            {
                Dock = DockStyle.Top,
                Height = 365,
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };

            Label lblTechHeader = new Label
            {
                Text = "3. Mechanical, Engine & Structural Specifications",
                Font = new Font("Segoe UI", 10.5F, FontStyle.Bold),
                ForeColor = Color.FromArgb(166, 120, 46),
                Location = new Point(15, 10),
                AutoSize = true
            };
            pnlTech.Controls.Add(lblTechHeader);

            // العمود الأيسر (المواصفات الهيكلية + القير والدفع)
            cmbBodyType = _AddComboInput(pnlTech, "Body Type *:", 15, 45, new object[]
            {
                "Sedan", "SUV", "Hatchback", "Coupe", "Pickup", "Van / Minibus", "Truck", "Bus", "Motorcycle"
            });

            numDoors = _AddNumericInput(pnlTech, "Number of Doors *:", 15, 90, 0, 6, 4);
            numSeats = _AddNumericInput(pnlTech, "Seating Capacity *:", 15, 135, 1, 65, 5);

            cmbTransmission = _AddComboInput(pnlTech, "Transmission *:", 15, 180, new object[]
            {
                "Automatic", "Manual", "CVT", "Dual-Clutch (DCT)"
            });

            cmbDriveType = _AddComboInput(pnlTech, "Drive Type *:", 15, 225, new object[]
            {
                "FWD", "RWD", "AWD", "4WD"
            });

            numCurbWeight = _AddNumericInput(pnlTech, "Curb Weight (Kg) *:", 15, 270, 100, 35000, 1350);

            // العمود الأيمن (مواصفات المحرك والأداء والوقود)
            numEngineCC = _AddNumericInput(pnlTech, "Engine Capacity (CC) *:", 460, 45, 0, 12000, 1600);
            numEngineCC.Increment = 100;

            lblEngineLimitHint = new Label
            {
                Text = "Factory / Legal Limit: Standard Registration",
                Font = new Font("Segoe UI", 8F, FontStyle.Italic),
                ForeColor = Color.FromArgb(120, 113, 108),
                Location = new Point(635, 74),
                AutoSize = true
            };
            pnlTech.Controls.Add(lblEngineLimitHint);

            numCylinders = _AddNumericInput(pnlTech, "Cylinders Count *:", 460, 98, 0, 16, 4);
            numHorsepower = _AddNumericInput(pnlTech, "Horsepower (HP) *:", 460, 143, 10, 1500, 120);
            numTorque = _AddNumericInput(pnlTech, "Torque (Nm) *:", 460, 188, 15, 2500, 160);
            numFuelTank = _AddNumericInput(pnlTech, "Fuel Tank (Liters) *:", 460, 233, 0, 600, 55);

            // الحالة وأزرار الحفظ
            chkIsActive = new CheckBox
            {
                Text = "Vehicle Registration is Active",
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                ForeColor = _clrDarkCharcoal,
                Location = new Point(15, 320),
                Checked = true,
                AutoSize = true
            };
            pnlTech.Controls.Add(chkIsActive);

            btnSave = new Button
            {
                Text = _mode == enMode.AddNew ? "Save Vehicle" : "Update Vehicle",
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                BackColor = _clrDarkCharcoal,
                ForeColor = _clrWarmGold,
                FlatStyle = FlatStyle.Flat,
                Location = new Point(715, 314),
                Size = new Size(140, 36),
                Cursor = Cursors.Hand
            };
            btnSave.FlatAppearance.BorderColor = _clrWarmGold;
            btnSave.FlatAppearance.BorderSize = 1;
            btnSave.Click += BtnSave_Click;
            pnlTech.Controls.Add(btnSave);

            btnReset = new Button
            {
                Text = "Clear Form",
                Font = new Font("Segoe UI", 9.5F),
                BackColor = Color.White,
                ForeColor = _clrDarkCharcoal,
                FlatStyle = FlatStyle.Flat,
                Location = new Point(595, 314),
                Size = new Size(110, 36),
                Cursor = Cursors.Hand,
                Visible = (_mode == enMode.AddNew)
            };
            btnReset.FlatAppearance.BorderColor = Color.FromArgb(180, 175, 165);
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

        private void CmbFuelType_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbFuelType.SelectedItem == null) return;
            bool isElectric = cmbFuelType.SelectedItem.ToString().Equals("Electric", StringComparison.OrdinalIgnoreCase);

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

        private TextBox _AddTextInput(Panel parent, string labelText, int x, int y)
        {
            Label lbl = new Label
            {
                Text = labelText,
                Font = new Font("Segoe UI", 9.5F),
                ForeColor = _clrDarkCharcoal,
                Location = new Point(x, y + 3),
                AutoSize = true
            };
            TextBox txt = new TextBox
            {
                Font = new Font("Segoe UI", 10F),
                Location = new Point(x + 175, y),
                Size = new Size(220, 27)
            };
            parent.Controls.Add(lbl);
            parent.Controls.Add(txt);
            return txt;
        }

        private NumericUpDown _AddNumericInput(Panel parent, string labelText, int x, int y, decimal min, decimal max, decimal defaultVal)
        {
            Label lbl = new Label
            {
                Text = labelText,
                Font = new Font("Segoe UI", 9.5F),
                ForeColor = _clrDarkCharcoal,
                Location = new Point(x, y + 3),
                AutoSize = true
            };
            NumericUpDown num = new NumericUpDown
            {
                Font = new Font("Segoe UI", 10F),
                Location = new Point(x + 175, y),
                Size = new Size(220, 27),
                Minimum = min,
                Maximum = max,
                Value = defaultVal
            };
            parent.Controls.Add(lbl);
            parent.Controls.Add(num);
            return num;
        }

        private ComboBox _AddComboInput(Panel parent, string labelText, int x, int y, object[] items)
        {
            Label lbl = new Label
            {
                Text = labelText,
                Font = new Font("Segoe UI", 9.5F),
                ForeColor = _clrDarkCharcoal,
                Location = new Point(x, y + 3),
                AutoSize = true
            };
            ComboBox cmb = new ComboBox
            {
                Font = new Font("Segoe UI", 10F),
                Location = new Point(x + 175, y),
                Size = new Size(220, 28),
                DropDownStyle = ComboBoxStyle.DropDownList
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

        private Label _AddInfoField(Panel parent, string title, string initialVal, int x, int y, int maxWidth)
        {
            Label lblT = new Label
            {
                Text = title,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                ForeColor = Color.FromArgb(100, 100, 100),
                Location = new Point(x, y),
                AutoSize = true
            };
            Label lblV = new Label
            {
                Text = initialVal,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                ForeColor = _clrDarkCharcoal,
                Location = new Point(x + 85, y),
                MaximumSize = new Size(maxWidth - 85, 25),
                AutoSize = true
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
            lblOwnerNameVal.Text = "Not Selected";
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
                MessageBox.Show("Vehicle record was not found.", "Not Found", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
            cmbFuelType.SelectedItem = _vehicle.FuelType;
            cmbLicenseClass.SelectedValue = _vehicle.RequiredLicenseClassID;
            chkIsActive.Checked = _vehicle.IsActive;

            // تعبئة المواصفات الهيكلية والميكانيكية
            cmbBodyType.SelectedItem = _vehicle.BodyType;
            numDoors.Value = _vehicle.NumberOfDoors;
            numSeats.Value = _vehicle.SeatingCapacity;
            numEngineCC.Value = _vehicle.EngineCapacityCC;
            numCylinders.Value = _vehicle.CylindersCount;
            numHorsepower.Value = _vehicle.HorsepowerHP;
            numTorque.Value = _vehicle.TorqueNm;
            cmbTransmission.SelectedItem = _vehicle.TransmissionType;
            cmbDriveType.SelectedItem = _vehicle.DriveType;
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
                lblEngineLimitHint.Text = $"Legal Swap Limit: {minCC} — {maxCC} CC (Original: {_vehicle.OriginalEngineCC} CC)";
                lblEngineLimitHint.ForeColor = Color.FromArgb(166, 120, 46);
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
                MessageBox.Show("Please enter an Owner National No or Person ID.", "Input Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            clsPerson person = clsPerson.Find(query);
            if (person == null && int.TryParse(query, out int personID))
                person = clsPerson.Find(personID);

            if (person == null)
            {
                _selectedOwner = null;
                lblOwnerNameVal.Text = "Not Found";
                lblOwnerNationalNoVal.Text = "---";
                lblOwnerPhoneVal.Text = "---";
                MessageBox.Show("No person found matching the provided identifier.", "Owner Not Found", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
                MessageBox.Show("Please select a valid vehicle owner first.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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
                MessageBox.Show("Please fill in all required fields marked with (*).", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int excludeID = _mode == enMode.Update ? _vehicle.VehicleID : -1;

            if (clsVehicle.IsPlateNumberExist(plate, excludeID))
            {
                MessageBox.Show("This Plate Number is already registered to another vehicle.", "Duplicate Plate", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtPlateNumber.Focus();
                return;
            }

            if (clsVehicle.IsChassisNumberExist(chassis, excludeID))
            {
                MessageBox.Show("This Chassis Number (VIN) already exists in the system.", "Duplicate Chassis", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtChassisNumber.Focus();
                return;
            }

            // تعبئة البيانات الأساسية
            _vehicle.PlateNumber = plate;
            _vehicle.ChassisNumber = chassis;
            _vehicle.Make = make;
            _vehicle.Model = model;
            _vehicle.ManufactureYear = (int)numYear.Value;
            _vehicle.Color = color;
            _vehicle.FuelType = cmbFuelType.SelectedItem.ToString();
            _vehicle.RequiredLicenseClassID = Convert.ToInt32(cmbLicenseClass.SelectedValue);
            _vehicle.CurrentOwnerPersonID = _selectedOwner.PersonID;
            _vehicle.IsActive = chkIsActive.Checked;

            // تعبئة المواصفات الفنية والهيكلية
            _vehicle.BodyType = cmbBodyType.SelectedItem.ToString();
            _vehicle.NumberOfDoors = (int)numDoors.Value;
            _vehicle.SeatingCapacity = (int)numSeats.Value;
            _vehicle.EngineCapacityCC = (int)numEngineCC.Value;
            _vehicle.CylindersCount = (int)numCylinders.Value;
            _vehicle.HorsepowerHP = (int)numHorsepower.Value;
            _vehicle.TorqueNm = (int)numTorque.Value;
            _vehicle.TransmissionType = cmbTransmission.SelectedItem.ToString();
            _vehicle.DriveType = cmbDriveType.SelectedItem.ToString();
            _vehicle.FuelTankCapacityLiters = (int)numFuelTank.Value;
            _vehicle.CurbWeightKg = (int)numCurbWeight.Value;

            // فحص القيود الهندسية والقانونية قبل الحفظ في وضع التعديل
            if (_mode == enMode.Update)
            {
                if (!_vehicle.ValidateModificationLimits(out string limitError))
                {
                    MessageBox.Show(limitError, "Illegal Vehicle Modification Blocked", MessageBoxButtons.OK, MessageBoxIcon.Stop);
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
                lblFormTitle.Text = $"Update Vehicle Info (ID: {_vehicleID})";
                btnSave.Text = "Update Vehicle";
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
                    lblEngineLimitHint.Text = $"Legal Swap Limit: {minCC} — {maxCC} CC (Original: {_vehicle.OriginalEngineCC} CC)";
                }

                MessageBox.Show($"Vehicle saved successfully!\nVehicle ID: {_vehicle.VehicleID}", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                _onSavedCallback?.Invoke();
            }
            else
            {
                MessageBox.Show("Failed to save vehicle record.", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}