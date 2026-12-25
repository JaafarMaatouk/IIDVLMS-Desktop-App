using System; // مكتبة الأساس في .NET (توفّر Action وConvert وEventArgs)
using System.Data; // مكتبة DataTable لتخزين بيانات المركبات بالذاكرة وتنفيذ RowFilter
using System.Drawing; // مكتبة الألوان والخطوط والأحجام والإحداثيات (Color, Font, Point, Size)
using System.Windows.Forms; // مكتبة عناصر واجهات Windows Forms
using DVLD_BussnessLayer; // استيراد طبقة البزنس لاستدعاء clsVehicle

namespace DVLD_PresentationLayer.Vehicles // نطاق الأسماء الخاص بشاشات إدارة المركبات
{
    public partial class frmListVehicles : Form // شاشة دليل المركبات المسجّلة مع الفلترة والتعديل والحذف
    {
        private DataTable _dtVehicles; // يحتفظ بكل بيانات Vehicles_View في الذاكرة للفلترة السريعة دون إعادة استعلام SQL
        private readonly Action<int> _editVehicleCallback; // دالة Callback اختيارية تستقبل VehicleID وتفتح شاشة التعديل داخل الـ Dashboard
        private readonly Action _addVehicleCallback; // دالة Callback اختيارية بلا معاملات تفتح شاشة الإضافة داخل الـ Dashboard

        private ComboBox cmbFilterBy; // قائمة اختيار العمود المراد الفلترة فيه
        private TextBox txtFilterValue; // مربع نص البحث (يختفي تلقائياً عند اختيار None)
        private Button btnAddNew; // زر تسجيل مركبة جديدة
        private Button btnRefresh; // زر إعادة جلب البيانات من قاعدة البيانات
        private DataGridView dgvVehicles; // جدول عرض المركبات (29 عموداً)
        private Label lblRecordsCount; // عداد السجلات الظاهرة حالياً بعد التحميل أو الفلترة
        private ContextMenuStrip cmsVehicles; // قائمة الزر الأيمن عند النقر على صف في الجدول

        private readonly Color _clrDarkCharcoal = Color.FromArgb(28, 34, 42); // اللون الفحمي الداكن (readonly لأن FromArgb تُحسب وقت التشغيل ولا تقبل const)
        private readonly Color _clrWarmGold = Color.FromArgb(212, 163, 89); // اللون الذهبي الدافئ الأساسي للهوية
        private readonly Color _clrIvoryBg = Color.FromArgb(247, 246, 242); // لون الخلفية العاجي الفاتح

        public frmListVehicles(Action addVehicleCallback = null, Action<int> editVehicleCallback = null) // معاملات اختيارية لتعمل الشاشة مدمجة بالـ Dashboard أو مستقلة
        {
            InitializeComponent(); // تهيئة الفورم الأساسية المولّدة في Designer.cs
            _addVehicleCallback = addVehicleCallback; // حفظ دالة فتح الإضافة كحقل readonly
            _editVehicleCallback = editVehicleCallback; // حفظ دالة فتح التعديل كحقل readonly
            _BuildUI(); // بناء وتنسيق كل عناصر الشاشة برمجياً
            _LoadVehiclesData(); // تحميل قائمة المركبات فور فتح الشاشة
        }

        private void _BuildUI() // بناء هيكل الشاشة (شريط علوي + جدول + شريط سفلي)
        {
            this.BackColor = _clrIvoryBg; // ضبط لون الخلفية العاجي للفورم
            this.Padding = new Padding(8, 10, 12, 10); // هوامش داخلية تفصل العناصر عن حواف الفورم (يسار، أعلى، يمين، أسفل)

            // Top Header & Filter Bar
            Panel pnlTop = new Panel // شريط علوي يضم العنوان وأدوات الفلترة وأزرار الإضافة والتحديث
            {
                Dock = DockStyle.Top, // تثبيت الشريط بأعلى الشاشة بعرض كامل
                Height = 84, // ارتفاع الشريط
                BackColor = Color.Transparent // خلفية شفافة لتظهر خلفية الفورم العاجية
            };

            Label lblTitle = new Label // عنوان الشاشة الرئيسي
            {
                Text = "Registered Vehicles Directory", // نص العنوان
                Font = new Font("Segoe UI", 15F, FontStyle.Bold), // خط عريض بحجم 15
                ForeColor = _clrDarkCharcoal, // لون النص داكن
                Location = new Point(2, 4), // موقعه أعلى يسار الشريط
                AutoSize = true // تمدد تلقائي لمنع اقتصاص النص
            };
            pnlTop.Controls.Add(lblTitle); // إضافة العنوان للشريط العلوي

            Label lblFilter = new Label // نص "Filter By:" قبل القائمة المنسدلة
            {
                Text = "Filter By:", // نص التسمية
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold), // خط عريض بحجم 9.5
                ForeColor = _clrDarkCharcoal, // لون داكن
                Location = new Point(2, 47), // موقعه أسفل العنوان بمحاذاة القائمة (إزاحة عمودية لتوسيط النص)
                AutoSize = true // تمدد تلقائي
            };
            pnlTop.Controls.Add(lblFilter); // إضافة التسمية للشريط

            cmbFilterBy = new ComboBox // قائمة اختيار عمود البحث
            {
                Font = new Font("Segoe UI", 9.5F), // خط قياسي
                Location = new Point(72, 44), // موقعها يمين "Filter By:"
                Size = new Size(170, 26), // أبعاد القائمة
                DropDownStyle = ComboBoxStyle.DropDownList // يمنع كتابة نص حر ويجبر المستخدم على اختيار عنصر معتمد فقط
            };
            cmbFilterBy.Items.AddRange(new object[] // إضافة جميع خيارات البحث دفعة واحدة
            {
                "None", // بدون فلترة (يعرض كل المركبات)
                "Plate Number", // بحث برقم اللوحة
                "Chassis Number", // بحث برقم الشاصي (VIN)
                "Owner National No", // بحث بالرقم الوطني للمالك
                "Owner Full Name", // بحث باسم المالك الكامل
                "Manufacturer (Make)", // بحث بالشركة المصنّعة
                "Body Type", // بحث بنوع الهيكل
                "Fuel Type" // بحث بنوع الوقود
            });
            cmbFilterBy.SelectedIndex = 0; // تحديد "None" كخيار افتراضي
            cmbFilterBy.SelectedIndexChanged += (s, e) => // حدث يتنفذ كل ما غيّر المستخدم عمود الفلترة
            {
                txtFilterValue.Visible = cmbFilterBy.SelectedIndex != 0; // إظهار مربع النص فقط إذا لم يكن الخيار None
                txtFilterValue.Clear(); // مسح أي نص بحث قديم لمنع نتائج مفلترة غير مقصودة
                _ApplyFilter(); // إعادة تطبيق الفلترة (أو إلغاؤها إذا عاد لـ None)
            };
            pnlTop.Controls.Add(cmbFilterBy); // إضافة القائمة للشريط العلوي

            txtFilterValue = new TextBox // مربع كتابة نص البحث
            {
                Font = new Font("Segoe UI", 9.5F), // خط قياسي
                Location = new Point(250, 44), // موقعه يمين قائمة الفلترة
                Size = new Size(210, 26), // أبعاد المربع
                Visible = false // مخفي بالبداية لأن الخيار الافتراضي None
            };
            txtFilterValue.TextChanged += (s, e) => _ApplyFilter(); // فلترة فورية (Live Search) مع كل حرف يُكتب أو يُمسح
            pnlTop.Controls.Add(txtFilterValue); // إضافة مربع البحث للشريط العلوي

            btnAddNew = new Button // الزر الرئيسي لفتح شاشة تسجيل مركبة جديدة
            {
                Text = "+ Register Vehicle", // نص الزر
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold), // خط عريض
                BackColor = _clrDarkCharcoal, // خلفية فحمية داكنة
                ForeColor = _clrWarmGold, // نص ذهبي دافئ
                FlatStyle = FlatStyle.Flat, // نمط مسطح بدون بروز ويندوز
                Size = new Size(145, 32), // أبعاد الزر (موقعه يُحسب ديناميكياً في حدث Resize)
                Cursor = Cursors.Hand // مؤشر يد عند التمرير
            };
            btnAddNew.FlatAppearance.BorderColor = _clrWarmGold; // إطار ذهبي
            btnAddNew.FlatAppearance.BorderSize = 1; // سماكة الإطار 1 بكسل
            btnAddNew.Click += (s, e) => // حدث النقر على زر الإضافة
            {
                if (_addVehicleCallback != null) // إذا فُتحت القائمة داخل الـ Dashboard نستخدم الـ Callback لتظهر مدمجة بنفس اللوحة
                    _addVehicleCallback.Invoke(); // استدعاء دالة الانتقال لشاشة الإضافة بالـ Dashboard
                else // وإلا (لو فُتحت الشاشة بشكل مستقل) نفتحها كنافذة حوارية جديدة
                {
                    frmAddUpdateVehicle frm = new frmAddUpdateVehicle(_LoadVehiclesData); // تمرير _LoadVehiclesData كـ Callback لتحديث الجدول بعد الحفظ
                    frm.ShowDialog(); // عرضها كـ Modal (توقف التفاعل مع القائمة حتى تُغلق النافذة)
                }
            };
            pnlTop.Controls.Add(btnAddNew); // إضافة زر الإضافة للشريط العلوي

            btnRefresh = new Button // زر ثانوي أبيض لإعادة تحميل البيانات من SQL
            {
                Text = "Refresh", // نص الزر
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold), // خط عريض
                BackColor = Color.White, // خلفية بيضاء لتمييزه كإجراء ثانوي
                ForeColor = _clrDarkCharcoal, // نص داكن
                FlatStyle = FlatStyle.Flat, // نمط مسطح
                Size = new Size(90, 32), // أبعاد الزر (موقعه يُحسب بحدث Resize)
                Cursor = Cursors.Hand // مؤشر يد
            };
            btnRefresh.FlatAppearance.BorderColor = Color.FromArgb(180, 175, 165); // إطار رمادي ناعم
            btnRefresh.FlatAppearance.BorderSize = 1; // سماكة الإطار 1 بكسل
            btnRefresh.Click += (s, e) => _LoadVehiclesData(); // إعادة قراءة أحدث البيانات من قاعدة البيانات
            pnlTop.Controls.Add(btnRefresh); // إضافة زر التحديث للشريط العلوي

            pnlTop.Resize += (s, e) => // إعادة حساب موقع الزرين يدوياً كل ما تغيّر عرض الشاشة ليبقيا ملتصقين بأقصى اليمين
            {
                btnAddNew.Location = new Point(pnlTop.Width - btnAddNew.Width, 40); // تثبيت زر الإضافة على الحافة اليمنى تماماً
                btnRefresh.Location = new Point(btnAddNew.Left - btnRefresh.Width - 8, 40); // وضع زر التحديث يسار زر الإضافة بفاصل 8 بكسل
            };

            // Bottom Footer Bar
            Panel pnlBottom = new Panel // شريط سفلي لعرض عداد السجلات
            {
                Dock = DockStyle.Bottom, // تثبيته أسفل الشاشة بعرض كامل
                Height = 32, // ارتفاع الشريط
                BackColor = Color.Transparent // شفاف
            };

            lblRecordsCount = new Label // ليبل عدد السجلات الظاهرة
            {
                Text = "Total Records: 0", // نص ابتدائي يتحدث مباشرة بعد تحميل البيانات
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold), // خط عريض
                ForeColor = _clrDarkCharcoal, // لون داكن
                Location = new Point(2, 8), // موقعه يسار الشريط السفلي
                AutoSize = true // تمدد تلقائي
            };
            pnlBottom.Controls.Add(lblRecordsCount); // إضافة العداد للشريط السفلي

            // Context Menu (قائمة النقر بالزر الأيمن على الصفوف)
            cmsVehicles = new ContextMenuStrip(); // إنشاء القائمة المنبثقة
            ToolStripMenuItem mnuEdit = new ToolStripMenuItem("Edit Vehicle Info"); // خيار تعديل بيانات المركبة
            mnuEdit.Click += (s, e) => _EditSelectedVehicle(); // استدعاء دالة التعديل للصف المحدد

            ToolStripMenuItem mnuDelete = new ToolStripMenuItem("Delete Vehicle"); // خيار حذف المركبة
            mnuDelete.Click += (s, e) => _DeleteSelectedVehicle(); // استدعاء دالة الحذف للصف المحدد

            ToolStripMenuItem mnuRefresh = new ToolStripMenuItem("Refresh List"); // خيار تحديث القائمة
            mnuRefresh.Click += (s, e) => _LoadVehiclesData(); // استدعاء دالة إعادة تحميل الجدول

            cmsVehicles.Items.AddRange(new ToolStripItem[] { mnuEdit, mnuDelete, new ToolStripSeparator(), mnuRefresh }); // إضافة العناصر مع خط فاصل (Separator) قبل التحديث

            // DataGridView (جدول عرض السجلات)
            dgvVehicles = new DataGridView // إنشاء الجدول الرئيسي
            {
                Dock = DockStyle.Fill, // يشغل كامل المساحة المتبقية بين الشريط العلوي والسفلي
                BackgroundColor = Color.White, // خلفية الجدول بيضاء
                BorderStyle = BorderStyle.FixedSingle, // إطار مفرد رفيع حول الجدول
                AllowUserToAddRows = false, // إخفاء صف الإضافة الفارغ بأسفل الجدول
                AllowUserToDeleteRows = false, // منع حذف السجلات مباشرة عبر زر Delete من الكيبورد
                ReadOnly = true, // جعل الجدول للقراءة فقط لمنع تعديل الخلايا مباشرة
                SelectionMode = DataGridViewSelectionMode.FullRowSelect, // تحديد الصف بالكامل عند النقر على أي خلية فيه
                MultiSelect = false, // السماح بتحديد مركبة واحدة فقط بكل مرة
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None, // إيقاف ضغط الأعمدة الـ 29 لتظهر كاملة مع تمرير أفقي مريح
                ScrollBars = ScrollBars.Both, // تفعيل شريطَي التمرير الأفقي والعمودي معاً
                RowHeadersVisible = false, // إخفاء العمود الرمادي الجانبي أقصى اليسار لمظهر أنظف
                ContextMenuStrip = cmsVehicles, // ربط قائمة الزر الأيمن بالجدول
                Font = new Font("Segoe UI", 9.5F) // خط خلايا الجدول
            };
            dgvVehicles.ColumnHeadersDefaultCellStyle.BackColor = _clrDarkCharcoal; // خلفية داكنة لعناوين الأعمدة
            dgvVehicles.ColumnHeadersDefaultCellStyle.ForeColor = _clrWarmGold; // نص ذهبي لعناوين الأعمدة
            dgvVehicles.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold); // خط عريض للعناوين
            dgvVehicles.ColumnHeadersDefaultCellStyle.WrapMode = DataGridViewTriState.False; // منع التفاف عنوان العمود لأكثر من سطر
            dgvVehicles.DefaultCellStyle.WrapMode = DataGridViewTriState.False; // منع التفاف نص الخلايا للحفاظ على ارتفاع صف موحد
            dgvVehicles.DefaultCellStyle.SelectionBackColor = Color.FromArgb(236, 222, 196); // لون ذهبي فاتح لتظليل السطر المحدد
            dgvVehicles.DefaultCellStyle.SelectionForeColor = Color.Black; // نص أسود فوق التظليل الفاتح لوضوح القراءة
            dgvVehicles.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(250, 249, 246); // تلوين متناوب خفيف للأسطر لتسهيل القراءة
            dgvVehicles.EnableHeadersVisualStyles = false; // ضرورية لإلغاء سمة ويندوز والسماح بتطبيق ألوان العناوين المخصصة
            dgvVehicles.ColumnHeadersHeight = 38; // ارتفاع شريط عناوين الأعمدة
            dgvVehicles.RowTemplate.Height = 30; // ارتفاع كل صف بيانات
            dgvVehicles.DoubleClick += (s, e) => _EditSelectedVehicle(); // النقر المزدوج على أي صف يفتح شاشة تعديل المركبة مباشرة

            // ترتيب الإضافة مهم مع Dock: Fill يُضاف أولاً ليأخذ الباقي، وآخر عنصر Top يُرسم بالأعلى
            this.Controls.Add(dgvVehicles); // يملأ الفراغ المتبقي بالوسط
            this.Controls.Add(pnlBottom); // يثبت بأسفل الشاشة
            this.Controls.Add(pnlTop); // يثبت بأعلى الشاشة فوق الكل
        }

        public void _LoadVehiclesData() // public ليتمكن أي فورم آخر من استدعائها لتحديث القائمة بعد إضافة أو تعديل
        {
            _dtVehicles = clsVehicle.GetAllVehicles(); // جلب كافة أعمدة Vehicles_View من طبقة البزنس وتخزينها بالذاكرة
            dgvVehicles.DataSource = _dtVehicles; // ربط DataTable بالجدول لتوليد الأعمدة والصفوف تلقائياً
            _FormatGridColumns(); // تنسيق عناوين الأعمدة وعروضها بعد توليدها
            lblRecordsCount.Text = $"Total Records: {dgvVehicles.Rows.Count}"; // تحديث العداد بعدد الصفوف الفعلي المعروض
        }

        private void _FormatGridColumns() // ضبط الأسماء الودية وعروض الـ 29 عموداً القادمة من Vehicles_View
        {
            if (dgvVehicles.Columns.Count == 0) return; // خروج آمن بحال عدم وجود أعمدة مولّدة بعد

            _SetColumn("VehicleID", "ID", 60); // رقم المركبة المعرّف
            _SetColumn("PlateNumber", "Plate Number", 130); // رقم اللوحة
            _SetColumn("ChassisNumber", "Chassis Number (VIN)", 190); // رقم الشاصي / VIN
            _SetColumn("Make", "Manufacturer", 125); // الشركة المصنّعة
            _SetColumn("Model", "Model", 125); // الطراز / الموديل
            _SetColumn("ManufactureYear", "Year", 75); // سنة الصنع
            _SetColumn("Color", "Color", 95); // اللون
            _SetColumn("BodyType", "Body Type", 110); // نوع الهيكل
            _SetColumn("NumberOfDoors", "Doors", 65); // عدد الأبواب
            _SetColumn("SeatingCapacity", "Seats", 65); // عدد المقاعد
            _SetColumn("EngineCapacityCC", "Engine (CC)", 105); // سعة المحرك بالـ CC
            _SetColumn("CylindersCount", "Cylinders", 85); // عدد الأسطوانات
            _SetColumn("HorsepowerHP", "Power (HP)", 95); // القدرة الحصانية
            _SetColumn("TorqueNm", "Torque (Nm)", 100); // عزم الدوران
            _SetColumn("FuelType", "Fuel Type", 100); // نوع الوقود
            _SetColumn("FuelTankCapacityLiters", "Tank (L)", 80); // سعة خزان الوقود باللتر
            _SetColumn("TransmissionType", "Transmission", 115); // نوع ناقل الحركة (القير)
            _SetColumn("DriveType", "Drive", 75); // نظام الدفع
            _SetColumn("CurbWeightKg", "Weight (Kg)", 95); // الوزن الفارغ بالكغ
            _SetColumn("RequiredLicenseClass", "Required License Class", 240); // اسم فئة الرخصة المطلوبة للقيادة
            _SetColumn("OwnerNationalNo", "Owner National No", 150); // الرقم الوطني للمالك الحالي
            _SetColumn("OwnerFullName", "Current Owner Full Name", 230); // الاسم الكامل للمالك الحالي
            _SetColumn("RegistrationDate", "Registration Date", 145); // تاريخ تسجيل المركبة
            _SetColumn("IsActive", "Active", 75); // هل المركبة فعالة أم مشطوبة
            _SetColumn("IsDetained", "Detained", 85); // هل المركبة محجوزة حالياً
            _SetColumn("UnpaidViolationsCount", "Unpaid Violations", 135); // عدد المخالفات غير المسددة
            _SetColumn("AccidentsCount", "Accidents", 90); // إجمالي عدد الحوادث المسجلة
            _SetColumn("LastRecordedMileage", "Last Mileage (KM)", 140); // آخر قراءة عداد مسافة مسجّلة بالفحص الفني
            _SetColumn("IsOdometerTampered", "Odometer Tampered", 145); // مؤشر الاشتباه بالتلاعب بعداد المسافة
        }

        private void _SetColumn(string colName, string headerText, int width) // دالة مساعدة تمنع تكرار الفحص وتضبط كل عمود بأمان
        {
            if (dgvVehicles.Columns.Contains(colName)) // التأكد من وجود العمود أولاً حتى لا يرمي خطأ إذا تغيّر اسم عمود بالاستعلام
            {
                dgvVehicles.Columns[colName].HeaderText = headerText; // استبدال الاسم البرمجي بعنوان واضح للمستخدم
                dgvVehicles.Columns[colName].Width = width; // تحديد عرض العمود بالبكسل
            }
        }

        private void _ApplyFilter() // تصفية البيانات محلياً في الذاكرة عبر RowFilter دون إعادة الاتصال بـ SQL
        {
            if (_dtVehicles == null) return; // خروج آمن قبل تحميل الجدول لأول مرة

            string filterColumn = ""; // ربط النص الظاهر في القائمة المنسدلة باسم العمود الفعلي داخل DataTable
            switch (cmbFilterBy.SelectedItem.ToString()) // فحص العنصر المختار حالياً
            {
                case "Plate Number": filterColumn = "PlateNumber"; break; // مطابقة عمود رقم اللوحة
                case "Chassis Number": filterColumn = "ChassisNumber"; break; // مطابقة عمود رقم الشاصي
                case "Owner National No": filterColumn = "OwnerNationalNo"; break; // مطابقة عمود الرقم الوطني للمالك
                case "Owner Full Name": filterColumn = "OwnerFullName"; break; // مطابقة عمود اسم المالك الكامل
                case "Manufacturer (Make)": filterColumn = "Make"; break; // مطابقة عمود الشركة المصنّعة
                case "Body Type": filterColumn = "BodyType"; break; // مطابقة عمود نوع الهيكل
                case "Fuel Type": filterColumn = "FuelType"; break; // مطابقة عمود نوع الوقود
            }

            string val = txtFilterValue.Text.Trim().Replace("'", "''"); // مضاعفة الاقتباس المفرد لمنع خطأ صياغة (Syntax Error) داخل تعبير RowFilter
            if (string.IsNullOrEmpty(filterColumn) || string.IsNullOrEmpty(val)) // لو الخيار None أو مربع البحث فارغ
                _dtVehicles.DefaultView.RowFilter = ""; // إلغاء الفلتر وعرض كل السجلات
            else
                _dtVehicles.DefaultView.RowFilter = $"{filterColumn} LIKE '%{val}%'"; // بحث جزئي يطابق النص أينما ورد داخل العمود

            lblRecordsCount.Text = $"Total Records: {dgvVehicles.Rows.Count}"; // تحديث العداد بعدد السجلات المطابقة بعد الفلترة
        }

        private void _EditSelectedVehicle() // فتح شاشة تعديل المركبة المحددة حالياً بالجدول
        {
            if (dgvVehicles.CurrentRow == null) return; // خروج آمن لو لم يكن هناك صف محدد
            int vehicleID = Convert.ToInt32(dgvVehicles.CurrentRow.Cells["VehicleID"].Value); // قراءة VehicleID من الخلية وتحويله لـ int

            if (_editVehicleCallback != null) // إذا فُتحت القائمة داخل الـ Dashboard نمرر المعرّف للـ Callback لتفتح مدمجة
                _editVehicleCallback.Invoke(vehicleID); // استدعاء دالة فتح شاشة التعديل بالـ Dashboard
            else // وإلا نفتح نافذة التعديل بشكل مستقل كـ Modal
            {
                frmAddUpdateVehicle frm = new frmAddUpdateVehicle(vehicleID, _LoadVehiclesData); // تمرير المعرّف + دالة التحديث
                frm.ShowDialog(); // عرض النافذة حتى تُغلق
            }
        }

        private void _DeleteSelectedVehicle() // حذف المركبة المحددة بعد تأكيد صريح من المستخدم
        {
            if (dgvVehicles.CurrentRow == null) return; // خروج آمن بحال عدم تحديد أي صف
            int vehicleID = Convert.ToInt32(dgvVehicles.CurrentRow.Cells["VehicleID"].Value); // قراءة معرّف المركبة
            string plate = dgvVehicles.CurrentRow.Cells["PlateNumber"].Value.ToString(); // قراءة رقم اللوحة لعرضه برسالة التأكيد

            DialogResult confirm = MessageBox.Show( // إظهار رسالة تأكيد نعم/لا لمنع الحذف غير المقصود
                $"Are you sure you want to delete vehicle [{plate}]?", // نص السؤال مع رقم اللوحة
                "Confirm Deletion", // عنوان الرسالة
                MessageBoxButtons.YesNo, // خيارات نعم/لا
                MessageBoxIcon.Question); // أيقونة سؤال

            if (confirm == DialogResult.Yes) // لا يتم تنفيذ الحذف إلا إذا اختار الموظف Yes
            {
                if (clsVehicle.DeleteVehicle(vehicleID)) // محاولة حذف المركبة من قاعدة البيانات عبر طبقة البزنس
                {
                    MessageBox.Show("Vehicle deleted successfully.", "Deleted", MessageBoxButtons.OK, MessageBoxIcon.Information); // إبلاغ بنجاح الحذف
                    _LoadVehiclesData(); // تحديث الجدول والعداد بعد الحذف
                }
                else // غالباً يفشل بسبب قيود المفتاح الأجنبي (وجود سجلات ملكية أو فحوص أو مخالفات مرتبطة)
                {
                    MessageBox.Show("Cannot delete this vehicle because it has linked ownership, inspection, or violation records.", "Deletion Restricted", MessageBoxButtons.OK, MessageBoxIcon.Warning); // توضيح سبب المنع
                }
            }
        }
    }
}