using DVLD_BussnessLayer; // استدعاء طبقة الأعمال للوصول إلى كلاسات المركبات والفحوص
using DVLD_PresentationLayer.GlobalClasses; // استدعاء الكلاسات العامة مثل المستخدم الحالي
using System; // استدعاء الأنواع الأساسية مثل DateTime و EventArgs
using System.Data; // استدعاء DataTable و DataRow لمعالجة الجداول
using System.Drawing; // استدعاء Color و Font و Point و Size للتصميم
using System.Windows.Forms; // استدعاء أدوات WinForms لبناء الشاشة

namespace DVLD_PresentationLayer.Vehicles // نطاق الأسماء الخاص بشاشات إدارة المركبات
{
    public partial class frmManageInspections : Form // شاشة تسجيل الفحوص الفنية الدورية وكشف التلاعب بعداد المسافات (الأودوميتر)
    {
        private clsVehicle _selectedVehicle; // يحفظ كائن المركبة المختارة بعد البحث عنها برقم اللوحة لربط الفحص بها

        private readonly Color _clrDarkCharcoal = Color.FromArgb(28, 34, 42); // readonly لأن FromArgb تُحسب وقت التشغيل ولا تقبل const
        private readonly Color _clrWarmGold = Color.FromArgb(212, 163, 89); // اللون الذهبي الأساسي للهوية البصرية
        private readonly Color _clrDeepGold = Color.FromArgb(166, 120, 46); // درجة ذهبي أغمق لوضوح العناوين فوق الخلفية البيضاء
        private readonly Color _clrIvoryBg = Color.FromArgb(247, 246, 242); // لون الخلفية العاجي الفاتح للفورم

        // عناصر الخطوة 1: البحث عن المركبة وعرض حالتها
        private TextBox txtPlateSearch; // مربع إدخال رقم لوحة المركبة للبحث
        private Button btnFindVehicle; // زر تنفيذ البحث عن المركبة
        private Label lblVehicleDetailsVal; // يعرض اللوحة والماركة والموديل للمركبة المختارة
        private Label lblValidityStatusVal; // يعرض حالة صلاحية الفحص الفني (VALID أو EXPIRED / NONE)

        // عناصر الخطوة 2: تسجيل الفحص الفني وقراءة العداد
        private TextBox txtCenterName; // اسم مركز الفحص الفني المعتمد
        private ComboBox cmbResult; // نتيجة الفحص (ناجح صالح لسنة / راسب)
        private NumericUpDown numFees; // رسوم الفحص (أداة رقمية تمنع الإدخال النصي أو السالب)
        private NumericUpDown numMileage; // قراءة عداد المسافات الحالية بالكيلومتر (مطلوبة لكشف التلاعب)
        private Label lblLastMileageVal; // يعرض آخر/أعلى قراءة عداد مسجّلة سابقاً للمقارنة البصرية قبل الحفظ
        private TextBox txtNotes; // ملاحظات الفاحص الإضافية (اختياري)
        private Button btnSaveInspection; // زر حفظ سجل الفحص الجديد
        private Button btnShowAll; // زر إلغاء التصفية وإظهار فحوص جميع المركبات
        private DataGridView dgvInspections; // جدول عرض سجل الفحوص الفنية أسفل الشاشة

        public frmManageInspections() // باني الشاشة (Constructor)
        {
            InitializeComponent(); // تهيئة الفورم الأساسية المولّدة تلقائياً في Designer.cs
            _BuildUI(); // بناء وتنسيق كامل عناصر الواجهة برمجياً
            _LoadInspections(); // جلب فحوص جميع المركبات فور فتح الشاشة (القيمة الافتراضية -1)
        }

        private void _BuildUI() // دالة بناء عناصر الشاشة وتوزيعها برمجياً
        {
            this.BackColor = _clrIvoryBg; // تطبيق لون الخلفية العام
            this.Padding = new Padding(8, 10, 12, 10); // هوامش داخلية تفصل العناصر عن حواف الفورم (يسار، أعلى، يمين، أسفل)

            Panel pnlTitle = new Panel { Dock = DockStyle.Top, Height = 38, BackColor = Color.Transparent }; // حاوية شفافة لعنوان الشاشة بالأعلى
            Label lblTitle = new Label // عنوان الشاشة الرئيسي
            {
                Text = "Periodic Technical Inspections & Odometer Audit", // نص العنوان
                Font = new Font("Segoe UI", 14.5F, FontStyle.Bold), // خط كبير وعريض للعنوان
                ForeColor = _clrDarkCharcoal, // لون داكن واضح فوق الخلفية العاجية
                Location = new Point(2, 4), // موقع العنوان داخل الحاوية
                AutoSize = true // تمدد الحجم تلقائياً حسب طول النص لمنع اقتصاصه
            };
            pnlTitle.Controls.Add(lblTitle); // إضافة العنوان إلى لوحته

            // Top Form Card
            Panel pnlForm = new Panel // البطاقة البيضاء العلوية التي تجمع البحث عن المركبة ونموذج تسجيل الفحص
            {
                Dock = DockStyle.Top, // تثبيت البطاقة أسفل العنوان بعرض كامل
                Height = 245, // ارتفاع ثابت للبطاقة
                BackColor = Color.White, // خلفية بيضاء لإبراز المحتوى
                BorderStyle = BorderStyle.FixedSingle // إطار رفيع يميّز البطاقة عن الخلفية العاجية
            };

            Label lblStep1 = new Label // عنوان الخطوة الأولى
            {
                Text = "1. Vehicle Lookup", // نص عنوان البحث عن المركبة
                Font = new Font("Segoe UI", 10F, FontStyle.Bold), // خط عريض متوسط
                ForeColor = _clrDeepGold, // ذهبي داكن لوضوح النص فوق الأبيض
                Location = new Point(14, 10), // موضع العنوان أعلى اليسار
                AutoSize = true // ملاءمة الحجم لطول النص
            };
            pnlForm.Controls.Add(lblStep1); // إضافة عنوان الخطوة الأولى للبطاقة

            Label lblPlate = new Label { Text = "Plate Number:", Font = new Font("Segoe UI", 9.5F), Location = new Point(14, 40), AutoSize = true }; // تسمية حقل رقم اللوحة
            txtPlateSearch = new TextBox { Font = new Font("Segoe UI", 9.5F), Location = new Point(115, 37), Size = new Size(170, 26) }; // مربع إدخال رقم اللوحة
            btnFindVehicle = _CreateGoldButton("Find Vehicle", 295, 36, 115, BtnFindVehicle_Click); // بناء الزر عبر دالة مساعدة وربطه بحدث البحث

            lblVehicleDetailsVal = new Label // تسمية عرض تفاصيل المركبة المختارة
            {
                Text = "Vehicle: Not Selected", // حالة ابتدائية قبل اختيار أي مركبة
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold), // خط عريض لإبراز اسم المركبة
                ForeColor = _clrDarkCharcoal, // لون نص داكن
                Location = new Point(430, 40), // موضع التسمية بجانب زر البحث
                AutoSize = true // تمدد تلقائي حسب النص
            };

            lblValidityStatusVal = new Label // تسمية عرض صلاحية الفحص الفني
            {
                Text = "Inspection Status: ---", // تتحدث بالأخضر (VALID) أو الأحمر (EXPIRED / NONE) بعد البحث
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold), // خط عريض لإبراز الحالة
                ForeColor = Color.DimGray, // لون حيادي قبل إجراء البحث
                Location = new Point(740, 40), // موضع الحالة يمين تفاصيل المركبة
                AutoSize = true // تمدد تلقائي للنص
            };

            pnlForm.Controls.AddRange(new Control[] { lblPlate, txtPlateSearch, btnFindVehicle, lblVehicleDetailsVal, lblValidityStatusVal }); // إضافة عناصر الخطوة الأولى دفعة واحدة

            Panel pnlLine = new Panel { Location = new Point(14, 75), Size = new Size(920, 1), BackColor = Color.LightGray }; // خط أفقي فاصل بارتفاع 1 بكسل بين الخطوتين
            pnlForm.Controls.Add(pnlLine); // إضافة الخط الفاصل للبطاقة

            Label lblStep2 = new Label // عنوان الخطوة الثانية
            {
                Text = "2. Record Technical Inspection & Odometer Reading", // نص عنوان نموذج تسجيل الفحص
                Font = new Font("Segoe UI", 10F, FontStyle.Bold), // خط عريض متوسط
                ForeColor = _clrDeepGold, // ذهبي داكن فوق الخلفية البيضاء
                Location = new Point(14, 84), // موضع العنوان أسفل الخط الفاصل
                AutoSize = true // ملاءمة الحجم للنص
            };
            pnlForm.Controls.Add(lblStep2); // إضافة عنوان الخطوة الثانية للبطاقة

            // السطر الأول بالخطوة 2: مركز الفحص، النتيجة، الرسوم
            Label lblCenter = new Label { Text = "Inspection Center *:", Font = new Font("Segoe UI", 9.5F), Location = new Point(14, 116), AutoSize = true }; // علامة * تدل أن الحقل إجباري
            txtCenterName = new TextBox { Font = new Font("Segoe UI", 9.5F), Location = new Point(150, 113), Size = new Size(220, 26), Text = "Central Technical Inspection Station" }; // اسم مركز افتراضي لتسريع الإدخال

            Label lblRes = new Label { Text = "Test Result *:", Font = new Font("Segoe UI", 9.5F), Location = new Point(400, 116), AutoSize = true }; // تسمية نتيجة الفحص
            cmbResult = new ComboBox { Font = new Font("Segoe UI", 9.5F), Location = new Point(495, 113), Size = new Size(185, 26), DropDownStyle = ComboBoxStyle.DropDownList }; // DropDownList يمنع كتابة نص حر خارج الخيارين
            cmbResult.Items.AddRange(new object[] { "Passed (Valid 1 Year)", "Failed" }); // الترتيب مهم لأن الفهرس 0 يعني ناجح (true)
            cmbResult.SelectedIndex = 0; // تحديد خيار النجاح افتراضياً

            Label lblFees = new Label { Text = "Fees ($):", Font = new Font("Segoe UI", 9.5F), Location = new Point(705, 116), AutoSize = true }; // تسمية رسوم الفحص
            numFees = new NumericUpDown { Font = new Font("Segoe UI", 9.5F), Location = new Point(770, 113), Size = new Size(120, 26), DecimalPlaces = 2, Maximum = 50000, Value = 35 }; // الحد الأدنى الافتراضي 0 مع خانتين عشريتين وقيمة افتراضية 35

            // Odometer Row
            Label lblMileage = new Label { Text = "Odometer (KM) *:", Font = new Font("Segoe UI", 9.5F, FontStyle.Bold), ForeColor = _clrDarkCharcoal, Location = new Point(14, 155), AutoSize = true }; // بخط عريض لأهمية قراءة العداد في كشف التلاعب
            numMileage = new NumericUpDown // أداة رقمية لإدخال المسافة المقطوعة
            {
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold), // خط عريض لإبراز قراءة العداد
                Location = new Point(150, 152), // موضع الحقل بصف العداد
                Size = new Size(155, 26), // أبعاد الحقل
                Minimum = 0, // يُقبل الصفر هنا كمؤشر ابتدائي لكن زر الحفظ يرفض القيم <= 0
                Maximum = 5000000, // حد أقصى واسع يغطي حتى المركبات الثقيلة عالية الممشى
                ThousandsSeparator = true, // عرض فواصل الآلاف لتسهيل قراءة الرقم (مثل 120,000)
                Value = 0 // قيمة ابتدائية قبل الإدخال
            };

            lblLastMileageVal = new Label // يعرض للموظف أعلى قراءة سابقة لمساعدته على التحقق قبل الحفظ
            {
                Text = "Previous Recorded Mileage: ---", // نص مبدئي قبل اختيار مركبة
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold), // خط عريض لسهولة المقارنة البصرية
                ForeColor = Color.DimGray, // لون حيادي قبل البحث
                Location = new Point(325, 155), // موضع التسمية بجانب حقل العداد
                AutoSize = true // تمدد تلقائي للنص
            };

            // Notes Row
            Label lblNotes = new Label { Text = "Inspector Notes:", Font = new Font("Segoe UI", 9.5F), Location = new Point(14, 195), AutoSize = true }; // تسمية حقل ملاحظات الفاحص
            txtNotes = new TextBox { Font = new Font("Segoe UI", 9.5F), Location = new Point(150, 192), Size = new Size(440, 26) }; // مربع نص عريض للملاحظات

            btnSaveInspection = _CreateGoldButton("Save Inspection", 610, 190, 150, BtnSaveInspection_Click); // إنشاء زر الحفظ وربطه بحدث النقر
            btnSaveInspection.Height = 32; // زيادة ارتفاع الزر لإبرازه كإجراء الحفظ الرئيسي

            btnShowAll = new Button // تصميم أبيض ثانوي لتمييزه عن زر الحفظ الذهبي
            {
                Text = "Show All", // نص زر إظهار كل الفحوص
                Font = new Font("Segoe UI", 9F, FontStyle.Bold), // خط عريض متناسق مع الأزرار
                BackColor = Color.White, // خلفية بيضاء لإبراز كونه زراً ثانوياً
                ForeColor = _clrDarkCharcoal, // نص داكن واضح فوق الأبيض
                FlatStyle = FlatStyle.Flat, // نمط مسطح بدون بروز ثلاثي الأبعاد
                Location = new Point(770, 190), // موضع الزر بجانب زر الحفظ
                Size = new Size(120, 32), // أبعاد الزر مطابقة لارتفاع زر الحفظ
                Cursor = Cursors.Hand // تحويل المؤشر إلى يد عند التمرير
            };
            btnShowAll.FlatAppearance.BorderColor = Color.Gray; // إطار رمادي للزر الثانوي
            btnShowAll.FlatAppearance.BorderSize = 1; // سماكة إطار 1 بكسل
            btnShowAll.Click += (s, e) => // تصفير المركبة المختارة وإلغاء التصفية لعرض فحوص كل المركبات
            {
                _selectedVehicle = null; // فك الارتباط بالمركبة السابقة
                txtPlateSearch.Clear(); // مسح نص البحث عن اللوحة
                lblVehicleDetailsVal.Text = "Vehicle: All Vehicles"; // تحديث النص للدلالة على عرض الكل
                lblValidityStatusVal.Text = "Inspection Status: ---"; // تصفير نص حالة الصلاحية
                lblValidityStatusVal.ForeColor = Color.DimGray; // إعادة اللون للرمادي الحيادي
                lblLastMileageVal.Text = "Previous Recorded Mileage: ---"; // تصفير آخر قراءة عداد معروضة
                lblLastMileageVal.ForeColor = Color.DimGray; // إعادة لون التسمية للرمادي
                _LoadInspections(); // استدعاء بدون معامل (الافتراضي -1) لتحميل سجل كل المركبات
            };

            pnlForm.Controls.AddRange(new Control[] // إضافة عناصر الخطوة الثانية دفعة واحدة
            {
                lblCenter, txtCenterName, lblRes, cmbResult, lblFees, numFees, // صف بيانات الفحص
                lblMileage, numMileage, lblLastMileageVal, // صف قراءة العداد
                lblNotes, txtNotes, btnSaveInspection, btnShowAll // صف الملاحظات والأزرار
            });

            Panel pnlSpacer = new Panel { Dock = DockStyle.Top, Height = 8, BackColor = Color.Transparent }; // فاصل عمودي شفاف بين البطاقة والجدول
            dgvInspections = _CreateStyledGrid(); // بناء الجدول بتنسيق موحّد وللقراءة فقط

            this.Controls.Add(dgvInspections); // يُضاف Fill أولاً ليملأ فقط ما تبقى بعد عناصر Top
            this.Controls.Add(pnlSpacer); // WinForms يطبّق ترتيب Dock بالعكس (من آخر عنصر مضاف إلى الأول)
            this.Controls.Add(pnlForm); // إضافة بطاقة النموذج فوق الفاصل
            this.Controls.Add(pnlTitle); // آخر عنصر مضاف يتربع بأعلى الشاشة
        }

        private Button _CreateGoldButton(string text, int x, int y, int width, EventHandler onClick) // Factory لبناء أزرار ذهبية موحّدة دون تكرار الخصائص
        {
            Button btn = new Button // إنشاء كائن الزر
            {
                Text = text, // تعيين نص الزر
                Font = new Font("Segoe UI", 9F, FontStyle.Bold), // خط عريض موحّد
                BackColor = _clrDarkCharcoal, // خلفية داكنة
                ForeColor = _clrWarmGold, // نص ذهبي
                FlatStyle = FlatStyle.Flat, // نمط مسطح بدون بروز ويندوز ثلاثي الأبعاد
                Location = new Point(x, y), // موقع الزر حسب الإحداثيات الممررة
                Size = new Size(width, 28), // عرض مخصص وارتفاع افتراضي 28 بكسل
                Cursor = Cursors.Hand // تغيير مؤشر الماوس إلى يد عند التمرير
            };
            btn.FlatAppearance.BorderColor = _clrWarmGold; // لون إطار الزر
            btn.FlatAppearance.BorderSize = 1; // سماكة إطار الزر (1 بكسل)
            btn.Click += onClick; // ربط حدث النقر بالدالة المُمرّرة
            return btn; // إرجاع الزر الجاهز
        }

        private DataGridView _CreateStyledGrid() // تجهيز جدول عرض موحّد للقراءة فقط
        {
            DataGridView dgv = new DataGridView // إنشاء كائن الجدول
            {
                Dock = DockStyle.Fill, // يشغل كامل المساحة السفلية المتبقية
                BackgroundColor = Color.White, // خلفية بيضاء للجدول
                BorderStyle = BorderStyle.FixedSingle, // إطار رفيع حول الجدول
                AllowUserToAddRows = false, // إخفاء صف الإضافة الفارغ بأسفل الجدول
                AllowUserToDeleteRows = false, // منع حذف السجلات عبر زر Delete من الكيبورد
                ReadOnly = true, // منع تعديل الخلايا مباشرة داخل الجدول
                SelectionMode = DataGridViewSelectionMode.FullRowSelect, // تحديد الصف بالكامل عند النقر على أي خلية
                MultiSelect = false, // السماح بتحديد سجل واحد فقط في كل مرة
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None, // إيقاف ضغط الأعمدة لتفعيل التمرير الأفقي بالعرض المحدد
                ScrollBars = ScrollBars.Both, // تفعيل التمرير الأفقي والعمودي معاً
                RowHeadersVisible = false, // إخفاء عمود الترويسة الجانبي أقصى اليسار
                Font = new Font("Segoe UI", 9F) // خط موحّد للخلايا
            };
            dgv.ColumnHeadersDefaultCellStyle.BackColor = _clrDarkCharcoal; // خلفية داكنة لعناوين الأعمدة
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = _clrWarmGold; // خط ذهبي لعناوين الأعمدة
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold); // خط عريض لعناوين الأعمدة
            dgv.ColumnHeadersDefaultCellStyle.WrapMode = DataGridViewTriState.False; // منع التفاف عنوان العمود لسطرين
            dgv.DefaultCellStyle.WrapMode = DataGridViewTriState.False; // الحفاظ على ارتفاع صف موحد
            dgv.DefaultCellStyle.SelectionBackColor = Color.FromArgb(236, 222, 196); // لون ذهبي فاتح للصف المحدد
            dgv.DefaultCellStyle.SelectionForeColor = Color.Black; // نص أسود فوق التظليل الفاتح لسهولة القراءة
            dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(250, 249, 246); // تلوين متناوب للأسطر لراحة العين
            dgv.EnableHeadersVisualStyles = false; // ضرورية لإلغاء سمة ويندوز والسماح بتطبيق ألوان العناوين المخصصة
            dgv.ColumnHeadersHeight = 34; // ارتفاع شريط العناوين
            dgv.RowTemplate.Height = 28; // ارتفاع كل سطر بيانات
            return dgv; // إرجاع الجدول المنسّق
        }

        private clsVehicle _FindVehicleByPlate(string plate) // البحث عن المركبة برقم اللوحة وإرجاع كائنها الكامل
        {
            DataTable dt = clsVehicle.GetAllVehicles(); // جلب جدول كل المركبات من طبقة البزنس
            foreach (DataRow row in dt.Rows) // فحص كل صف بالجدول
            {
                if (row["PlateNumber"].ToString().Equals(plate, StringComparison.OrdinalIgnoreCase)) // مقارنة غير حساسة لحالة الأحرف (A == a)
                    return clsVehicle.Find(Convert.ToInt32(row["VehicleID"])); // تحويل المعرّف لـ int وتحميل كامل بيانات المركبة
            }
            return null; // لم يُعثر على مركبة تطابق اللوحة المدخلة
        }

        private void BtnFindVehicle_Click(object sender, EventArgs e) // حدث الضغط على زر البحث عن المركبة
        {
            string plate = txtPlateSearch.Text.Trim(); // إزالة المسافات الزائدة من أول وآخر النص
            if (string.IsNullOrEmpty(plate)) // Guard Clause لمنع البحث بنص فارغ
            {
                MessageBox.Show("Please enter a Plate Number.", "Input Required", MessageBoxButtons.OK, MessageBoxIcon.Warning); // تنبيه بإدخال رقم اللوحة
                return; // خروج مبكر من الدالة
            }

            _selectedVehicle = _FindVehicleByPlate(plate); // تخزين المركبة المكتشفة على مستوى الكلاس
            if (_selectedVehicle == null) // تصفير المؤشرات بحال لم تُوجد المركبة
            {
                lblVehicleDetailsVal.Text = "Vehicle: Not Found"; // إظهار عدم العثور
                lblValidityStatusVal.Text = "Inspection Status: ---"; // تصفير حالة الصلاحية
                lblLastMileageVal.Text = "Previous Recorded Mileage: ---"; // تصفير قراءة العداد السابقة
                MessageBox.Show("Vehicle not found.", "Not Found", MessageBoxButtons.OK, MessageBoxIcon.Error); // رسالة خطأ للمستخدم
                return; // الخروج المبكر
            }

            lblVehicleDetailsVal.Text = $"Vehicle: {_selectedVehicle.PlateNumber} ({_selectedVehicle.Make} {_selectedVehicle.Model})"; // عرض ملخص المركبة
            bool isValid = clsTechnicalInspection.HasValidTechnicalInspection(_selectedVehicle.VehicleID); // فحص إذا المركبة تحمل فحصاً فنياً سارياً غير منتهٍ
            lblValidityStatusVal.Text = isValid ? "Status: VALID" : "Status: EXPIRED / NONE"; // اختيار النص حسب الصلاحية
            lblValidityStatusVal.ForeColor = isValid ? Color.FromArgb(22, 101, 52) : Color.FromArgb(185, 28, 28); // أخضر للساري وأحمر للمنتهي أو المعدوم

            int lastMileage = clsTechnicalInspection.GetLastRecordedMileage(_selectedVehicle.VehicleID); // جلب أعلى/آخر قراءة عداد سابقة لهذه المركبة
            lblLastMileageVal.Text = lastMileage > 0 // تمييز حالة وجود فحوص سابقة عن أول فحص للمركبة
                ? $"Previous Recorded Mileage: {lastMileage:N0} KM" // :N0 لعرض الرقم بفواصل آلاف بدون كسور عشرية
                : "Previous Recorded Mileage: None (First Inspection)"; // نص يوضّح عدم وجود فحص سابق
            lblLastMileageVal.ForeColor = _clrDeepGold; // تلوين قراءة العداد السابقة بالذهبي الداكن

            _LoadInspections(_selectedVehicle.VehicleID); // تصفية الجدول السفلي ليعرض فحوص هذه المركبة فقط
        }

        private void BtnSaveInspection_Click(object sender, EventArgs e) // حدث الضغط على زر حفظ الفحص الفني
        {
            if (_selectedVehicle == null) // التحقق الأول: يجب اختيار مركبة قبل تسجيل الفحص
            {
                MessageBox.Show("Please find and select a vehicle first.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning); // تحذير لاختيار مركبة أولاً
                return; // إيقاف الحفظ
            }

            if (string.IsNullOrWhiteSpace(txtCenterName.Text)) // التحقق الثاني: رفض اسم مركز فارغ أو مسافات فقط
            {
                MessageBox.Show("Please enter the Inspection Center name.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning); // تحذير لإدخال اسم المركز
                return; // إيقاف الحفظ
            }

            if (numMileage.Value <= 0) // التحقق الثالث: إلزامية إدخال قراءة عداد موجبة أكبر من صفر
            {
                MessageBox.Show("Please enter a valid odometer reading in kilometers.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning); // تحذير لإدخال قراءة صحيحة
                return; // إيقاف الحفظ
            }

            int previousMax = clsTechnicalInspection.GetLastRecordedMileage(_selectedVehicle.VehicleID); // حفظ أعلى قراءة سابقة قبل الإدخال الجديد حتى نظهرها بدقة في تنبيه التلاعب

            clsTechnicalInspection inspection = new clsTechnicalInspection // بناء كائن الفحص الفني عبر Object Initializer
            {
                VehicleID = _selectedVehicle.VehicleID, // ربط الفحص بمعرّف المركبة
                InspectionDate = DateTime.Now, // توثيق تاريخ الفحص الحالي
                ExpiryDate = DateTime.Now.AddYears(1), // تحديد تاريخ انتهاء الصلاحية بعد سنة كاملة من تاريخ الفحص
                InspectionResult = (cmbResult.SelectedIndex == 0), // الفهرس 0 يعني Passed (true)، والفهرس 1 يعني Failed (false)
                TestCenterName = txtCenterName.Text.Trim(), // اسم مركز الفحص بعد قص المسافات
                PaidFees = numFees.Value, // رسوم الفحص من نوع decimal
                Mileage = (int)numMileage.Value, // تحويل القيمة من decimal إلى int
                Notes = txtNotes.Text.Trim(), // ملاحظات الفاحص بعد قص المسافات
                CreatedByUserID = clsGlobal.CurrentUser != null ? clsGlobal.CurrentUser.UserID : 1 // توثيق الموظف المنفذ مع قيمة احتياطية بحال غياب جلسة مستخدم
            };

            if (inspection.AddNew()) // حفظ السجل في قاعدة البيانات وتفعيل منطق فحص التلاعب بالعداد داخل طبقة البزنس
            {
                if (inspection.IsMileageTampered) // إذا كانت القراءة المدخلة أقل من أعلى قراءة سابقة تُصنّف كتلاعب (Rollback)
                {
                    MessageBox.Show( // تنبيه تحذيري واضح يعرض القراءة المدخلة مقابل الحد الأعلى السابق
                        $"INSPECTION SAVED — ODOMETER TAMPERING DETECTED!\n\n" + // عنوان التحذير مع تأكيد حفظ السجل كدليل
                        $"Entered Odometer: {inspection.Mileage:N0} KM\n" + // عرض القراءة الجديدة المدخلة
                        $"Previous Recorded Max: {previousMax:N0} KM\n\n" + // عرض أعلى قراءة سابقة مسجّلة
                        $"This vehicle's odometer has been rolled back and is now permanently flagged as TAMPERED in the vehicle history.", // شرح توثيق التلاعب دائماً بالتاريخ
                        "Odometer Tampering Alert", // عنوان نافذة التحذير
                        MessageBoxButtons.OK, // زر موافق فقط
                        MessageBoxIcon.Warning); // أيقونة تحذير صفراء
                }
                else // الحالة الطبيعية (قراءة عداد متصاعدة أو مساوية للسابقة)
                {
                    MessageBox.Show("Technical inspection and odometer reading recorded successfully!", "Saved", MessageBoxButtons.OK, MessageBoxIcon.Information); // رسالة نجاح عادية
                }

                // إعادة تحديث حالة صلاحية الفحص وأعلى قراءة عداد مباشرة بعد الحفظ
                bool isValid = clsTechnicalInspection.HasValidTechnicalInspection(_selectedVehicle.VehicleID); // إعادة فحص صلاحية الفحص بعد الإضافة
                lblValidityStatusVal.Text = isValid ? "Status: VALID" : "Status: EXPIRED / NONE"; // تحديث نص الصلاحية
                lblValidityStatusVal.ForeColor = isValid ? Color.FromArgb(22, 101, 52) : Color.FromArgb(185, 28, 28); // تحديث لون الصلاحية (أخضر/أحمر)

                int updatedMax = clsTechnicalInspection.GetLastRecordedMileage(_selectedVehicle.VehicleID); // جلب أعلى قراءة عداد محدّثة
                lblLastMileageVal.Text = $"Previous Recorded Mileage: {updatedMax:N0} KM"; // عرض القراءة المحدّثة على الشاشة

                txtNotes.Clear(); // تفريغ حقل الملاحظات لتجهيز الشاشة لفحص جديد
                _LoadInspections(_selectedVehicle.VehicleID); // تحديث الجدول ليظهر الفحص الجديد فوراً
            }
            else // في حال فشل الحفظ في قاعدة البيانات
            {
                MessageBox.Show("Failed to save inspection record.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); // رسالة خطأ للمستخدم
            }
        }

        private void _LoadInspections(int vehicleID = -1) // معامل اختياري: -1 يعرض فحوص كل المركبات، وغير ذلك يعرض فحوص مركبة محددة
        {
            if (vehicleID != -1) // حالة عرض فحوص مركبة واحدة
            {
                dgvInspections.DataSource = clsTechnicalInspection.GetVehicleInspections(vehicleID); // جلب سجل الفحوص للمركبة المختارة فقط
            }
            else // تجميع سجلات الفحوص لكل المركبات داخل DataTable موحّد
            {
                DataTable dtAll = null; // سيُنشأ مخطط الأعمدة عند أول مركبة
                DataTable dtVehicles = clsVehicle.GetAllVehicles(); // جلب قائمة المركبات لاستخراج معرّف كل مركبة
                foreach (DataRow vRow in dtVehicles.Rows) // المرور على كل مركبة مسجّلة
                {
                    int vid = Convert.ToInt32(vRow["VehicleID"]); // استخراج معرّف المركبة الحالية
                    DataTable dtVehInsp = clsTechnicalInspection.GetVehicleInspections(vid); // جلب فحوص هذه المركبة
                    if (dtAll == null) // فقط عند أول مركبة
                        dtAll = dtVehInsp.Clone(); // Clone تنسخ بنية الأعمدة فقط دون البيانات لتطابق الأعمدة تماماً
                    foreach (DataRow iRow in dtVehInsp.Rows) // المرور على صفوف فحوص المركبة الحالية
                        dtAll.ImportRow(iRow); // نسخ كل صف فحص من المركبة الحالية إلى الجدول الموحد
                }
                if (dtAll != null) // حماية بحال عدم وجود أي مركبات مسجّلة في النظام
                    dgvInspections.DataSource = dtAll; // ربط الجدول الموحّد بالـ DataGridView
            }

            foreach (DataGridViewColumn col in dgvInspections.Columns) // المرور على جميع الأعمدة المعروضة
                col.Width = 145; // عرض افتراضي موحد لكل الأعمدة يتكامل مع التمرير الأفقي
            if (dgvInspections.Columns.Contains("InspectionID")) dgvInspections.Columns["InspectionID"].Width = 95; // تصغير عمود المعرّف
            if (dgvInspections.Columns.Contains("TestCenterName")) dgvInspections.Columns["TestCenterName"].Width = 220; // توسيع عمود اسم المركز لمنع قص المحتوى
            if (dgvInspections.Columns.Contains("Notes")) dgvInspections.Columns["Notes"].Width = 220; // توسيع عمود الملاحظات لمنع قص المحتوى
        }
    }
}