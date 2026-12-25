using DVLD_BussnessLayer; // استيراد طبقة البزنس لاستدعاء clsVehicle وclsVehicleAccident
using DVLD_PresentationLayer.GlobalClasses; // استيراد clsGlobal لمعرفة المستخدم الحالي المسجّل دخوله
using System; // مكتبة الأساس في .NET (توفّر DateTime وConvert وEventHandler)
using System.Data; // مكتبة DataTable للتعامل مع نتائج استعلامات المركبات
using System.Drawing; // مكتبة الألوان والخطوط والأحجام والإحداثيات
using System.Windows.Forms; // مكتبة عناصر واجهات Windows Forms

namespace DVLD_PresentationLayer.Vehicles // نطاق الأسماء الخاص بشاشات إدارة المركبات
{
    public partial class frmManageAccidents : Form // شاشة تسجيل حوادث المركبات وسجل التحقيق بالأضرار
    {
        private clsVehicle _selectedVehicle; // يحفظ كائن المركبة المختارة حالياً لربط الحادث بها
        private int? _selectedDriverID = null; // معرّف السائق اختياري (int? نوع يقبل null لو لم يُحدَّد سائق أو لم يكن مسجلاً)

        private readonly Color _clrDarkCharcoal = Color.FromArgb(28, 34, 42); // اللون الفحمي الداكن (readonly لأن FromArgb تُحسب وقت التشغيل ولا تقبل const)
        private readonly Color _clrWarmGold = Color.FromArgb(212, 163, 89); // اللون الذهبي الدافئ للأزرار وعناوين الأعمدة
        private readonly Color _clrDeepGold = Color.FromArgb(166, 120, 46); // درجة ذهبي أغمق لوضوح العناوين فوق الخلفية البيضاء
        private readonly Color _clrIvoryBg = Color.FromArgb(247, 246, 242); // لون الخلفية العاجي الفاتح للفورم

        private TextBox txtPlateSearch; // مربع البحث عن المركبة برقم اللوحة
        private Button btnFindVehicle; // زر تنفيذ البحث عن المركبة
        private Label lblVehicleDetailsVal; // يعرض اللوحة والماركة والموديل للمركبة المختارة
        private Label lblVehicleActiveVal; // يعرض حالة المركبة (ACTIVE أم INACTIVE/SCRAPPED)

        private DateTimePicker dtpAccidentDate; // منتقي تاريخ الحادث (يمنع إدخال نص خاطئ أو تاريخ مستقبلي)
        private TextBox txtLocation; // حقل موقع وقوع الحادث
        private ComboBox cmbImpactPoint; // قائمة موضع الصدمة (أمام، خلف، جانب، انقلاب، متعدد)
        private ComboBox cmbSeverity; // قائمة مستوى شدة الحادث (1 خفيف حتى 4 خسارة كلية وشطب)
        private NumericUpDown numRepairCost; // عداد رقمي لتكلفة الإصلاح (يمنع النصوص أو الأرقام السالبة)
        private TextBox txtPoliceReportNo; // حقل رقم محضر الشرطة (اختياري)

        private TextBox txtDriverNationalNo; // حقل الرقم الوطني للسائق وقت الحادث (اختياري)
        private Button btnFindDriver; // زر البحث عن السائق بجدول Drivers
        private Button btnUseOwnerDriver; // زر اختصار ينسخ الرقم الوطني لمالك المركبة كسائق مباشرة
        private Label lblDriverNameVal; // يعرض اسم السائق ورقمه أو رسالة أنه غير مسجّل

        private TextBox txtDescription; // حقل وصف الحادث وتفاصيل الأضرار
        private Button btnSaveAccident; // زر حفظ سجل الحادث
        private Button btnShowAll; // زر إلغاء التصفية وعرض حوادث كافة المركبات
        private DataGridView dgvAccidents; // جدول عرض سجل الحوادث بالأسفل

        public frmManageAccidents() // المُنشئ الافتراضي للشاشة
        {
            InitializeComponent(); // تهيئة الفورم الأساسية المولّدة في Designer.cs
            _BuildUI(); // بناء وتنسيق كافة عناصر الواجهة برمجياً
            _LoadAccidents(); // تحميل كافة الحوادث المسجلة فور فتح الشاشة (المعامل الافتراضي -1)
        }

        private void _BuildUI() // بناء هيكل الشاشة (عنوان + بطاقة إدخال + فاصل + جدول)
        {
            this.BackColor = _clrIvoryBg; // ضبط لون خلفية الفورم على العاجي الفاتح
            this.Padding = new Padding(8, 10, 12, 10); // هوامش داخلية تفصل العناصر عن حواف الفورم (يسار، أعلى، يمين، أسفل)

            Panel pnlTitle = new Panel // شريط علوي شفاف يحتوي عنوان الشاشة
            {
                Dock = DockStyle.Top, // تثبيت بأعلى الفورم بعرض كامل
                Height = 38, // ارتفاع الشريط
                BackColor = Color.Transparent // شفاف
            };

            Label lblTitle = new Label // عنوان الشاشة الرئيسي
            {
                Text = "Vehicle Accidents & Damage Investigation Log", // نص العنوان
                Font = new Font("Segoe UI", 14.5F, FontStyle.Bold), // خط عريض بحجم 14.5
                ForeColor = _clrDarkCharcoal, // لون النص فحمي داكن
                Location = new Point(2, 4), // موقعه داخل الشريط
                AutoSize = true // تمدد تلقائي لمنع اقتصاص النص
            };
            pnlTitle.Controls.Add(lblTitle); // إضافة العنوان للشريط العلوي

            // Top Form Card (البطاقة البيضاء العلوية)
            Panel pnlForm = new Panel
            {
                Dock = DockStyle.Top, // تثبيت أسفل العنوان بعرض كامل
                Height = 275, // ارتفاع البطاقة
                BackColor = Color.White, // خلفية بيضاء لإبراز البطاقة
                BorderStyle = BorderStyle.FixedSingle // إطار رفيع مفرد
            };

            // Step 1: Vehicle Lookup (الخطوة 1: البحث عن المركبة)
            Label lblStep1 = new Label // عنوان الخطوة الأولى
            {
                Text = "1. Vehicle Lookup", // نص العنوان
                Font = new Font("Segoe UI", 10F, FontStyle.Bold), // خط عريض بحجم 10
                ForeColor = _clrDeepGold, // ذهبي داكن لوضوح التباين على الخلفية البيضاء
                Location = new Point(14, 10), // موقعه أعلى يسار البطاقة
                AutoSize = true // تمدد تلقائي
            };
            pnlForm.Controls.Add(lblStep1); // إضافة العنوان للبطاقة

            Label lblPlate = new Label { Text = "Plate Number:", Font = new Font("Segoe UI", 9.5F), Location = new Point(14, 38), AutoSize = true }; // تسمية مربع البحث باللوحة
            txtPlateSearch = new TextBox { Font = new Font("Segoe UI", 9.5F), Location = new Point(115, 35), Size = new Size(165, 26) }; // مربع إدخال رقم اللوحة
            btnFindVehicle = _CreateGoldButton("Find Vehicle", 288, 34, 115, BtnFindVehicle_Click); // إنشاء الزر الذهبي بدالة مساعدة وربطه بحدث البحث

            lblVehicleDetailsVal = new Label // يعرض ملخص المركبة المختارة
            {
                Text = "Vehicle: Not Selected", // حالة ابتدائية قبل البحث
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold), // خط عريض
                ForeColor = _clrDarkCharcoal, // لون داكن
                Location = new Point(420, 38), // موقعه يمين زر البحث
                AutoSize = true // تمدد تلقائي
            };

            lblVehicleActiveVal = new Label // يعرض حالة صلاحية المركبة (فعّالة أم مشطوبة)
            {
                Text = "Status: ---", // نص ابتدائي قبل اختيار مركبة
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold), // خط عريض
                ForeColor = Color.DimGray, // لون رمادي محايد بالبداية (يتحول لأخضر أو أحمر لاحقاً)
                Location = new Point(760, 38), // موقعه يمين تفاصيل المركبة
                AutoSize = true // تمدد تلقائي
            };

            pnlForm.Controls.AddRange(new Control[] { lblPlate, txtPlateSearch, btnFindVehicle, lblVehicleDetailsVal, lblVehicleActiveVal }); // إضافة جميع عناصر الخطوة الأولى دفعة واحدة

            Panel pnlLine = new Panel { Location = new Point(14, 70), Size = new Size(950, 1), BackColor = Color.LightGray }; // خط أفقي فاصل بارتفاع 1 بكسل بين الخطوة 1 والخطوة 2
            pnlForm.Controls.Add(pnlLine); // إضافة الخط الفاصل للبطاقة

            // Step 2: Record Accident Details (الخطوة 2: تسجيل تفاصيل الحادث)
            Label lblStep2 = new Label // عنوان الخطوة الثانية
            {
                Text = "2. Record Traffic Accident Details", // نص العنوان
                Font = new Font("Segoe UI", 10F, FontStyle.Bold), // خط عريض بحجم 10
                ForeColor = _clrDeepGold, // ذهبي داكن
                Location = new Point(14, 78), // موقعه أسفل الخط الفاصل
                AutoSize = true // تمدد تلقائي
            };
            pnlForm.Controls.Add(lblStep2); // إضافة العنوان للبطاقة

            // Row 1: Date, Location, Impact Point (السطر الأول: التاريخ والموقع وموضع الصدمة)
            Label lblDate = new Label { Text = "Accident Date *:", Font = new Font("Segoe UI", 9.5F), Location = new Point(14, 110), AutoSize = true }; // تسمية تاريخ الحادث (* إلزامي)
            dtpAccidentDate = new DateTimePicker { Font = new Font("Segoe UI", 9.5F), Location = new Point(135, 107), Size = new Size(180, 26), Format = DateTimePickerFormat.Short, MaxDate = DateTime.Now }; // صيغة مختصرة وMaxDate لمنع تسجيل حادث بتاريخ مستقبلي

            Label lblLoc = new Label { Text = "Location *:", Font = new Font("Segoe UI", 9.5F), Location = new Point(335, 110), AutoSize = true }; // تسمية موقع الحادث
            txtLocation = new TextBox { Font = new Font("Segoe UI", 9.5F), Location = new Point(415, 107), Size = new Size(220, 26) }; // مربع إدخال موقع الحادث

            Label lblImpact = new Label { Text = "Impact Point *:", Font = new Font("Segoe UI", 9.5F), Location = new Point(655, 110), AutoSize = true }; // تسمية موضع الصدمة
            cmbImpactPoint = new ComboBox { Font = new Font("Segoe UI", 9.5F), Location = new Point(760, 107), Size = new Size(175, 26), DropDownStyle = ComboBoxStyle.DropDownList }; // DropDownList يمنع إدخال نص حر خارج الخيارات
            cmbImpactPoint.Items.AddRange(new object[] { "Front", "Rear", "Left Side", "Right Side", "Rollover", "Multiple" }); // تعبئة مواضع الصدمة المعتمدة
            cmbImpactPoint.SelectedIndex = 0; // اختيار أول عنصر افتراضياً لمنع بقاء SelectedItem بقيمة null

            pnlForm.Controls.AddRange(new Control[] { lblDate, dtpAccidentDate, lblLoc, txtLocation, lblImpact, cmbImpactPoint }); // إضافة السطر الأول للبطاقة

            // Row 2: Severity Level, Repair Cost, Police Report No (السطر الثاني: الشدة والتكلفة والمحضر)
            Label lblSev = new Label { Text = "Severity Level *:", Font = new Font("Segoe UI", 9.5F), Location = new Point(14, 148), AutoSize = true }; // تسمية شدة الحادث
            cmbSeverity = new ComboBox { Font = new Font("Segoe UI", 9.5F), Location = new Point(135, 145), Size = new Size(245, 26), DropDownStyle = ComboBoxStyle.DropDownList }; // قائمة اختيار مستوى الشدة
            cmbSeverity.Items.AddRange(new object[] // ترتيب العناصر حرج لأن القيمة الرقمية تُحسب بـ (SelectedIndex + 1) لتوافق enSeverityLevel (1..4)
            {
                "1 - Minor (Scratches / Light)", // 1: حادث بسيط (خدوش / أضرار خفيفة)
                "2 - Moderate (Repairable Body)", // 2: متوسط (هيكل قابل للإصلاح)
                "3 - Severe (Major Structural)", // 3: خطير (ضرر هيكلي كبير)
                "4 - Total Loss (Scrapped / Deactivate)" // 4: شطب / خسارة كلية (يُعطّل المركبة تلقائياً بالقاعدة)
            });
            cmbSeverity.SelectedIndex = 0; // تحديد المستوى الأول افتراضياً

            Label lblCost = new Label { Text = "Repair Cost ($):", Font = new Font("Segoe UI", 9.5F), Location = new Point(400, 148), AutoSize = true }; // تسمية تكلفة الإصلاح
            numRepairCost = new NumericUpDown { Font = new Font("Segoe UI", 9.5F), Location = new Point(510, 145), Size = new Size(125, 26), DecimalPlaces = 2, Maximum = 1000000, ThousandsSeparator = true }; // خانتان عشريتان، حد أقصى مليون، مع فواصل آلاف لتسهيل القراءة

            Label lblPolice = new Label { Text = "Police Report #:", Font = new Font("Segoe UI", 9.5F), Location = new Point(655, 148), AutoSize = true }; // تسمية رقم محضر الشرطة
            txtPoliceReportNo = new TextBox { Font = new Font("Segoe UI", 9.5F), Location = new Point(760, 145), Size = new Size(175, 26) }; // مربع رقم محضر الشرطة (اختياري)

            pnlForm.Controls.AddRange(new Control[] { lblSev, cmbSeverity, lblCost, numRepairCost, lblPolice, txtPoliceReportNo }); // إضافة السطر الثاني للبطاقة

            // Row 3: Driver Lookup (Optional) (السطر الثالث: تحديد السائق اختيارياً)
            Label lblDriver = new Label { Text = "Driver National No:", Font = new Font("Segoe UI", 9.5F), Location = new Point(14, 186), AutoSize = true }; // تسمية الرقم الوطني للسائق
            txtDriverNationalNo = new TextBox { Font = new Font("Segoe UI", 9.5F), Location = new Point(135, 183), Size = new Size(150, 26) }; // مربع إدخال الرقم الوطني للسائق
            btnFindDriver = _CreateGoldButton("Find Driver", 293, 182, 100, BtnFindDriver_Click); // زر البحث عن السائق في جدول Drivers
            btnUseOwnerDriver = _CreateGoldButton("Owner Was Driving", 400, 182, 145, BtnUseOwnerDriver_Click); // اختصار يعبّئ الرقم الوطني لمالك المركبة تلقائياً ويبحث عنه

            lblDriverNameVal = new Label // يعرض نتيجة البحث عن السائق
            {
                Text = "Driver: Not Specified (Optional)", // يوضّح أن السائق اختياري
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold), // خط عريض
                ForeColor = Color.DimGray, // لون رمادي محايد بالبداية
                Location = new Point(560, 186), // موقعه يمين الأزرار
                AutoSize = true // تمدد تلقائي
            };

            pnlForm.Controls.AddRange(new Control[] { lblDriver, txtDriverNationalNo, btnFindDriver, btnUseOwnerDriver, lblDriverNameVal }); // إضافة السطر الثالث للبطاقة

            // Row 4: Description + Save & Show All Buttons (السطر الرابع: الوصف وأزرار الحفظ وعرض الكل)
            Label lblDesc = new Label { Text = "Description *:", Font = new Font("Segoe UI", 9.5F), Location = new Point(14, 226), AutoSize = true }; // تسمية وصف الحادث (* إلزامي)
            txtDescription = new TextBox { Font = new Font("Segoe UI", 9.5F), Location = new Point(135, 223), Size = new Size(505, 26) }; // مربع عريض لوصف تفاصيل الضرر

            btnSaveAccident = _CreateGoldButton("Save Accident", 655, 221, 150, BtnSaveAccident_Click); // إنشاء زر الحفظ الذهبي وربطه بدالة الحفظ
            btnSaveAccident.Height = 32; // رفع ارتفاعه من 28 إلى 32 لتمييزه كإجراء رئيسي

            btnShowAll = new Button // زر ثانوي أبيض لإلغاء التصفية وعرض جميع الحوادث
            {
                Text = "Show All", // نص الزر
                Font = new Font("Segoe UI", 9F, FontStyle.Bold), // خط عريض صغير
                BackColor = Color.White, // خلفية بيضاء
                ForeColor = _clrDarkCharcoal, // نص داكن
                FlatStyle = FlatStyle.Flat, // نمط مسطح
                Location = new Point(815, 221), // يمين زر الحفظ بفاصل 10 بكسل
                Size = new Size(120, 32), // نفس ارتفاع زر الحفظ للتناسق
                Cursor = Cursors.Hand // مؤشر يد
            };
            btnShowAll.FlatAppearance.BorderColor = Color.Gray; // إطار رمادي
            btnShowAll.FlatAppearance.BorderSize = 1; // سماكة الإطار 1 بكسل
            btnShowAll.Click += (s, e) => // حدث إلغاء الفلترة وتصفير الاختيارات السابقة
            {
                _selectedVehicle = null; // فك ربط الشاشة بالمركبة المحددة
                _selectedDriverID = null; // تصفير السائق المحدد
                txtPlateSearch.Clear(); // مسح حقل بحث اللوحة
                txtDriverNationalNo.Clear(); // مسح حقل بحث السائق
                lblVehicleDetailsVal.Text = "Vehicle: All Vehicles"; // تحديث النص لبيان عرض كل المركبات
                lblVehicleActiveVal.Text = "Status: ---"; // إعادة ضبط نص الحالة
                lblVehicleActiveVal.ForeColor = Color.DimGray; // إعادة لون الحالة للرمادي
                lblDriverNameVal.Text = "Driver: Not Specified (Optional)"; // إعادة ضبط نص السائق
                lblDriverNameVal.ForeColor = Color.DimGray; // إعادة لون السائق للرمادي
                _LoadAccidents(); // استدعاء بدون معامل (الافتراضي -1) لإعادة عرض كافة الحوادث
            };

            pnlForm.Controls.AddRange(new Control[] { lblDesc, txtDescription, btnSaveAccident, btnShowAll }); // إضافة السطر الرابع للبطاقة

            Panel pnlSpacer = new Panel { Dock = DockStyle.Top, Height = 8, BackColor = Color.Transparent }; // فاصل عمودي شفاف بارتفاع 8 بكسل بين البطاقة والجدول
            dgvAccidents = _CreateStyledGrid(); // بناء الجدول بتنسيق موحّد وللقراءة فقط

            // ترتيب الإضافة مهم مع Dock: Fill يُضاف أولاً ليحجز المساحة الباقية، وآخر Top يُرسم بالأعلى
            this.Controls.Add(dgvAccidents); // يشغل كامل المنطقة السفلية المتبقية
            this.Controls.Add(pnlSpacer); // فاصل فوق الجدول
            this.Controls.Add(pnlForm); // بطاقة الإدخال أسفل العنوان
            this.Controls.Add(pnlTitle); // آخر عنصر مضاف يتربع بأعلى الشاشة
        }

        private Button _CreateGoldButton(string text, int x, int y, int width, EventHandler onClick) // Factory مساعدة لإنشاء أزرار ذهبية متطابقة دون تكرار الكود
        {
            Button btn = new Button // إنشاء زر جديد
            {
                Text = text, // نص الزر
                Font = new Font("Segoe UI", 9F, FontStyle.Bold), // خط عريض
                BackColor = _clrDarkCharcoal, // خلفية فحمية داكنة
                ForeColor = _clrWarmGold, // نص ذهبي دافئ
                FlatStyle = FlatStyle.Flat, // نمط مسطح عصري
                Location = new Point(x, y), // موقع الزر
                Size = new Size(width, 28), // عرض مخصص وارتفاع قياسي 28
                Cursor = Cursors.Hand // مؤشر يد عند التمرير
            };
            btn.FlatAppearance.BorderColor = _clrWarmGold; // إطار ذهبي
            btn.FlatAppearance.BorderSize = 1; // سماكة الإطار 1 بكسل
            btn.Click += onClick; // ربط حدث الضغط بالدالة الممررة
            return btn; // إرجاع الزر الجاهز
        }

        private DataGridView _CreateStyledGrid() // تجهيز جدول عرض موحد للقراءة فقط
        {
            DataGridView dgv = new DataGridView // إنشاء الجدول
            {
                Dock = DockStyle.Fill, // يشغل كامل المساحة السفلية المتبقية
                BackgroundColor = Color.White, // خلفية بيضاء
                BorderStyle = BorderStyle.FixedSingle, // إطار مفرد رفيع
                AllowUserToAddRows = false, // إخفاء صف الإضافة الفارغ بالأسفل
                AllowUserToDeleteRows = false, // منع الحذف المباشر بزر Delete من الكيبورد
                ReadOnly = true, // منع تعديل الخلايا مباشرة من الجدول
                SelectionMode = DataGridViewSelectionMode.FullRowSelect, // تحديد الصف بالكامل عند النقر
                MultiSelect = false, // السماح بتحديد سجل واحد فقط بكل مرة
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None, // إيقاف ضغط الأعمدة لاستعمال العروض الثابتة والتمرير الأفقي
                ScrollBars = ScrollBars.Both, // تفعيل شريطَي التمرير الأفقي والعمودي معاً
                RowHeadersVisible = false, // إخفاء عمود الترويسة الجانبي أقصى اليسار
                Font = new Font("Segoe UI", 9F) // خط خلايا الجدول
            };
            dgv.ColumnHeadersDefaultCellStyle.BackColor = _clrDarkCharcoal; // خلفية داكنة لعناوين الأعمدة
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = _clrWarmGold; // نص ذهبي لعناوين الأعمدة
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold); // خط عريض للعناوين
            dgv.ColumnHeadersDefaultCellStyle.WrapMode = DataGridViewTriState.False; // منع التفاف عناوين الأعمدة لأكثر من سطر
            dgv.DefaultCellStyle.WrapMode = DataGridViewTriState.False; // منع التفاف نصوص الخلايا لتوحيد ارتفاع الأسطر
            dgv.DefaultCellStyle.SelectionBackColor = Color.FromArgb(236, 222, 196); // تظليل ذهبي فاتح للصف المحدد
            dgv.DefaultCellStyle.SelectionForeColor = Color.Black; // نص أسود فوق التظليل الفاتح لوضوح القراءة
            dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(250, 249, 246); // تلوين متناوب للأسطر لراحة العين
            dgv.EnableHeadersVisualStyles = false; // ضرورية لإلغاء سمة ويندوز والسماح بتطبيق ألوان العناوين المخصصة
            dgv.ColumnHeadersHeight = 34; // ارتفاع صف العناوين
            dgv.RowTemplate.Height = 28; // ارتفاع كل صف بيانات
            return dgv; // إرجاع الجدول الجاهز
        }

        private clsVehicle _FindVehicleByPlate(string plate) // البحث عن المركبة برقم اللوحة وإرجاع كائنها الكامل
        {
            DataTable dt = clsVehicle.GetAllVehicles(); // جلب جدول كل المركبات من طبقة البزنس
            foreach (DataRow row in dt.Rows) // فحص الصفوف واحداً تلو الآخر
            {
                if (row["PlateNumber"].ToString().Equals(plate, StringComparison.OrdinalIgnoreCase)) // مقارنة اللوحة دون حساسية لحالة الأحرف (A == a)
                    return clsVehicle.Find(Convert.ToInt32(row["VehicleID"])); // تحويل VehicleID إلى int وإرجاع كامل بيانات المركبة
            }
            return null; // لم يُعثر على مركبة مطابقة للوحة المدخلة
        }

        private void BtnFindVehicle_Click(object sender, EventArgs e) // حدث النقر على زر البحث عن المركبة
        {
            string plate = txtPlateSearch.Text.Trim(); // قراءة رقم اللوحة مع قص الفراغات الزائدة
            if (string.IsNullOrEmpty(plate)) // Guard Clause لمنع البحث بنص فارغ
            {
                MessageBox.Show("Please enter a Plate Number.", "Input Required", MessageBoxButtons.OK, MessageBoxIcon.Warning); // تنبيه المستخدم
                return; // خروج مبكر
            }

            _selectedVehicle = _FindVehicleByPlate(plate); // البحث وتخزين المركبة المختارة على مستوى الكلاس
            if (_selectedVehicle == null) // معالجة عدم وجود المركبة
            {
                lblVehicleDetailsVal.Text = "Vehicle: Not Found"; // عرض رسالة عدم العثور
                lblVehicleActiveVal.Text = "Status: ---"; // تصفير الحالة
                MessageBox.Show("Vehicle not found.", "Not Found", MessageBoxButtons.OK, MessageBoxIcon.Error); // إشعار خطأ
                return; // خروج
            }

            lblVehicleDetailsVal.Text = $"Vehicle: {_selectedVehicle.PlateNumber} ({_selectedVehicle.Make} {_selectedVehicle.Model})"; // عرض اللوحة والماركة والموديل
            lblVehicleActiveVal.Text = _selectedVehicle.IsActive ? "Status: ACTIVE" : "Status: INACTIVE (SCRAPPED)"; // إظهار إن كانت نشطة أم مشطوبة بحادث سابق
            lblVehicleActiveVal.ForeColor = _selectedVehicle.IsActive ? Color.FromArgb(22, 101, 52) : Color.FromArgb(185, 28, 28); // أخضر للنشطة وأحمر للمشطوبة

            _LoadAccidents(_selectedVehicle.VehicleID); // تصفية الجدول السفلي لعرض حوادث هذه المركبة فقط
        }

        private void BtnFindDriver_Click(object sender, EventArgs e) // حدث النقر على زر البحث عن السائق
        {
            string natNo = txtDriverNationalNo.Text.Trim(); // قراءة الرقم الوطني للسائق بعد قص الفراغات
            if (string.IsNullOrEmpty(natNo)) // لأن السائق اختياري: تركه فارغاً يمسح السائق المختار ويحفظ NULL بالقاعدة
            {
                _selectedDriverID = null; // إعادة تعيين المعرّف إلى null
                lblDriverNameVal.Text = "Driver: Not Specified (Optional)"; // تحديث النص الإرشادي
                lblDriverNameVal.ForeColor = Color.DimGray; // لون رمادي محايد
                return; // خروج
            }

            string driverName = ""; // متغير فارغ ستملؤه الدالة التالية باسم السائق عبر معامل ref
            int driverID = clsVehicleAccident.FindDriverByNationalNo(natNo, ref driverName); // ref تسمح بإرجاع الاسم بجانب المعرّف باستدعاء واحد
            if (driverID == -1) // -1 تعني أن الشخص غير مسجّل كسائق في جدول Drivers
            {
                _selectedDriverID = null; // منع ربط الحادث بسائق سابق بالخطأ
                lblDriverNameVal.Text = "Driver: Not Registered in Drivers Table"; // رسالة واضحة على الواجهة
                lblDriverNameVal.ForeColor = Color.FromArgb(185, 28, 28); // أحمر للتنبيه
                MessageBox.Show("No registered driver found with this National No.", "Driver Not Found", MessageBoxButtons.OK, MessageBoxIcon.Warning); // تنبيه للموظف
                return; // خروج
            }

            _selectedDriverID = driverID; // حفظ معرّف السائق الصالح لتمريره عند الحفظ
            lblDriverNameVal.Text = $"Driver: {driverName} (ID: {driverID})"; // عرض اسم السائق ورقمه للتأكيد
            lblDriverNameVal.ForeColor = Color.FromArgb(22, 101, 52); // أخضر لتأكيد نجاح الربط
        }

        private void BtnUseOwnerDriver_Click(object sender, EventArgs e) // زر اختصار يضع مالك المركبة الحالي كسائق وقت الحادث
        {
            if (_selectedVehicle == null || _selectedVehicle.OwnerInfo == null) // التأكد من اختيار مركبة وتوفر معلومات مالكها أولاً
            {
                MessageBox.Show("Please find a vehicle first.", "Vehicle Required", MessageBoxButtons.OK, MessageBoxIcon.Warning); // تنبيه
                return; // خروج
            }

            txtDriverNationalNo.Text = _selectedVehicle.OwnerInfo.NationalNo; // نسخ الرقم الوطني للمالك إلى مربع بحث السائق
            BtnFindDriver_Click(sender, e); // إعادة استخدام دالة البحث نفسها للتأكد أنه مسجّل بجدول Drivers دون تكرار الكود
        }

        private void BtnSaveAccident_Click(object sender, EventArgs e) // حدث النقر على زر حفظ سجل الحادث
        {
            if (_selectedVehicle == null) // التحقق 1: لا يجوز حفظ حادث دون تحديد مركبة
            {
                MessageBox.Show("Please find and select a vehicle first.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning); // تنبيه
                return; // إيقاف الحفظ
            }

            if (string.IsNullOrWhiteSpace(txtLocation.Text)) // التحقق 2: منع موقع فارغ أو مسافات فقط
            {
                MessageBox.Show("Please enter the accident location.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning); // تنبيه
                return; // إيقاف الحفظ
            }

            if (string.IsNullOrWhiteSpace(txtDescription.Text)) // التحقق 3: منع وصف فارغ لتفاصيل الضرر
            {
                MessageBox.Show("Please enter the accident description and damage details.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning); // تنبيه
                return; // إيقاف الحفظ
            }

            byte severityValue = (byte)(cmbSeverity.SelectedIndex + 1); // تحويل فهرس القائمة (0..3) إلى رقم مستوى الشدة (1..4) من نوع byte
            if (severityValue == 4) // عند اختيار خسارة كلية (Total Loss) نعرض تحذيراً شديداً لأنها تُخرج المركبة من الخدمة
            {
                DialogResult confirm = MessageBox.Show( // رسالة تأكيد نعم/لا لأن الإجراء يعطّل المركبة ويمنع نقل ملكيتها مستقبلاً
                    "WARNING: Selecting '4 - Total Loss (Scrapped)' will permanently mark this vehicle as INACTIVE and block future ownership transfers.\n\nAre you sure you want to proceed?", // نص التحذير
                    "Confirm Total Loss / Scrapped Vehicle", // عنوان الرسالة
                    MessageBoxButtons.YesNo, // خيارا التأكيد والإلغاء
                    MessageBoxIcon.Warning); // أيقونة تحذير

                if (confirm != DialogResult.Yes) // إلغاء عملية الحفظ إذا تراجع الموظف
                    return; // خروج دون حفظ
            }

            clsVehicleAccident accident = new clsVehicleAccident // إنشاء كائن الحادث وتعبئة خصائصه عبر Object Initializer
            {
                VehicleID = _selectedVehicle.VehicleID, // ربط الحادث بمعرّف المركبة المختارة
                DriverID = _selectedDriverID, // معرّف السائق المسجل (أو null إذا كان غير محدد)
                AccidentDate = dtpAccidentDate.Value, // تاريخ وقوع الحادث
                Location = txtLocation.Text.Trim(), // الموقع بعد قص الفراغات
                ImpactPoint = cmbImpactPoint.SelectedItem.ToString(), // موضع الصدمة المختار
                SeverityLevel = (clsVehicleAccident.enSeverityLevel)severityValue, // تحويل رقم byte (Casting) إلى قيمة الـ enum المقابلة
                RepairCost = numRepairCost.Value, // تكلفة الإصلاح (decimal)
                PoliceReportNo = txtPoliceReportNo.Text.Trim(), // رقم محضر الشرطة (قد يكون نصاً فارغاً)
                Description = txtDescription.Text.Trim(), // وصف الحادث والأضرار
                CreatedByUserID = clsGlobal.CurrentUser != null ? clsGlobal.CurrentUser.UserID : 1 // توثيق الموظف المسجّل (أو 1 احتياطياً)
            };

            if (accident.AddNew()) // تنفيذ الإضافة بقاعدة البيانات عبر طبقة البزنس
            {
                if (severityValue == 4) // بحالة الخسارة الكلية: إعادة تحميل المركبة لعكس تعطيلها التلقائي (IsActive = False)
                {
                    _selectedVehicle = clsVehicle.Find(_selectedVehicle.VehicleID); // تحديث كائن المركبة بالذاكرة بعد تعديله تلقائياً في SQL
                    lblVehicleActiveVal.Text = "Status: INACTIVE (SCRAPPED)"; // تحديث نص الحالة على الشاشة فوراً
                    lblVehicleActiveVal.ForeColor = Color.FromArgb(185, 28, 28); // تحويل اللون للأحمر للدلالة على الشطب
                    MessageBox.Show( // إبلاغ الموظف بحفظ الحادث وتعطيل المركبة معاً
                        "Total Loss accident recorded! The vehicle has been automatically deactivated (IsActive = False).",
                        "Accident Recorded & Vehicle Deactivated",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
                else // للحوادث العادية من المستوى 1 إلى 3 (المركبة تبقى فعّالة)
                {
                    MessageBox.Show("Traffic accident recorded successfully!", "Saved", MessageBoxButtons.OK, MessageBoxIcon.Information); // رسالة نجاح عادية
                }

                txtLocation.Clear(); // تفريغ الموقع لتجهيز الشاشة لإدخال جديد
                txtPoliceReportNo.Clear(); // تفريغ رقم المحضر
                txtDescription.Clear(); // تفريغ الوصف
                numRepairCost.Value = 0; // تصفير تكلفة الإصلاح
                _LoadAccidents(_selectedVehicle.VehicleID); // تحديث الجدول ليظهر الحادث الجديد فوراً لهذه المركبة
            }
            else // في حال فشل الحفظ في قاعدة البيانات
            {
                MessageBox.Show("Failed to save accident record.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); // رسالة خطأ
            }
        }

        private void _LoadAccidents(int vehicleID = -1) // معامل اختياري: -1 يعرض كل الحوادث، وأي رقم آخر يعرض حوادث تلك المركبة فقط
        {
            if (vehicleID != -1) // عند تمرير معرّف مركبة محدد
                dgvAccidents.DataSource = clsVehicleAccident.GetVehicleAccidents(vehicleID); // جلب حوادث هذه المركبة فقط
            else // عند عدم تمرير معرّف (أو تمرير -1)
                dgvAccidents.DataSource = clsVehicleAccident.GetAllAccidents(); // جلب كافة الحوادث المسجّلة في النظام

            foreach (DataGridViewColumn col in dgvAccidents.Columns) // المرور على كل أعمدة الجدول المولّدة
                col.Width = 145; // توحيد عرض افتراضي مريح يتكامل مع شريط التمرير الأفقي

            if (dgvAccidents.Columns.Contains("AccidentID")) dgvAccidents.Columns["AccidentID"].Width = 90; // تصغير عمود المعرّف لعدم الحاجة لعرض كبير
            if (dgvAccidents.Columns.Contains("SeverityLevel")) dgvAccidents.Columns["SeverityLevel"].Visible = false; // إخفاء الرقم الداخلي والاكتفاء بعمود النص المفسَّر
            if (dgvAccidents.Columns.Contains("Severity")) dgvAccidents.Columns["Severity"].Width = 185; // توسيع عمود شدة الحادث النصي
            if (dgvAccidents.Columns.Contains("Location")) dgvAccidents.Columns["Location"].Width = 180; // توسيع عمود الموقع
            if (dgvAccidents.Columns.Contains("Description")) dgvAccidents.Columns["Description"].Width = 260; // توسيع عمود الوصف لتظهر تفاصيل الضرر بوضوح
        }
    }
}