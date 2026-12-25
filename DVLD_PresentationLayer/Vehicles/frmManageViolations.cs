using DVLD_BussnessLayer; // استدعاء طبقة الأعمال للوصول إلى كلاسات المخالفات والمركبات والسائقين
using DVLD_PresentationLayer.GlobalClasses; // استدعاء الكلاسات العامة مثل المستخدم الحالي
using System; // استدعاء الأنواع الأساسية مثل DateTime و Type
using System.Data; // استدعاء DataTable و DataColumn و DataRow
using System.Drawing; // استدعاء Color و Font و Point و Size للتصميم
using System.Windows.Forms; // استدعاء أدوات WinForms لبناء الشاشة

namespace DVLD_PresentationLayer.Vehicles // نطاق الأسماء الخاص بشاشات إدارة المركبات
{
    public partial class frmManageViolations : Form // شاشة إصدار المخالفات المرورية ومتابعتها وتسديد الغرامات
    {
        private clsVehicle _selectedVehicle; // يحفظ كائن المركبة المختارة لإصدار مخالفة بحقها
        private DataTable _dtViolations; // يحفظ جدول المخالفات في الذاكرة لتسهيل التصفية دون إعادة طلب قاعدة البيانات

        private readonly Color _clrDarkCharcoal = Color.FromArgb(28, 34, 42); // readonly لأن FromArgb تُحسب وقت التشغيل ولا تقبل const
        private readonly Color _clrWarmGold = Color.FromArgb(212, 163, 89); // اللون الذهبي الأساسي للهوية البصرية
        private readonly Color _clrDeepGold = Color.FromArgb(166, 120, 46); // ذهبي أغمق لوضوح العناوين فوق الخلفية البيضاء
        private readonly Color _clrIvoryBg = Color.FromArgb(247, 246, 242); // لون الخلفية العاجي الفاتح للفورم

        private TextBox txtPlateSearch; // مربع إدخال رقم اللوحة للبحث عن المركبة
        private Button btnFindVehicle; // زر البحث عن المركبة
        private Label lblVehicleVal; // يعرض ملخص المركبة المختارة واسم مالكها

        private ComboBox cmbViolationType; // قائمة أنواع المخالفات المعتمدة
        private TextBox txtLocation; // حقل موقع حدوث المخالفة (إجباري)
        private NumericUpDown numFineAmount; // أداة رقمية لضبط قيمة الغرامة ومنع الإدخال النصي أو السالب
        private TextBox txtNotes; // حقل ملاحظات إضافية (اختياري)
        private Button btnIssueViolation; // زر إصدار وحفظ المخالفة الجديدة

        private ComboBox cmbStatusFilter; // قائمة لتصفية العرض (الكل / غير مدفوعة / مدفوعة)
        private Button btnPaySelected; // زر تسديد المخالفة المحددة بالجدول
        private Button btnRefresh; // زر تحديث البيانات من قاعدة البيانات
        private DataGridView dgvViolations; // جدول عرض سجل المخالفات المرورية
        private ContextMenuStrip cmsViolations; // قائمة النقر بالزر الأيمن فوق صفوف الجدول

        public frmManageViolations() // باني الشاشة (Constructor)
        {
            InitializeComponent(); // تهيئة الفورم الأساسية المولّدة تلقائياً بملف Designer.cs
            _BuildUI(); // بناء وتنسيق كامل عناصر الشاشة برمجياً
            _LoadViolations(); // تحميل جدول جميع المخالفات فور فتح الشاشة
        }

        private void _BuildUI() // دالة بناء عناصر الشاشة وتوزيعها برمجياً
        {
            this.BackColor = _clrIvoryBg; // تطبيق لون الخلفية العاجي العام
            this.Padding = new Padding(8, 10, 12, 10); // هوامش داخلية حول محتوى الشاشة

            Panel pnlTitle = new Panel { Dock = DockStyle.Top, Height = 38, BackColor = Color.Transparent }; // حاوية شفافة لعنوان الشاشة بالأعلى
            Label lblTitle = new Label // عنوان الشاشة الرئيسي
            {
                Text = "Traffic Violations & Fines Management", // نص العنوان
                Font = new Font("Segoe UI", 14.5F, FontStyle.Bold), // خط كبير وعريض للعنوان
                ForeColor = _clrDarkCharcoal, // لون داكن واضح فوق الخلفية العاجية
                Location = new Point(2, 4), // موضع العنوان داخل حاويته
                AutoSize = true // ملاءمة حجم التسمية مع طول النص
            };
            pnlTitle.Controls.Add(lblTitle); // إضافة العنوان إلى لوحته

            // Issue Violation Card
            Panel pnlIssue = new Panel // البطاقة العلوية لإدخال وإصدار مخالفة جديدة
            {
                Dock = DockStyle.Top, // تثبيت البطاقة أسفل العنوان بعرض كامل
                Height = 165, // ارتفاع ثابت للبطاقة
                BackColor = Color.White, // خلفية بيضاء لإبراز البطاقة
                BorderStyle = BorderStyle.FixedSingle // إطار رفيع يميّز البطاقة عن الفورم
            };

            Label lblHdr = new Label // عنوان البطاقة العلوية
            {
                Text = "Issue New Traffic Violation", // نص عنوان قسم الإصدار
                Font = new Font("Segoe UI", 10F, FontStyle.Bold), // خط عريض متوسط
                ForeColor = _clrDeepGold, // ذهبي داكن للوضوح فوق الخلفية البيضاء
                Location = new Point(14, 10), // موضع العنوان أعلى اليسار
                AutoSize = true // ملاءمة الحجم للنص
            };
            pnlIssue.Controls.Add(lblHdr); // إضافة العنوان للبطاقة

            Label lblPlate = new Label { Text = "Plate Number *:", Font = new Font("Segoe UI", 9.5F), Location = new Point(14, 40), AutoSize = true }; // علامة * تشير إلى أن الحقل إجباري
            txtPlateSearch = new TextBox { Font = new Font("Segoe UI", 9.5F), Location = new Point(120, 37), Size = new Size(150, 26) }; // مربع إدخال رقم اللوحة
            btnFindVehicle = _CreateGoldButton("Find", 278, 36, 75, BtnFindVehicle_Click); // إنشاء زر البحث وربطه بحدث النقر

            lblVehicleVal = new Label // تسمية عرض بيانات المركبة والمالك
            {
                Text = "Vehicle: Not Selected", // حالة ابتدائية قبل البحث
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold), // خط عريض لإبراز اسم المركبة
                ForeColor = _clrDarkCharcoal, // لون نص داكن
                Location = new Point(370, 40), // موضع التسمية بجانب زر البحث
                AutoSize = true // تمدد تلقائي للنص
            };

            Label lblType = new Label { Text = "Violation Type *:", Font = new Font("Segoe UI", 9.5F), Location = new Point(14, 80), AutoSize = true }; // تسمية قائمة نوع المخالفة
            cmbViolationType = new ComboBox { Font = new Font("Segoe UI", 9.5F), Location = new Point(120, 77), Size = new Size(233, 26), DropDownStyle = ComboBoxStyle.DropDownList }; // DropDownList يمنع المستخدم من كتابة نص حر خارج القائمة
            cmbViolationType.Items.AddRange(new object[] // تعبئة أنواع المخالفات المعتمدة دفعة واحدة
            {
                "Speeding Violation", // مخالفة سرعة
                "Red Light Crossing", // قطع إشارة حمراء
                "Illegal Parking", // وقوف مخالف
                "Expired Technical Inspection", // فحص فني منتهي الصلاحية
                "Driving Without Seatbelt", // قيادة بدون حزام أمان
                "Reckless Driving", // قيادة متهورة
                "Other Traffic Offense" // مخالفة مرورية أخرى
            });
            cmbViolationType.SelectedIndex = 0; // اختيار أول نوع افتراضياً لتجنب بقاء القائمة فارغة (null)

            Label lblLoc = new Label { Text = "Location *:", Font = new Font("Segoe UI", 9.5F), Location = new Point(370, 80), AutoSize = true }; // تسمية حقل الموقع الإجباري
            txtLocation = new TextBox { Font = new Font("Segoe UI", 9.5F), Location = new Point(445, 77), Size = new Size(215, 26) }; // مربع نص موقع المخالفة

            Label lblFine = new Label { Text = "Fine ($):", Font = new Font("Segoe UI", 9.5F), Location = new Point(680, 80), AutoSize = true }; // تسمية حقل قيمة الغرامة
            numFineAmount = new NumericUpDown { Font = new Font("Segoe UI", 9.5F), Location = new Point(740, 77), Size = new Size(130, 26), DecimalPlaces = 2, Minimum = 1, Maximum = 100000, Value = 100 }; // خانتان عشريتان وحد أدنى 1 لمنع الغرامة الصفرية أو السالبة

            Label lblNotes = new Label { Text = "Notes:", Font = new Font("Segoe UI", 9.5F), Location = new Point(14, 120), AutoSize = true }; // تسمية حقل الملاحظات
            txtNotes = new TextBox { Font = new Font("Segoe UI", 9.5F), Location = new Point(120, 117), Size = new Size(540, 26) }; // مربع نص عريض للملاحظات

            btnIssueViolation = _CreateGoldButton("Issue Violation", 680, 115, 190, BtnIssueViolation_Click); // إنشاء زر إصدار المخالفة وربطه بحدث النقر
            btnIssueViolation.Height = 32; // زيادة ارتفاع الزر لإبراز الإجراء الرئيسي بالبطاقة

            pnlIssue.Controls.AddRange(new Control[] { lblPlate, txtPlateSearch, btnFindVehicle, lblVehicleVal, lblType, cmbViolationType, lblLoc, txtLocation, lblFine, numFineAmount, lblNotes, txtNotes, btnIssueViolation }); // إضافة جميع عناصر البطاقة دفعة واحدة

            // Filter & Pay Toolbar
            Panel pnlBar = new Panel { Dock = DockStyle.Top, Height = 46, BackColor = Color.Transparent }; // شريط أدوات التصفية والدفع والتحديث فوق الجدول

            Label lblFilter = new Label { Text = "Show:", Font = new Font("Segoe UI", 9.5F, FontStyle.Bold), Location = new Point(2, 14), AutoSize = true }; // تسمية قائمة التصفية
            cmbStatusFilter = new ComboBox { Font = new Font("Segoe UI", 9.5F), Location = new Point(55, 11), Size = new Size(175, 26), DropDownStyle = ComboBoxStyle.DropDownList }; // قائمة منسدلة للقراءة فقط لتحديد الفلتر
            cmbStatusFilter.Items.AddRange(new object[] { "All Violations", "Unpaid Violations Only", "Paid Violations Only" }); // تعبئة خيارات الفلترة الثلاثة
            cmbStatusFilter.SelectedIndex = 0; // عرض كل المخالفات افتراضياً
            cmbStatusFilter.SelectedIndexChanged += (s, e) => _ApplyFilter(); // تطبيق الفلتر فوراً بمجرد تغيير الاختيار

            btnPaySelected = _CreateGoldButton("Pay Selected Violation", 250, 9, 195, (s, e) => _PaySelectedViolation()); // إنشاء زر دفع المخالفة المحددة وربطه بالدالة
            btnPaySelected.Height = 30; // ضبط ارتفاع الزر

            btnRefresh = new Button // زر تحديث بخلفية بيضاء لتمييزه كإجراء ثانوي عن الزر الذهبي
            {
                Text = "Refresh", // نص الزر
                Font = new Font("Segoe UI", 9F, FontStyle.Bold), // خط عريض متناسق مع الأزرار
                BackColor = Color.White, // خلفية بيضاء لإبراز كونه ثانوياً
                ForeColor = _clrDarkCharcoal, // نص داكن واضح
                FlatStyle = FlatStyle.Flat, // تصميم مسطح
                Location = new Point(455, 9), // موضع الزر بجانب زر الدفع
                Size = new Size(95, 30), // أبعاد الزر مطابقة لارتفاع زر الدفع
                Cursor = Cursors.Hand // تغيير مؤشر الماوس إلى يد
            };
            btnRefresh.FlatAppearance.BorderColor = Color.Gray; // إطار رمادي للزر الثانوي
            btnRefresh.FlatAppearance.BorderSize = 1; // سماكة الإطار 1 بكسل
            btnRefresh.Click += (s, e) => _LoadViolations(); // إعادة جلب أحدث البيانات من قاعدة البيانات

            pnlBar.Controls.AddRange(new Control[] { lblFilter, cmbStatusFilter, btnPaySelected, btnRefresh }); // إضافة عناصر شريط الأدوات دفعة واحدة

            // Context Menu
            cmsViolations = new ContextMenuStrip(); // إنشاء قائمة سياقية تتيح الدفع بالزر الأيمن على السطر
            ToolStripMenuItem mnuPay = new ToolStripMenuItem("Pay Selected Violation"); // خيار الدفع داخل القائمة السياقية
            mnuPay.Click += (s, e) => _PaySelectedViolation(); // تعيد استخدام نفس دالة الزر لمنع تكرار المنطق
            cmsViolations.Items.Add(mnuPay); // إضافة الخيار إلى القائمة السياقية

            dgvViolations = _CreateStyledGrid(); // بناء الجدول بالتنسيق الموحّد
            dgvViolations.ContextMenuStrip = cmsViolations; // ربط القائمة السياقية بالجدول

            this.Controls.Add(dgvViolations); // يُضاف Fill أولاً ليملأ فقط ما تبقى بعد عناصر Top
            this.Controls.Add(pnlBar); // WinForms يطبق ترتيب Dock بالعكس (من آخر عنصر مضاف للأول)
            this.Controls.Add(pnlIssue); // إضافة بطاقة إصدار المخالفة فوق شريط الأدوات
            this.Controls.Add(pnlTitle); // آخر عنصر Top مضاف يظهر بأعلى الشاشة
        }

        private Button _CreateGoldButton(string text, int x, int y, int width, EventHandler onClick) // دالة مساعدة لبناء أزرار ذهبية موحّدة وتمرير حدث الضغط
        {
            Button btn = new Button // إنشاء كائن زر جديد
            {
                Text = text, // تعيين النص الظاهر
                Font = new Font("Segoe UI", 9F, FontStyle.Bold), // خط عريض موحّد
                BackColor = _clrDarkCharcoal, // خلفية داكنة
                ForeColor = _clrWarmGold, // نص ذهبي
                FlatStyle = FlatStyle.Flat, // نمط مسطح عصري
                Location = new Point(x, y), // موقع الزر
                Size = new Size(width, 28), // عرض مخصص وارتفاع 28 بكسل
                Cursor = Cursors.Hand // مؤشر يد عند التمرير
            };
            btn.FlatAppearance.BorderColor = _clrWarmGold; // لون الإطار الذهبي
            btn.FlatAppearance.BorderSize = 1; // سماكة الإطار 1 بكسل
            btn.Click += onClick; // ربط حدث النقر بالدالة المُمرّرة
            return btn; // إرجاع الزر الجاهز
        }

        private DataGridView _CreateStyledGrid() // تجهيز جدول عرض موحد للقراءة فقط
        {
            DataGridView dgv = new DataGridView // إنشاء كائن الجدول
            {
                Dock = DockStyle.Fill, // يشغل كامل المساحة السفلية المتبقية
                BackgroundColor = Color.White, // خلفية بيضاء للجدول
                BorderStyle = BorderStyle.FixedSingle, // إطار رفيع حول الجدول
                AllowUserToAddRows = false, // إخفاء صف الإضافة الفارغ بأسفل الجدول
                AllowUserToDeleteRows = false, // منع الحذف بزر Delete
                ReadOnly = true, // منع تعديل الخلايا مباشرة داخل الجدول
                SelectionMode = DataGridViewSelectionMode.FullRowSelect, // تحديد الصف كاملاً عند النقر
                MultiSelect = false, // منع تحديد أكثر من مخالفة معاً أثناء عملية الدفع
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None, // إيقاف ضغط الأعمدة لتفعيل التمرير الأفقي بالعرض المحدد
                ScrollBars = ScrollBars.Both, // تفعيل التمرير الأفقي والعمودي
                RowHeadersVisible = false, // إخفاء عمود الترويسة الجانبي
                Font = new Font("Segoe UI", 9F) // خط موحّد للخلايا
            };
            dgv.ColumnHeadersDefaultCellStyle.BackColor = _clrDarkCharcoal; // خلفية داكنة لعناوين الأعمدة
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = _clrWarmGold; // نص ذهبي لعناوين الأعمدة
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold); // خط عريض لعناوين الأعمدة
            dgv.ColumnHeadersDefaultCellStyle.WrapMode = DataGridViewTriState.False; // منع التفاف عنوان العمود
            dgv.DefaultCellStyle.WrapMode = DataGridViewTriState.False; // منع التفاف نص الخلايا
            dgv.DefaultCellStyle.SelectionBackColor = Color.FromArgb(236, 222, 196); // لون ذهبي فاتح للصف المحدد
            dgv.DefaultCellStyle.SelectionForeColor = Color.Black; // نص أسود فوق التظليل الفاتح
            dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(250, 249, 246); // تلوين متناوب للأسطر
            dgv.EnableHeadersVisualStyles = false; // ضرورية لتطبيق ألوان الترويسة المخصصة بدل سمة النظام
            dgv.ColumnHeadersHeight = 34; // ارتفاع شريط عناوين الأعمدة
            dgv.RowTemplate.Height = 28; // ارتفاع كل سطر بيانات
            return dgv; // إرجاع الجدول المنسّق
        }

        private clsVehicle _FindVehicleByPlate(string plate) // البحث عن المركبة عبر رقم اللوحة وإرجاع كائنها الكامل
        {
            DataTable dt = clsVehicle.GetAllVehicles(); // جلب جدول كل المركبات من طبقة البزنس
            foreach (DataRow row in dt.Rows) // فحص صفوف الجدول صفاً تلو الآخر
            {
                if (row["PlateNumber"].ToString().Equals(plate, StringComparison.OrdinalIgnoreCase)) // مقارنة غير حساسة لحالة الأحرف (a == A)
                    return clsVehicle.Find(Convert.ToInt32(row["VehicleID"])); // تحويل المعرّف لـ int وتحميل كامل بيانات المركبة
            }
            return null; // إرجاع null عند عدم وجود تطابق
        }

        private void BtnFindVehicle_Click(object sender, EventArgs e) // حدث البحث عن المركبة قبل إصدار المخالفة
        {
            string plate = txtPlateSearch.Text.Trim(); // إزالة المسافات الزائدة من طرفي رقم اللوحة
            if (string.IsNullOrEmpty(plate)) // Guard Clause لمنع البحث بقيمة فارغة
            {
                MessageBox.Show("Please enter a Plate Number.", "Input Required", MessageBoxButtons.OK, MessageBoxIcon.Warning); // تنبيه لإدخال رقم اللوحة
                return; // خروج مبكر
            }

            _selectedVehicle = _FindVehicleByPlate(plate); // البحث عن المركبة وحفظها في حقل الكلاس
            if (_selectedVehicle == null) // في حال عدم العثور على المركبة
            {
                lblVehicleVal.Text = "Vehicle: Not Found"; // تحديث النص لعدم العثور
                MessageBox.Show("Vehicle not found.", "Not Found", MessageBoxButtons.OK, MessageBoxIcon.Error); // رسالة خطأ للمستخدم
                return; // خروج مبكر
            }

            clsPerson owner = _selectedVehicle.OwnerInfo; // جلب بيانات المالك الحالي المرتبط بالمركبة
            string ownerName = owner != null ? $"{owner.FirstName} {owner.LastName}" : "Unknown"; // حماية من Null بحال تعذر جلب المالك
            lblVehicleVal.Text = $"Vehicle: {_selectedVehicle.PlateNumber} ({_selectedVehicle.Make} {_selectedVehicle.Model}) | Owner: {ownerName}"; // عرض ملخص المركبة واسم مالكها
        }

        private void BtnIssueViolation_Click(object sender, EventArgs e) // حدث إصدار مخالفة مرورية جديدة
        {
            if (_selectedVehicle == null) // لا يمكن إصدار مخالفة دون اختيار مركبة أولاً
            {
                MessageBox.Show("Please select a vehicle first.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning); // تحذير لاختيار مركبة
                return; // إيقاف العملية
            }

            if (string.IsNullOrWhiteSpace(txtLocation.Text)) // منع إدخال موقع فارغ أو مسافات فقط
            {
                MessageBox.Show("Please enter the violation location.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning); // تحذير لإدخال الموقع
                return; // إيقاف العملية
            }

            clsDriver ownerDriver = clsDriver.FindByPersonID(_selectedVehicle.CurrentOwnerPersonID); // محاولة جلب سجل السائق للمالك إن كان مسجلاً كسائق

            clsTrafficViolation violation = new clsTrafficViolation // إنشاء كائن المخالفة الجديدة وتعبئة خصائصه بـ Object Initializer
            {
                VehicleID = _selectedVehicle.VehicleID, // ربط المخالفة بمعرّف المركبة
                DriverID = ownerDriver != null ? (int?)ownerDriver.DriverID : null, // (int?) ضرورية لقبول null في حال لم يكن المالك سائقاً مسجلاً
                ViolationDate = DateTime.Now, // توثيق تاريخ ووقت إصدار المخالفة لحظة التسجيل
                ViolationType = cmbViolationType.SelectedItem.ToString(), // حفظ نص نوع المخالفة المختار
                Location = txtLocation.Text.Trim(), // حفظ موقع المخالفة بعد قص المسافات
                FineAmount = numFineAmount.Value, // قيمة الغرامة من نوع decimal
                IsPaid = false, // كل مخالفة جديدة تبدأ غير مدفوعة
                Notes = txtNotes.Text.Trim(), // حفظ الملاحظات الاختيارية بعد قص المسافات
                CreatedByUserID = clsGlobal.CurrentUser != null ? clsGlobal.CurrentUser.UserID : 1 // تسجيل الموظف المنفذ مع قيمة احتياطية للتدقيق
            };

            if (violation.AddNew()) // تنفيذ الحفظ في قاعدة البيانات عبر طبقة البزنس
            {
                MessageBox.Show("Traffic violation issued successfully.", "Violation Recorded", MessageBoxButtons.OK, MessageBoxIcon.Information); // رسالة نجاح تسجيل المخالفة
                txtLocation.Clear(); // تفريغ حقل الموقع لتجهيز الشاشة لإدخال جديد
                txtNotes.Clear(); // تفريغ حقل الملاحظات
                _LoadViolations(); // تحديث الجدول ليظهر السجل المضاف فوراً
            }
            else // في حال فشل الحفظ في قاعدة البيانات
            {
                MessageBox.Show("Failed to issue traffic violation.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); // رسالة خطأ للمستخدم
            }
        }

        private string _FindViolationsColumn(params string[] candidates) // بحث مرن عن اسم العمود الفعلي؛ params تقبل عدداً متغيراً من الأسماء المحتملة
        {
            if (_dtViolations == null) return null; // حماية من Null إذا لم يُحمّل الجدول بعد
            foreach (DataColumn col in _dtViolations.Columns) // المرور على أعمدة DataTable
            {
                string normalized = col.ColumnName.Replace(" ", "").Replace("_", ""); // تجاهل الفراغات والشرطات السفلية لتوحيد المقارنة
                foreach (string candidate in candidates) // فحص الأسماء المحتملة
                {
                    if (normalized.Equals(candidate, StringComparison.OrdinalIgnoreCase)) // مطابقة غير حساسة لحالة الأحرف
                        return col.ColumnName; // إرجاع الاسم الأصلي للعمود كما هو في DataTable
                }
            }
            return null; // إرجاع null عند عدم وجود تطابق
        }

        private void _PaySelectedViolation() // دالة تسديد غرامة المخالفة المحددة (مستخدمة من الزر والقائمة السياقية)
        {
            if (dgvViolations.CurrentRow == null || _dtViolations == null) // التأكد من تحديد صف ووجود بيانات محمّلة (تم تصحيح ||)
            {
                MessageBox.Show("Please select a violation row from the table.", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Warning); // تنبيه لتحديد سجل
                return; // إيقاف العملية
            }

            string statusCol = _FindViolationsColumn("IsPaid", "Paid", "PaymentStatus", "Status", "PaymentDate"); // تحديد عمود حالة الدفع أياً كان اسمه في الاستعلام
            bool isPaid = false; // القيمة الافتراضية لحالة الدفع

            if (statusCol != null) // فحص إذا عُثر على عمود حالة الدفع
            {
                object rawVal = dgvViolations.CurrentRow.Cells[statusCol].Value; // جلب القيمة الخام من الخلية المحددة
                Type colType = _dtViolations.Columns[statusCol].DataType; // معرفة نوع بيانات العمود لاختيار طريقة التحويل المناسبة

                if (rawVal != null && rawVal != DBNull.Value) // تجاهل القيم الفارغة أو DBNull لتفادي استثناءات التحويل
                {
                    if (colType == typeof(bool)) // حالة العمود المنطقي
                        isPaid = Convert.ToBoolean(rawVal); // تحويل القيمة مباشرة إلى bool
                    else if (colType == typeof(DateTime)) // وجود تاريخ دفع غير فارغ يعني أن المخالفة مسددة
                        isPaid = true; // اعتبار المخالفة مدفوعة لوجود تاريخ سداد
                    else // حالة النص أو الرقم (Paid / True / Yes / 1)
                    {
                        string s = rawVal.ToString().Trim(); // تحويل القيمة إلى نص وقص المسافات
                        isPaid = s.Equals("Paid", StringComparison.OrdinalIgnoreCase) // فحص النص Paid (تم تصحيح ||)
                              || s.Equals("True", StringComparison.OrdinalIgnoreCase) // أو النص True
                              || s.Equals("Yes", StringComparison.OrdinalIgnoreCase) // أو النص Yes
                              || s == "1"; // أو الرقم 1
                    }
                }
            }

            if (isPaid) // منع تسديد مخالفة مدفوعة مسبقاً
            {
                MessageBox.Show("This violation is already paid.", "Already Paid", MessageBoxButtons.OK, MessageBoxIcon.Information); // إبلاغ المستخدم بأنها مسددة
                return; // إيقاف الدفع
            }

            string idCol = _FindViolationsColumn("ViolationID", "ID"); // البحث عن عمود معرّف المخالفة
            object idVal = idCol != null ? dgvViolations.CurrentRow.Cells[idCol].Value : dgvViolations.CurrentRow.Cells[0].Value; // اللجوء لأول عمود احتياطياً إذا لم يطابق الاسم
            int violationID = Convert.ToInt32(idVal); // تحويل معرّف المخالفة إلى عدد صحيح

            string fineCol = _FindViolationsColumn("FineAmount", "Fine", "Amount", "Fees"); // جلب قيمة الغرامة لعرضها برسالة التأكيد
            string fine = (fineCol != null && dgvViolations.CurrentRow.Cells[fineCol].Value != null) // فحص توفر العمود وقيمته
                ? dgvViolations.CurrentRow.Cells[fineCol].Value.ToString() // استخراج قيمة الغرامة كنص
                : ""; // نص فارغ إذا غاب العمود

            string confirmMsg = string.IsNullOrEmpty(fine) // صياغة رسالة تأكيد تتضمن المبلغ إن وُجد
                ? $"Confirm payment for Violation ID #{violationID}?" // رسالة بدون مبلغ
                : $"Confirm payment of ${fine} for Violation ID #{violationID}?"; // رسالة تتضمن مبلغ الغرامة

            if (MessageBox.Show(confirmMsg, "Confirm Payment", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes) // لا يتم الدفع إلا بعد موافقة الموظف
            {
                if (clsTrafficViolation.PayViolation(violationID)) // تنفيذ عملية التسديد في طبقة البزنس
                {
                    MessageBox.Show("Violation fine paid successfully!", "Paid", MessageBoxButtons.OK, MessageBoxIcon.Information); // رسالة نجاح السداد
                    _LoadViolations(); // إعادة تحميل الجدول لتحديث الحالة
                }
                else // في حال فشل تحديث الدفع بالقاعدة
                {
                    MessageBox.Show("Failed to record violation payment.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); // رسالة خطأ للمستخدم
                }
            }
        }

        private void _LoadViolations() // تحميل كامل سجل المخالفات من قاعدة البيانات
        {
            _dtViolations = clsTrafficViolation.GetAllViolations(); // تخزين الجدول في الذاكرة لتسهيل التصفية
            dgvViolations.DataSource = _dtViolations; // ربط الجدول بالـ DataGridView لعرض الصفوف
            foreach (DataGridViewColumn col in dgvViolations.Columns) // المرور على جميع الأعمدة المولّدة
                col.Width = 145; // عرض افتراضي موحد لكل الأعمدة
            if (dgvViolations.Columns.Contains("ViolationID")) dgvViolations.Columns["ViolationID"].Width = 90; // تصغير عمود المعرّف
            if (dgvViolations.Columns.Contains("ViolationType")) dgvViolations.Columns["ViolationType"].Width = 210; // توسيع عمود نوع المخالفة
            if (dgvViolations.Columns.Contains("Location")) dgvViolations.Columns["Location"].Width = 185; // توسيع عمود الموقع
            if (dgvViolations.Columns.Contains("Notes")) dgvViolations.Columns["Notes"].Width = 220; // توسيع عمود الملاحظات
            _ApplyFilter(); // الحفاظ على الفلتر المختار حالياً بعد كل تحديث أو إضافة
        }

        private void _ApplyFilter() // تصفية البيانات في الذاكرة عبر RowFilter دون إعادة الاتصال بقاعدة البيانات
        {
            if (_dtViolations == null) return; // خروج آمن قبل تحميل البيانات

            string statusCol = _FindViolationsColumn("IsPaid", "Paid", "PaymentStatus", "Status", "PaymentDate"); // تحديد عمود حالة الدفع
            if (statusCol == null || cmbStatusFilter.SelectedIndex == 0) // إلغاء الفلتر لعرض الكل إذا اختير "All" أو لم يُوجد عمود الحالة
            {
                _dtViolations.DefaultView.RowFilter = ""; // تفريغ شرط الفلتر لإظهار كل السجلات
                return; // الخروج من الدالة
            }

            Type colType = _dtViolations.Columns[statusCol].DataType; // صياغة شرط RowFilter بما يتوافق مع نوع العمود
            if (cmbStatusFilter.SelectedIndex == 1) // Unpaid (غير مدفوعة فقط)
            {
                if (colType == typeof(bool)) // حالة العمود المنطقي
                    _dtViolations.DefaultView.RowFilter = $"[{statusCol}] = false"; // الأقواس المربعة تحمي أسماء الأعمدة التي تحوي مسافات
                else if (colType == typeof(DateTime)) // حالة عمود تاريخ الدفع
                    _dtViolations.DefaultView.RowFilter = $"[{statusCol}] IS NULL"; // عدم وجود تاريخ دفع يعني غير مدفوعة
                else // حالة العمود النصي
                    _dtViolations.DefaultView.RowFilter = $"[{statusCol}] <> 'Paid'"; // الرمز <> يعني "لا يساوي"
            }
            else if (cmbStatusFilter.SelectedIndex == 2) // Paid (مدفوعة فقط)
            {
                if (colType == typeof(bool)) // حالة العمود المنطقي
                    _dtViolations.DefaultView.RowFilter = $"[{statusCol}] = true"; // إظهار المدفوعة فقط
                else if (colType == typeof(DateTime)) // حالة عمود تاريخ الدفع
                    _dtViolations.DefaultView.RowFilter = $"[{statusCol}] IS NOT NULL"; // وجود تاريخ دفع يعني مدفوعة
                else // حالة العمود النصي
                    _dtViolations.DefaultView.RowFilter = $"[{statusCol}] = 'Paid'"; // إظهار التي حالتها Paid فقط
            }
        }
    }
}