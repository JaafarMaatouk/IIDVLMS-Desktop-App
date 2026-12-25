using DVLD_BussnessLayer; // استيراد طبقة البزنس للوصول إلى كلاسات clsVehicle وclsPerson وclsLicenseClass
using DVLD_PresentationLayer.GlobalClasses; // استيراد الكلاسات العامة مثل clsGlobal للوصول للمستخدم الحالي المسجّل دخوله
using System; // مكتبة الأساس في .NET (توفّر Action وDateTime وMath وConvert وEventArgs)
using System.Data; // مكتبة التعامل مع الجداول بالذاكرة (DataTable) لربط قائمة فئات الرخص
using System.Drawing; // مكتبة الألوان والخطوط والأحجام والإحداثيات (Color, Font, Point, Size)
using System.Windows.Forms; // مكتبة عناصر واجهات Windows Forms (Form, Panel, Label, TextBox, Button, ComboBox...)

namespace DVLD_PresentationLayer.Vehicles // نطاق الأسماء الخاص بشاشات إدارة المركبات داخل طبقة العرض
{
    public partial class frmAddUpdateVehicle : Form // شاشة تسجيل مركبة جديدة أو تعديل بيانات مركبة مسجلة مسبقاً (partial لأن Designer يكملها بملف آخر)
    {
        public enum enMode { AddNew = 0, Update = 1 } // تعداد يحدد وضع عمل الفورم (0 = إضافة جديدة، 1 = تعديل سجل قائم)

        private enMode _mode = enMode.AddNew; // الوضع الافتراضي عند إنشاء الفورم هو وضع الإضافة الجديدة
        private int _vehicleID = -1; // معرّف المركبة بوضع التعديل (-1 تعني عدم وجود معرّف مركبة محددة بعد)
        private clsVehicle _vehicle; // كائن المركبة الذي يحمل كل بياناتها للقراءة أو التعديل أو الحفظ بقاعدة البيانات
        private clsPerson _selectedOwner; // كائن المالك المختار بعد البحث عنه (للحصول على PersonID عند الحفظ)
        private readonly Action _onSavedCallback; // دالة Callback اختيارية (بلا معاملات) لتحديث جدول المركبات تلقائياً بعد نجاح الحفظ

        private readonly Color _clrDarkCharcoal = Color.FromArgb(28, 34, 42); // اللون الفحمي الداكن للهوية (readonly لأن FromArgb تُحسب وقت التشغيل ولا تقبل const)
        private readonly Color _clrWarmGold = Color.FromArgb(212, 163, 89); // اللون الذهبي الدافئ الأساسي للأزرار والعناصر المميزة
        private readonly Color _clrIvoryBg = Color.FromArgb(247, 246, 242); // لون الخلفية العاجي الفاتح لكامل الشاشة

        // عناصر العنوان وبطاقة المالك (البطاقة 1)
        private Label lblFormTitle; // عنوان الشاشة ويتغير ديناميكياً بين الإضافة والتعديل
        private TextBox txtOwnerSearch; // مربع إدخال الرقم الوطني أو معرّف الشخص للبحث عن المالك
        private Button btnFindOwner; // زر تنفيذ البحث عن المالك
        private Label lblOwnerNameVal; // لعرض الاسم الكامل للمالك المختار
        private Label lblOwnerNationalNoVal; // لعرض الرقم الوطني للمالك المختار
        private Label lblOwnerPhoneVal; // لعرض رقم هاتف المالك المختار

        // البطاقة 2: البيانات الأساسية والتسجيلية الموجودة مسبقاً
        private TextBox txtPlateNumber; // حقل رقم لوحة المركبة (فريد ولا يُسمح بتكراره في القاعدة)
        private TextBox txtChassisNumber; // حقل رقم الشاصي / VIN (فريد ولا يُسمح بتكراره في القاعدة)
        private TextBox txtMake; // حقل الشركة المصنّعة (الماركة مثل Toyota)
        private TextBox txtModel; // حقل الطراز / الموديل (مثل Corolla)
        private NumericUpDown numYear; // أداة رقمية لسنة الصنع (تمنع كتابة نصوص وتفرض نطاقاً زمنياً محدداً)
        private TextBox txtColor; // حقل لون المركبة
        private ComboBox cmbFuelType; // قائمة نوع الوقود (اختيار Electric يقفل حقول المحرك والخزان تلقائياً)
        private ComboBox cmbLicenseClass; // قائمة فئة رخصة القيادة المطلوبة لقيادة هذه المركبة (تُملأ من SQL)
        private CheckBox chkIsActive; // خانة تحديد حالة تسجيل المركبة (نشطة أم مشطوبة/معطلة)

        // البطاقة 3: المواصفات الفنية والميكانيكية والهيكلية الجديدة
        private ComboBox cmbBodyType; // نوع الهيكل (سيدان، SUV، شاحنة... يُقفل عند التعديل)
        private NumericUpDown numDoors; // عدد الأبواب (ثابت هيكلياً ويُقفل عند التعديل)
        private NumericUpDown numSeats; // عدد المقاعد (ثابت هيكلياً ويُقفل عند التعديل)
        private NumericUpDown numEngineCC; // سعة المحرك بالسنتيمتر المكعب (CC)
        private Label lblEngineLimitHint; // نص إرشادي أسفل حقل المحرك يعرض النطاق القانوني المسموح لتبديل المحرك
        private NumericUpDown numCylinders; // عدد الأسطوانات (السلندرات)
        private NumericUpDown numHorsepower; // القدرة الحصانية (HP)
        private NumericUpDown numTorque; // عزم الدوران (Nm)
        private ComboBox cmbTransmission; // نوع ناقل الحركة (القير)
        private ComboBox cmbDriveType; // نظام الدفع (أمامي، خلفي، كلي، رباعي)
        private NumericUpDown numFuelTank; // سعة خزان الوقود باللتر
        private NumericUpDown numCurbWeight; // الوزن الفارغ للمركبة بالكيلوغرام
        private Button btnSave; // زر حفظ مركبة جديدة أو تحديث بيانات المركبة الحالية حسب _mode
        private Button btnReset; // زر تفريغ الحقول (يظهر فقط بوضع الإضافة ويُخفى بوضع التعديل)

        // المُنشئ الأول: مخصص لوضع إضافة مركبة جديدة (Constructor Overloading)
        public frmAddUpdateVehicle(Action onSavedCallback = null) // معامل اختياري (= null) لتعمل الشاشة مدمجة بالـ Dashboard أو مستقلة
        {
            InitializeComponent(); // استدعاء التهيئة الأساسية للفورم المولّدة تلقائياً بملف Designer.cs
            _mode = enMode.AddNew; // تثبيت الوضع على الإضافة الجديدة
            _onSavedCallback = onSavedCallback; // الاحتفاظ بمرجع دالة التحديث لاستدعائها بعد نجاح الحفظ
            _BuildUI(); // بناء وتنسيق كافة البطاقات والعناصر برمجياً
            _LoadLicenseClasses(); // جلب فئات الرخص من قاعدة البيانات وتعبئة القائمة المنسدلة
            _ResetDefaultValues(); // إنشاء كائن clsVehicle جديد وضبط القيم الافتراضية لكل الحقول
        }

        // المُنشئ الثاني: مخصص لوضع تعديل مركبة موجودة بناءً على معرّفها
        public frmAddUpdateVehicle(int vehicleID, Action onSavedCallback = null)
        {
            InitializeComponent(); // استدعاء التهيئة الأساسية للفورم من Designer.cs
            _mode = enMode.Update; // تثبيت الوضع على التعديل
            _vehicleID = vehicleID; // حفظ معرّف المركبة المراد تحميلها وتعديلها
            _onSavedCallback = onSavedCallback; // الاحتفاظ بدالة التحديث لإعلام القائمة بعد الحفظ
            _BuildUI(); // بناء وتنسيق عناصر الواجهة برمجياً
            _LoadLicenseClasses(); // يجب تحميل الفئات قبل _LoadVehicleData حتى تعمل مطابقة SelectedValue بنجاح
            _LoadVehicleData(); // جلب بيانات المركبة من القاعدة وتعبئة الحقول وتطبيق الأقفال والحدود القانونية
        }

        private void _BuildUI() // دالة بناء كافة مكونات الواجهة وتنسيقها برمجياً بدون Designer
        {
            this.BackColor = _clrIvoryBg; // ضبط لون خلفية الفورم على العاجي الفاتح
            this.AutoScroll = true; // تفعيل شريط التمرير تلقائياً إذا كان ارتفاع البطاقات أكبر من شاشة المستخدم
            this.Padding = new Padding(8, 10, 12, 16); // هوامش داخلية تفصل البطاقات عن حواف الفورم (يسار، أعلى، يمين، أسفل)

            Panel pnlHeader = new Panel // شريط علوي شفاف يحتوي عنوان الشاشة
            {
                Dock = DockStyle.Top, // تثبيت الشريط بأعلى الفورم مع تمدده بعرض الشاشة الكامل
                Height = 42, // ارتفاع الشريط بالبكسل
                BackColor = Color.Transparent // خلفية شفافة لتظهر خلفية الفورم العاجية من تحتها
            };

            lblFormTitle = new Label // عنوان الشاشة الرئيسي
            {
                Text = _mode == enMode.AddNew ? "Register New Vehicle" : $"Update Vehicle Info (ID: {_vehicleID})", // تغيير نص العنوان تلقائياً حسب الوضع الحالي
                Font = new Font("Segoe UI", 15F, FontStyle.Bold), // خط عريض بحجم 15 نقطة
                ForeColor = _clrDarkCharcoal, // لون النص فحمي داكن لوضوح التباين
                Location = new Point(2, 4), // موقع العنوان داخل الشريط (X=2, Y=4)
                AutoSize = true // تمدد حجم الليبل تلقائياً على قد النص حتى لا يُقص
            };
            pnlHeader.Controls.Add(lblFormTitle); // إضافة العنوان إلى شريط العنوان

            // ==========================================
            // 1. بطاقة تعريف مالك المركبة
            // ==========================================
            Panel pnlOwner = new Panel // البطاقة البيضاء الأولى الخاصة بتحديد المالك
            {
                Dock = DockStyle.Top, // تثبيت البطاقة أسفل العنوان بعرض كامل
                Height = 132, // ارتفاع البطاقة
                BackColor = Color.White, // خلفية بيضاء لإبراز البطاقة فوق الخلفية العاجية
                BorderStyle = BorderStyle.FixedSingle // إطار رفيع مفرد يحدد حدود البطاقة
            };

            Label lblOwnerHeader = new Label // عنوان البطاقة الأولى
            {
                Text = "1. Vehicle Owner Identification", // نص العنوان
                Font = new Font("Segoe UI", 10.5F, FontStyle.Bold), // خط عريض بحجم 10.5
                ForeColor = Color.FromArgb(166, 120, 46), // ذهبي داكن لوضوح القراءة فوق الخلفية البيضاء
                Location = new Point(15, 10), // موقعه أعلى يسار البطاقة
                AutoSize = true // ضبط الحجم تلقائياً حسب النص
            };
            pnlOwner.Controls.Add(lblOwnerHeader); // إضافة عنوان البطاقة داخلها

            Label lblSearchPrompt = new Label // نص إرشادي بجانب مربع البحث عن المالك
            {
                Text = "Owner National No or Person ID:", // يقبل الرقم الوطني أو معرّف الشخص
                Font = new Font("Segoe UI", 9.5F), // خط عادي بحجم 9.5
                ForeColor = _clrDarkCharcoal, // لون داكن للنص
                Location = new Point(15, 45), // موقعه بمحاذاة مربع البحث (إزاحة +3 عمودياً لتوسيط السطر)
                AutoSize = true // منع اقتصاص النص
            };
            pnlOwner.Controls.Add(lblSearchPrompt); // إضافة النص الإرشادي للبطاقة

            txtOwnerSearch = new TextBox // مربع إدخال نص البحث عن المالك
            {
                Font = new Font("Segoe UI", 10F), // خط بحجم 10
                Location = new Point(220, 42), // موقعه بجانب النص الإرشادي
                Size = new Size(200, 27) // أبعاد المربع (عرض 200 × ارتفاع 27)
            };
            pnlOwner.Controls.Add(txtOwnerSearch); // إضافة مربع البحث للبطاقة

            btnFindOwner = new Button // زر تنفيذ البحث عن المالك
            {
                Text = "Find Owner", // النص الظاهر على الزر
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold), // خط عريض للزر
                BackColor = _clrDarkCharcoal, // خلفية داكنة للزر
                ForeColor = _clrWarmGold, // نص ذهبي للزر
                FlatStyle = FlatStyle.Flat, // نمط مسطح عصري بدون بروز ويندوز ثلاثي الأبعاد
                Location = new Point(430, 41), // موقعه مباشرة يمين مربع البحث
                Size = new Size(115, 29), // أبعاد الزر
                Cursor = Cursors.Hand // تغيير مؤشر الماوس إلى يد عند التمرير فوق الزر
            };
            btnFindOwner.FlatAppearance.BorderColor = _clrWarmGold; // لون إطار الزر المسطح (ذهبي)
            btnFindOwner.FlatAppearance.BorderSize = 1; // سماكة إطار الزر (1 بكسل)
            btnFindOwner.Click += BtnFindOwner_Click; // ربط حدث النقر بدالة البحث عن المالك
            pnlOwner.Controls.Add(btnFindOwner); // إضافة الزر للبطاقة

            lblOwnerNameVal = _AddInfoField(pnlOwner, "Full Name:", "Not Selected", 15, 88, 340); // حقل عرض الاسم الكامل وإرجاع Label القيمة للتحديث لاحقاً
            lblOwnerNationalNoVal = _AddInfoField(pnlOwner, "National No:", "---", 380, 88, 210); // حقل عرض الرقم الوطني بحد أقصى للعرض 210
            lblOwnerPhoneVal = _AddInfoField(pnlOwner, "Phone:", "---", 610, 88, 220); // حقل عرض رقم الهاتف بحد أقصى للعرض 220

            Panel pnlSpacer1 = new Panel // فاصل شفاف بارتفاع 10 بكسل بين البطاقة الأولى والثانية
            {
                Dock = DockStyle.Top, // يترتب عمودياً مع باقي البطاقات
                Height = 10, // مسافة الفراغ العمودي
                BackColor = Color.Transparent // شفاف لتظهر خلفية الفورم
            };

            // ==========================================
            // 2. بطاقة البيانات الأساسية والتسجيلية (بدون حذف أي حقل)
            // ==========================================
            Panel pnlSpecs = new Panel // البطاقة البيضاء الثانية لبيانات التسجيل والهوية
            {
                Dock = DockStyle.Top, // تثبيت بعرض كامل أسفل الفاصل الأول
                Height = 250, // ارتفاع البطاقة
                BackColor = Color.White, // خلفية بيضاء
                BorderStyle = BorderStyle.FixedSingle // إطار رفيع مفرد
            };

            Label lblSpecsHeader = new Label // عنوان البطاقة الثانية
            {
                Text = "2. Registration & Identity Specifications", // نص العنوان
                Font = new Font("Segoe UI", 10.5F, FontStyle.Bold), // خط عريض
                ForeColor = Color.FromArgb(166, 120, 46), // ذهبي داكن متوافق مع الخلفية البيضاء
                Location = new Point(15, 10), // موقعه أعلى يسار البطاقة
                AutoSize = true // تمدد تلقائي
            };
            pnlSpecs.Controls.Add(lblSpecsHeader); // إضافة عنوان البطاقة الثانية

            // العمود الأيسر: بيانات هوية المركبة والتعريف بها
            txtPlateNumber = _AddTextInput(pnlSpecs, "Plate Number *:", 15, 45); // حقل رقم اللوحة (* تشير أنه إلزامي)
            txtChassisNumber = _AddTextInput(pnlSpecs, "Chassis Number (VIN) *:", 15, 90); // حقل رقم الشاصي الفريد
            txtMake = _AddTextInput(pnlSpecs, "Manufacturer (Make) *:", 15, 135); // حقل الشركة المصنّعة
            txtModel = _AddTextInput(pnlSpecs, "Model *:", 15, 180); // حقل الطراز/الموديل

            // العمود الأيمن: سنة الصنع واللون والوقود والفئة المطلوبة
            numYear = _AddNumericInput(pnlSpecs, "Manufacture Year *:", 460, 45, 1970, DateTime.Now.Year + 1, DateTime.Now.Year); // عداد السنة من 1970 وحتى السنة القادمة (+1 لطرازات العام التالي)
            txtColor = _AddTextInput(pnlSpecs, "Color *:", 460, 90); // حقل لون المركبة
            cmbFuelType = _AddComboInput(pnlSpecs, "Fuel Type *:", 460, 135, new object[] { "Gasoline", "Diesel", "Hybrid", "Electric", "LPG / Gas" }); // قائمة أنواع الوقود المعتمدة
            cmbFuelType.SelectedIndexChanged += CmbFuelType_SelectedIndexChanged; // ربط حدث تغيير الوقود لتعطيل حقول المحرك والخزان عند اختيار Electric
            cmbLicenseClass = _AddComboInput(pnlSpecs, "Required License Class *:", 460, 180, null); // تمرير null لأن عناصرها ستُحمّل لاحقاً من قاعدة البيانات

            Panel pnlSpacer2 = new Panel // فاصل عمودي شفاف بين البطاقة الثانية والثالثة
            {
                Dock = DockStyle.Top, // يترتب عمودياً
                Height = 10, // ارتفاع الفاصل 10 بكسل
                BackColor = Color.Transparent // شفاف
            };

            // ==========================================
            // 3. بطاقة المواصفات الفنية والميكانيكية والهيكلية الكاملة
            // ==========================================
            Panel pnlTech = new Panel // البطاقة البيضاء الثالثة للمواصفات الميكانيكية وأزرار الحفظ
            {
                Dock = DockStyle.Top, // تثبيت بعرض كامل أسفل الفاصل الثاني
                Height = 365, // ارتفاع البطاقة
                BackColor = Color.White, // خلفية بيضاء
                BorderStyle = BorderStyle.FixedSingle // إطار رفيع مفرد
            };

            Label lblTechHeader = new Label // عنوان البطاقة الثالثة
            {
                Text = "3. Mechanical, Engine & Structural Specifications", // نص العنوان
                Font = new Font("Segoe UI", 10.5F, FontStyle.Bold), // خط عريض
                ForeColor = Color.FromArgb(166, 120, 46), // ذهبي داكن
                Location = new Point(15, 10), // موقعه أعلى يسار البطاقة
                AutoSize = true // تمدد تلقائي
            };
            pnlTech.Controls.Add(lblTechHeader); // إضافة عنوان البطاقة الثالثة

            // العمود الأيسر (المواصفات الهيكلية + القير والدفع + الوزن)
            cmbBodyType = _AddComboInput(pnlTech, "Body Type *:", 15, 45, new object[] { "Sedan", "SUV", "Hatchback", "Coupe", "Pickup", "Van / Minibus", "Truck", "Bus", "Motorcycle" }); // أنواع الهياكل المدعومة
            numDoors = _AddNumericInput(pnlTech, "Number of Doors *:", 15, 90, 0, 6, 4); // من 0 (للدراجات النارية) إلى 6 أبواب، الافتراضي 4
            numSeats = _AddNumericInput(pnlTech, "Seating Capacity *:", 15, 135, 1, 65, 5); // من مقعد واحد حتى 65 (للحافلات)، الافتراضي 5
            cmbTransmission = _AddComboInput(pnlTech, "Transmission *:", 15, 180, new object[] { "Automatic", "Manual", "CVT", "Dual-Clutch (DCT)" }); // أنواع نواقل الحركة
            cmbDriveType = _AddComboInput(pnlTech, "Drive Type *:", 15, 225, new object[] { "FWD", "RWD", "AWD", "4WD" }); // أنظمة الدفع
            numCurbWeight = _AddNumericInput(pnlTech, "Curb Weight (Kg) *:", 15, 270, 100, 35000, 1350); // الوزن الفارغ بالكغ (من دراجة خفيفة إلى شاحنة ثقيلة)

            // العمود الأيمن (مواصفات المحرك والأداء والوقود)
            numEngineCC = _AddNumericInput(pnlTech, "Engine Capacity (CC) *:", 460, 45, 0, 12000, 1600); // سعة المحرك (تقبل 0 للسيارات الكهربائية) وحتى 12000 CC
            numEngineCC.Increment = 100; // جعل كل نقرة على السهمين تزيد أو تنقص السعة بمقدار 100 CC

            lblEngineLimitHint = new Label // تلميح إرشادي يوضح الحدود القانونية لتبديل المحرك
            {
                Text = "Factory / Legal Limit: Standard Registration", // النص الافتراضي بوضع الإضافة الجديدة
                Font = new Font("Segoe UI", 8F, FontStyle.Italic), // خط صغير مائل للتمييز كتلميح ثانوي
                ForeColor = Color.FromArgb(120, 113, 108), // لون رمادي دافئ غير مشتت للنظر
                Location = new Point(635, 74), // محاذاة مباشرة أسفل مربع سعة المحرك (460 + 175 = 635)
                AutoSize = true // تمدد تلقائي
            };
            pnlTech.Controls.Add(lblEngineLimitHint); // إضافة نص التلميح للبطاقة

            numCylinders = _AddNumericInput(pnlTech, "Cylinders Count *:", 460, 98, 0, 16, 4); // عدد الأسطوانات (0 للكهربائية وحتى 16 سلندر)
            numHorsepower = _AddNumericInput(pnlTech, "Horsepower (HP) *:", 460, 143, 10, 1500, 120); // القدرة الحصانية من 10 إلى 1500 حصان
            numTorque = _AddNumericInput(pnlTech, "Torque (Nm) *:", 460, 188, 15, 2500, 160); // عزم الدوران من 15 إلى 2500 نيوتن.متر
            numFuelTank = _AddNumericInput(pnlTech, "Fuel Tank (Liters) *:", 460, 233, 0, 600, 55); // سعة الخزان باللتر (0 للكهربائية وحتى 600 للشاحنات)

            // الحالة وأزرار الحفظ والتفريغ
            chkIsActive = new CheckBox // خانة تفعيل/تعطيل تسجيل المركبة
            {
                Text = "Vehicle Registration is Active", // النص الظاهر بجانب المربع
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold), // خط عريض
                ForeColor = _clrDarkCharcoal, // لون داكن
                Location = new Point(15, 320), // موقعها أسفل يسار البطاقة الثالثة
                Checked = true, // المركبة المسجّلة حديثاً تكون فعّالة افتراضياً
                AutoSize = true // تمدد تلقائي
            };
            pnlTech.Controls.Add(chkIsActive); // إضافة خانة الحالة للبطاقة

            btnSave = new Button // الزر الأساسي لحفظ أو تحديث بيانات المركبة
            {
                Text = _mode == enMode.AddNew ? "Save Vehicle" : "Update Vehicle", // نص الزر يتكيف مع وضع الشاشة
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold), // خط عريض
                BackColor = _clrDarkCharcoal, // خلفية فحمية داكنة
                ForeColor = _clrWarmGold, // نص ذهبي دافئ
                FlatStyle = FlatStyle.Flat, // نمط مسطح عصري
                Location = new Point(715, 314), // موقعه أسفل يمين البطاقة الثالثة
                Size = new Size(140, 36), // حجم بارز كإجراء رئيسي
                Cursor = Cursors.Hand // مؤشر يد عند التمرير
            };
            btnSave.FlatAppearance.BorderColor = _clrWarmGold; // إطار ذهبي
            btnSave.FlatAppearance.BorderSize = 1; // سماكة الإطار 1 بكسل
            btnSave.Click += BtnSave_Click; // ربط حدث النقر بدالة التحقق والحفظ
            pnlTech.Controls.Add(btnSave); // إضافة زر الحفظ للبطاقة

            btnReset = new Button // زر ثانوي أبيض لتفريغ النموذج والبدء من جديد
            {
                Text = "Clear Form", // نص الزر
                Font = new Font("Segoe UI", 9.5F), // خط عادي لتمييزه كإجراء ثانوي
                BackColor = Color.White, // خلفية بيضاء
                ForeColor = _clrDarkCharcoal, // نص داكن
                FlatStyle = FlatStyle.Flat, // نمط مسطح
                Location = new Point(595, 314), // يسار زر الحفظ بفاصل 10 بكسل
                Size = new Size(110, 36), // نفس ارتفاع زر الحفظ للتناسق
                Cursor = Cursors.Hand, // مؤشر يد
                Visible = (_mode == enMode.AddNew) // يظهر فقط بوضع الإضافة ويُخفى بوضع التعديل لمنع مسح بيانات مركبة مسجلة بالخطأ
            };
            btnReset.FlatAppearance.BorderColor = Color.FromArgb(180, 175, 165); // إطار رمادي ناعم
            btnReset.FlatAppearance.BorderSize = 1; // سماكة الإطار 1 بكسل
            btnReset.Click += (s, e) => _ResetDefaultValues(); // تعبير Lambda يعيد ضبط كل الحقول لقيمها الافتراضية
            pnlTech.Controls.Add(btnReset); // إضافة زر التفريغ للبطاقة

            // الترتيب العكسي للإضافة مهم جداً مع DockStyle.Top: WinForms يضع آخر عنصر مضاف بأعلى الشاشة وأول عنصر بالأسفل
            this.Controls.Add(pnlTech); // يُرسم آخر شيء بالأسفل
            this.Controls.Add(pnlSpacer2); // فاصل فوق البطاقة الثالثة
            this.Controls.Add(pnlSpecs); // البطاقة الثانية فوق الفاصل الثاني
            this.Controls.Add(pnlSpacer1); // فاصل فوق البطاقة الثانية
            this.Controls.Add(pnlOwner); // البطاقة الأولى أسفل العنوان مباشرة
            this.Controls.Add(pnlHeader); // آخر عنصر مضاف يتربع بأعلى الشاشة أولاً
        }

        private void CmbFuelType_SelectedIndexChanged(object sender, EventArgs e) // ضبط حالة حقول المحرك والخزان حسب نوع الطاقة
        {
            if (cmbFuelType.SelectedItem == null) return; // خروج آمن قبل تعبئة القائمة أو عند عدم تحديد أي عنصر

            bool isElectric = cmbFuelType.SelectedItem.ToString().Equals("Electric", StringComparison.OrdinalIgnoreCase); // مقارنة غير حساسة لحالة الأحرف

            if (isElectric) // المركبات الكهربائية لا تملك سعة احتراق أو أسطوانات أو خزان وقود
            {
                numEngineCC.Value = 0; // تصفير سعة المحرك
                numCylinders.Value = 0; // تصفير عدد الأسطوانات
                numFuelTank.Value = 0; // تصفير سعة خزان الوقود
                numEngineCC.Enabled = false; // تعطيل الحقل لمنع إدخال قيمة غير منطقية
                numCylinders.Enabled = false; // تعطيل حقل الأسطوانات
                numFuelTank.Enabled = false; // تعطيل حقل خزان الوقود
            }
            else // عند اختيار أي نوع وقود احتراقي أو هجين نعيد التفعيل
            {
                numEngineCC.Enabled = true; // إعادة تفعيل سعة المحرك
                numCylinders.Enabled = true; // إعادة تفعيل عدد الأسطوانات
                numFuelTank.Enabled = true; // إعادة تفعيل خزان الوقود

                if (numEngineCC.Value == 0) numEngineCC.Value = 1600; // إرجاع قيمة افتراضية فقط إذا كانت صفراً حتى لا نضيع قيمة حالية معدّلة
                if (numCylinders.Value == 0) numCylinders.Value = 4; // إرجاع 4 سلندر افتراضياً إذا كانت صفراً
                if (numFuelTank.Value == 0) numFuelTank.Value = 55; // إرجاع 55 لتر افتراضياً إذا كانت صفراً
            }
        }

        private TextBox _AddTextInput(Panel parent, string labelText, int x, int y) // دالة مساعدة تنشئ زوج (Label + TextBox) بمحاذاة عمودية موحّدة
        {
            Label lbl = new Label // إنشاء عنوان الحقل
            {
                Text = labelText, // نص العنوان
                Font = new Font("Segoe UI", 9.5F), // خط قياسي
                ForeColor = _clrDarkCharcoal, // لون النص
                Location = new Point(x, y + 3), // إزاحة +3 بكسل عمودياً لمحاذاة النص مع منتصف مربع الكتابة
                AutoSize = true // منع اقتصاص النص
            };
            TextBox txt = new TextBox // إنشاء مربع الإدخال النصي
            {
                Font = new Font("Segoe UI", 10F), // خط بحجم 10
                Location = new Point(x + 175, y), // إزاحة أفقية ثابتة 175 بكسل لتصطف كل الحقول بعمود مستقيم
                Size = new Size(220, 27) // أبعاد المربع
            };
            parent.Controls.Add(lbl); // إضافة العنوان للبطاقة الأب
            parent.Controls.Add(txt); // إضافة مربع النص للبطاقة الأب
            return txt; // إرجاع المرجع للتحكم بقيمته وقراءتها لاحقاً
        }

        private NumericUpDown _AddNumericInput(Panel parent, string labelText, int x, int y, decimal min, decimal max, decimal defaultVal) // دالة مساعدة تنشئ (Label + NumericUpDown) بحدود دنيا وعليا
        {
            Label lbl = new Label // إنشاء عنوان الحقل
            {
                Text = labelText, // نص العنوان
                Font = new Font("Segoe UI", 9.5F), // خط قياسي
                ForeColor = _clrDarkCharcoal, // لون النص
                Location = new Point(x, y + 3), // محاذاة عمودية مع منتصف العداد
                AutoSize = true // تمدد تلقائي
            };
            NumericUpDown num = new NumericUpDown // إنشاء أداة الإدخال الرقمية
            {
                Font = new Font("Segoe UI", 10F), // خط بحجم 10
                Location = new Point(x + 175, y), // محاذاة أفقية ثابتة مع باقي الحقول
                Size = new Size(220, 27), // أبعاد الأداة
                Minimum = min, // تعيين الحد الأدنى أولاً قبل Value (إلزامي لتفادي ArgumentOutOfRangeException)
                Maximum = max, // تعيين الحد الأقصى
                Value = defaultVal // القيمة الافتراضية (يجب أن تقع بين min وmax)
            };
            parent.Controls.Add(lbl); // إضافة العنوان للبطاقة الأب
            parent.Controls.Add(num); // إضافة الأداة الرقمية للبطاقة الأب
            return num; // إرجاع المرجع
        }

        private ComboBox _AddComboInput(Panel parent, string labelText, int x, int y, object[] items) // دالة مساعدة تنشئ (Label + ComboBox) للقراءة فقط
        {
            Label lbl = new Label // إنشاء عنوان القائمة
            {
                Text = labelText, // نص العنوان
                Font = new Font("Segoe UI", 9.5F), // خط قياسي
                ForeColor = _clrDarkCharcoal, // لون النص
                Location = new Point(x, y + 3), // محاذاة عمودية مع القائمة
                AutoSize = true // تمدد تلقائي
            };
            ComboBox cmb = new ComboBox // إنشاء القائمة المنسدلة
            {
                Font = new Font("Segoe UI", 10F), // خط بحجم 10
                Location = new Point(x + 175, y), // محاذاة أفقية موحّدة
                Size = new Size(220, 28), // أبعاد القائمة
                DropDownStyle = ComboBoxStyle.DropDownList // يمنع كتابة نص حر ويجبر المستخدم على اختيار عنصر معتمد فقط
            };
            if (items != null) // إذا تم تمرير مصفوفة عناصر جاهزة نملؤها مباشرة
            {
                cmb.Items.AddRange(items); // إضافة جميع العناصر دفعة واحدة
                if (cmb.Items.Count > 0) cmb.SelectedIndex = 0; // اختيار العنصر الأول لتفادي بقاء SelectedItem بقيمة null
            }
            parent.Controls.Add(lbl); // إضافة العنوان للبطاقة الأب
            parent.Controls.Add(cmb); // إضافة القائمة للبطاقة الأب
            return cmb; // إرجاع المرجع
        }

        private Label _AddInfoField(Panel parent, string title, string initialVal, int x, int y, int maxWidth) // دالة مساعدة لعرض زوج (عنوان ثابت + قيمة متغيرة) داخل بطاقة المالك
        {
            Label lblT = new Label // الليبل الثابت (مثل Full Name:)
            {
                Text = title, // نص العنوان
                Font = new Font("Segoe UI", 9F, FontStyle.Bold), // خط عريض صغير
                ForeColor = Color.FromArgb(100, 100, 100), // رمادي داكن لتمييز العنوان عن القيمة
                Location = new Point(x, y), // موقعه داخل البطاقة
                AutoSize = true // تمدد تلقائي
            };
            Label lblV = new Label // الليبل المتغيّر الذي يعرض البيانات الفعلية للمالك
            {
                Text = initialVal, // القيمة الابتدائية (مثل Not Selected أو ---)
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold), // خط عريض لإبراز القيمة
                ForeColor = _clrDarkCharcoal, // لون فحمي داكن
                Location = new Point(x + 85, y), // موقعه بعد العنوان بـ 85 بكسل
                MaximumSize = new Size(maxWidth - 85, 25), // تحديد أقصى عرض لمنع تداخل الأسماء الطويلة مع الحقل المجاور
                AutoSize = true // تمدد ضمن حدود MaximumSize
            };
            parent.Controls.Add(lblT); // إضافة العنوان الثابت للبطاقة
            parent.Controls.Add(lblV); // إضافة ليبل القيمة للبطاقة
            return lblV; // إرجاع ليبل القيمة فقط لتحديث نصه بسهولة بعد البحث
        }

        private void _LoadLicenseClasses() // جلب قائمة فئات رخص القيادة من قاعدة البيانات
        {
            DataTable dtClasses = clsLicenseClass.GetAllLicenseClasses(); // استرجاع كل الفئات كجدول DataTable
            cmbLicenseClass.DataSource = dtClasses; // ربط الجدول مباشرة كمصدر بيانات للقائمة
            cmbLicenseClass.DisplayMember = "ClassName"; // اسم العمود الظاهر للمستخدم داخل القائمة
            cmbLicenseClass.ValueMember = "LicenseClassID"; // المعرّف المخفي المرجَع عبر SelectedValue عند الحفظ في SQL
        }

        private void _ResetDefaultValues() // تهيئة كائن جديد وتنظيف الحقول وإرجاع القيم الافتراضية
        {
            _vehicle = new clsVehicle(); // إنشاء كائن مركبة جديد فارغ (يكون وضعه الداخلي AddNew)
            _selectedOwner = null; // تصفير المالك المختار
            txtOwnerSearch.Clear(); // مسح نص البحث عن المالك
            lblOwnerNameVal.Text = "Not Selected"; // إعادة نص الاسم للوضع الابتدائي
            lblOwnerNationalNoVal.Text = "---"; // إعادة نص الرقم الوطني للوضع الابتدائي
            lblOwnerPhoneVal.Text = "---"; // إعادة نص الهاتف للوضع الابتدائي
            txtPlateNumber.Clear(); // تفريغ رقم اللوحة
            txtChassisNumber.Clear(); // تفريغ رقم الشاصي
            txtMake.Clear(); // تفريغ الماركة
            txtModel.Clear(); // تفريغ الموديل
            numYear.Value = DateTime.Now.Year; // إعادة سنة الصنع للسنة الحالية
            txtColor.Clear(); // تفريغ اللون
            cmbFuelType.SelectedIndex = 0; // إعادة اختيار Gasoline (وهذا يُفعّل الحدث ويعيد تفعيل حقول المحرك تلقائياً)
            if (cmbLicenseClass.Items.Count > 2) cmbLicenseClass.SelectedIndex = 2; // اختيار الفئة الثالثة (الفهرس 2 — عادةً سيارة عادية) إذا توفرت
            cmbBodyType.SelectedIndex = 0; // إعادة نوع الهيكل لأول خيار (Sedan)
            numDoors.Value = 4; // القيمة الافتراضية لعدد الأبواب
            numSeats.Value = 5; // القيمة الافتراضية لعدد المقاعد
            numEngineCC.Value = 1600; // القيمة الافتراضية لسعة المحرك
            numCylinders.Value = 4; // القيمة الافتراضية لعدد الأسطوانات
            numHorsepower.Value = 120; // القيمة الافتراضية للقدرة الحصانية
            numTorque.Value = 160; // القيمة الافتراضية لعزم الدوران
            cmbTransmission.SelectedIndex = 0; // إعادة القير لأول خيار (Automatic)
            cmbDriveType.SelectedIndex = 0; // إعادة الدفع لأول خيار (FWD)
            numFuelTank.Value = 55; // القيمة الافتراضية لسعة خزان الوقود
            numCurbWeight.Value = 1350; // القيمة الافتراضية للوزن الفارغ
            chkIsActive.Checked = true; // تفعيل التسجيل افتراضياً
        }

        private void _LoadVehicleData() // جلب بيانات مركبة قائمة في وضع التعديل وتعبئة الواجهة وقفل الثوابت
        {
            _vehicle = clsVehicle.Find(_vehicleID); // جلب المركبة من طبقة البزنس/SQL
            if (_vehicle == null) // حماية في حال تم حذف السجل أو تمرير معرّف غير موجود
            {
                MessageBox.Show("Vehicle record was not found.", "Not Found", MessageBoxButtons.OK, MessageBoxIcon.Error); // تنبيه المستخدم
                return; // خروج مبكر لتجنب NullReferenceException
            }

            _selectedOwner = _vehicle.OwnerInfo; // تحميل بيانات المالك المرتبطة تلقائياً بالمركبة
            if (_selectedOwner != null) // التحقق من نجاح تحميل بيانات المالك
            {
                txtOwnerSearch.Text = _selectedOwner.NationalNo; // عرض الرقم الوطني للمالك في مربع البحث
                lblOwnerNameVal.Text = _GetFullName(_selectedOwner); // عرض الاسم الكامل المنسّق
                lblOwnerNationalNoVal.Text = _selectedOwner.NationalNo; // عرض الرقم الوطني
                lblOwnerPhoneVal.Text = _selectedOwner.Phone; // عرض رقم الهاتف
            }

            // قفل تعديل المالك لأن نقل الملكية محظور من هنا ويجب أن يتم عبر شاشة نقل الملكية وبقيودها القانونية الخمسة
            txtOwnerSearch.Enabled = false; // تعطيل مربع البحث عن المالك
            btnFindOwner.Enabled = false; // تعطيل زر البحث عن المالك

            // تعبئة البيانات الأساسية والتسجيلية
            txtPlateNumber.Text = _vehicle.PlateNumber; // رقم اللوحة
            txtChassisNumber.Text = _vehicle.ChassisNumber; // رقم الشاصي
            txtMake.Text = _vehicle.Make; // الشركة المصنّعة
            txtModel.Text = _vehicle.Model; // الموديل
            numYear.Value = _vehicle.ManufactureYear; // سنة الصنع
            txtColor.Text = _vehicle.Color; // اللون
            cmbFuelType.SelectedItem = _vehicle.FuelType; // نوع الوقود (لو Electric فسيشغّل الحدث ويعطّل حقول المحرك فوراً)
            cmbLicenseClass.SelectedValue = _vehicle.RequiredLicenseClassID; // مطابقة الفئة عبر ValueMember
            chkIsActive.Checked = _vehicle.IsActive; // حالة فعالية المركبة

            // تعبئة المواصفات الهيكلية والميكانيكية
            cmbBodyType.SelectedItem = _vehicle.BodyType; // نوع الهيكل
            numDoors.Value = _vehicle.NumberOfDoors; // عدد الأبواب
            numSeats.Value = _vehicle.SeatingCapacity; // عدد المقاعد
            numEngineCC.Value = _vehicle.EngineCapacityCC; // سعة المحرك الحالية
            numCylinders.Value = _vehicle.CylindersCount; // عدد الأسطوانات
            numHorsepower.Value = _vehicle.HorsepowerHP; // القدرة الحصانية
            numTorque.Value = _vehicle.TorqueNm; // عزم الدوران
            cmbTransmission.SelectedItem = _vehicle.TransmissionType; // نوع القير
            cmbDriveType.SelectedItem = _vehicle.DriveType; // نظام الدفع
            numFuelTank.Value = _vehicle.FuelTankCapacityLiters; // سعة خزان الوقود
            numCurbWeight.Value = _vehicle.CurbWeightKg; // الوزن الفارغ

            // قفل المواصفات الهيكلية الثابتة في وضع التعديل لأن تغييرها غير مسموح بتعديل عادي
            cmbBodyType.Enabled = false; // منع تغيير نوع الهيكل
            numDoors.Enabled = false; // منع تغيير عدد الأبواب
            numSeats.Enabled = false; // منع تغيير عدد المقاعد

            // حساب وعرض الحدود القانونية لتبديل المحرك مقارنة بالمحرك الأصلي المصنعي (-20% إلى +25%)
            if (_vehicle.OriginalEngineCC > 0) // يستثني السيارات الكهربائية التي سعتها الأصلية 0
            {
                int minCC = (int)Math.Floor(_vehicle.OriginalEngineCC * 0.80); // الحد الأدنى (80% من الأصلي مقرّباً للأسفل)
                int maxCC = (int)Math.Ceiling(_vehicle.OriginalEngineCC * 1.25); // الحد الأقصى (125% من الأصلي مقرّباً للأعلى)
                lblEngineLimitHint.Text = $"Legal Swap Limit: {minCC} — {maxCC} CC (Original: {_vehicle.OriginalEngineCC} CC)"; // تحديث نص التلميح بالأرقام الفعلية
                lblEngineLimitHint.ForeColor = Color.FromArgb(166, 120, 46); // تمييز التلميح بلون ذهبي داكن للفت الانتباه
            }
        }

        private string _GetFullName(clsPerson p) // دمج أجزاء اسم الشخص مع تجاهل الاسم الثالث إذا كان فارغاً منعاً لمسافة مزدوجة
        {
            return $"{p.FirstName} {p.SecondName} {(string.IsNullOrWhiteSpace(p.ThirdName) ? "" : p.ThirdName + " ")}{p.LastName}".Trim(); // تنسيق الاسم الكامل وقص أي فراغات طرفية
        }

        private void BtnFindOwner_Click(object sender, EventArgs e) // حدث النقر على زر البحث عن المالك
        {
            string query = txtOwnerSearch.Text.Trim(); // قراءة نص البحث بعد إزالة المسافات الزائدة
            if (string.IsNullOrEmpty(query)) // Guard Clause لمنع تنفيذ البحث بنص فارغ
            {
                MessageBox.Show("Please enter an Owner National No or Person ID.", "Input Required", MessageBoxButtons.OK, MessageBoxIcon.Warning); // تنبيه المستخدم
                return; // خروج مبكر
            }

            clsPerson person = clsPerson.Find(query); // المحاولة الأولى: البحث بالرقم الوطني (string)
            if (person == null && int.TryParse(query, out int personID)) // المحاولة الثانية: لو لم يوجد وكان النص رقماً صحيحاً نحوله بأمان دون Exception
                person = clsPerson.Find(personID); // البحث بالنسخة الثانية من الدالة (Overloading) عبر PersonID

            if (person == null) // في حال فشل البحث بالطريقتين نصفّر المالك السابق منعاً لحفظ المركبة باسم مالك قديم بالخطأ
            {
                _selectedOwner = null; // مسح مرجع المالك السابق
                lblOwnerNameVal.Text = "Not Found"; // إظهار حالة عدم العثور
                lblOwnerNationalNoVal.Text = "---"; // مسح الرقم الوطني
                lblOwnerPhoneVal.Text = "---"; // مسح الهاتف
                MessageBox.Show("No person found matching the provided identifier.", "Owner Not Found", MessageBoxButtons.OK, MessageBoxIcon.Error); // رسالة خطأ
                return; // خروج
            }

            _selectedOwner = person; // اعتماد الشخص الجديد كمالك للمركبة
            lblOwnerNameVal.Text = _GetFullName(person); // عرض الاسم الكامل للمالك
            lblOwnerNationalNoVal.Text = person.NationalNo; // عرض الرقم الوطني للمالك
            lblOwnerPhoneVal.Text = person.Phone; // عرض رقم هاتف المالك
        }

        private void BtnSave_Click(object sender, EventArgs e) // حدث النقر على زر الحفظ أو التحديث
        {
            if (_selectedOwner == null) // التحقق 1: منع تسجيل مركبة بدون تحديد مالك صالح
            {
                MessageBox.Show("Please select a valid vehicle owner first.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning); // تنبيه
                txtOwnerSearch.Focus(); // إعادة مؤشر الكتابة لمربع البحث مباشرة لتسريع التصحيح
                return; // إيقاف الحفظ
            }

            // توحيد اللوحة والشاصي بحروف كبيرة (UPPERCASE) وقص المسافات الزائدة من جميع الحقول النصية
            string plate = txtPlateNumber.Text.Trim().ToUpper(); // رقم اللوحة موحّد
            string chassis = txtChassisNumber.Text.Trim().ToUpper(); // رقم الشاصي موحّد
            string make = txtMake.Text.Trim(); // الماركة بعد التنظيف
            string model = txtModel.Text.Trim(); // الموديل بعد التنظيف
            string color = txtColor.Text.Trim(); // اللون بعد التنظيف

            if (string.IsNullOrEmpty(plate) || string.IsNullOrEmpty(chassis) || string.IsNullOrEmpty(make) || string.IsNullOrEmpty(model) || string.IsNullOrEmpty(color)) // التحقق 2: منع ترك أي حقل إلزامي فارغاً
            {
                MessageBox.Show("Please fill in all required fields marked with (*).", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning); // رسالة تحقق
                return; // إيقاف الحفظ
            }

            int excludeID = _mode == enMode.Update ? _vehicle.VehicleID : -1; // بوضع التعديل نستثني المركبة الحالية حتى لا تُحسب مكررة مع نفسها

            if (clsVehicle.IsPlateNumberExist(plate, excludeID)) // التحقق 3: التأكد من فرادة رقم اللوحة بالقاعدة
            {
                MessageBox.Show("This Plate Number is already registered to another vehicle.", "Duplicate Plate", MessageBoxButtons.OK, MessageBoxIcon.Error); // رسالة تكرار
                txtPlateNumber.Focus(); // التركيز على حقل اللوحة لتعديله
                return; // إيقاف الحفظ
            }

            if (clsVehicle.IsChassisNumberExist(chassis, excludeID)) // التحقق 4: التأكد من فرادة رقم الشاصي (VIN) بالقاعدة
            {
                MessageBox.Show("This Chassis Number (VIN) already exists in the system.", "Duplicate Chassis", MessageBoxButtons.OK, MessageBoxIcon.Error); // رسالة تكرار
                txtChassisNumber.Focus(); // التركيز على حقل الشاصي لتعديله
                return; // إيقاف الحفظ
            }

            // تعبئة البيانات الأساسية والتسجيلية داخل كائن _vehicle
            _vehicle.PlateNumber = plate; // تعيين رقم اللوحة الموحّد
            _vehicle.ChassisNumber = chassis; // تعيين رقم الشاصي الموحّد
            _vehicle.Make = make; // تعيين الماركة
            _vehicle.Model = model; // تعيين الموديل
            _vehicle.ManufactureYear = (int)numYear.Value; // تحويل من decimal إلى int لأن NumericUpDown يُرجع decimal
            _vehicle.Color = color; // تعيين اللون
            _vehicle.FuelType = cmbFuelType.SelectedItem.ToString(); // تعيين نوع الوقود
            _vehicle.RequiredLicenseClassID = Convert.ToInt32(cmbLicenseClass.SelectedValue); // قراءة LicenseClassID المخفي وتحويله لـ int
            _vehicle.CurrentOwnerPersonID = _selectedOwner.PersonID; // ربط المركبة بمعرّف المالك المختار
            _vehicle.IsActive = chkIsActive.Checked; // تعيين حالة فعالية التسجيل

            // تعبئة المواصفات الفنية والهيكلية
            _vehicle.BodyType = cmbBodyType.SelectedItem.ToString(); // تعيين نوع الهيكل
            _vehicle.NumberOfDoors = (int)numDoors.Value; // تعيين عدد الأبواب كـ int
            _vehicle.SeatingCapacity = (int)numSeats.Value; // تعيين عدد المقاعد كـ int
            _vehicle.EngineCapacityCC = (int)numEngineCC.Value; // تعيين سعة المحرك كـ int
            _vehicle.CylindersCount = (int)numCylinders.Value; // تعيين عدد الأسطوانات كـ int
            _vehicle.HorsepowerHP = (int)numHorsepower.Value; // تعيين القدرة الحصانية كـ int
            _vehicle.TorqueNm = (int)numTorque.Value; // تعيين عزم الدوران كـ int
            _vehicle.TransmissionType = cmbTransmission.SelectedItem.ToString(); // تعيين نوع ناقل الحركة
            _vehicle.DriveType = cmbDriveType.SelectedItem.ToString(); // تعيين نظام الدفع
            _vehicle.FuelTankCapacityLiters = (int)numFuelTank.Value; // تعيين سعة خزان الوقود كـ int
            _vehicle.CurbWeightKg = (int)numCurbWeight.Value; // تعيين الوزن الفارغ كـ int

            // فحص الحدود القانونية والهندسية لتعديل المركبة قبل الحفظ (بوضع التعديل فقط)
            if (_mode == enMode.Update)
            {
                if (!_vehicle.ValidateModificationLimits(out string limitError)) // تستقبل الدالة رسالة الخطأ التفصيلية عبر معامل out عند مخالفة الحدود
                {
                    MessageBox.Show(limitError, "Illegal Vehicle Modification Blocked", MessageBoxButtons.OK, MessageBoxIcon.Stop); // إظهار سبب الرفض بأيقونة Stop
                    return; // منع حفظ تعديل مخالف للقانون
                }
            }

            if (_mode == enMode.AddNew) // تسجيل تاريخ التسجيل والموظف المنفذ فقط أول مرة (لا يُعاد تعديلهما عند التحديث)
            {
                _vehicle.RegistrationDate = DateTime.Now; // ختم تاريخ التسجيل بالوقت الحالي
                _vehicle.CreatedByUserID = clsGlobal.CurrentUser != null ? clsGlobal.CurrentUser.UserID : 1; // رقم الموظف المسجّل (أو 1 احتياطياً لو فُتحت بدون جلسة)
            }

            if (_vehicle.Save()) // ينفّذ AddNew أو Update تلقائياً حسب الوضع الداخلي لـ _vehicle
            {
                // تحويل الشاشة فوراً إلى وضع التعديل بعد أول حفظ حتى لا يؤدي الضغط مجدداً لإضافة سجل مكرر
                _mode = enMode.Update; // تبديل وضع الشاشة
                _vehicleID = _vehicle.VehicleID; // التقاط معرّف المركبة المولّد من SQL Server
                lblFormTitle.Text = $"Update Vehicle Info (ID: {_vehicleID})"; // تحديث عنوان الشاشة برقم المركبة الجديد
                btnSave.Text = "Update Vehicle"; // تغيير نص الزر ليطابق الوضع الجديد
                txtOwnerSearch.Enabled = false; // قفل البحث عن المالك بعد تثبيت التسجيل
                btnFindOwner.Enabled = false; // قفل زر البحث عن المالك
                cmbBodyType.Enabled = false; // قفل نوع الهيكل كثابت غير قابل للتغيير العادي
                numDoors.Enabled = false; // قفل عدد الأبواب
                numSeats.Enabled = false; // قفل عدد المقاعد
                btnReset.Visible = false; // إخفاء زر تفريغ النموذج لمنع مسح مركبة مسجلة

                if (_vehicle.OriginalEngineCC > 0) // تحديث تلميح الحدود القانونية فوراً بعد اعتماد المحرك الأصلي
                {
                    int minCC = (int)Math.Floor(_vehicle.OriginalEngineCC * 0.80); // 80% من المحرك الأصلي للأسفل
                    int maxCC = (int)Math.Ceiling(_vehicle.OriginalEngineCC * 1.25); // 125% من المحرك الأصلي للأعلى
                    lblEngineLimitHint.Text = $"Legal Swap Limit: {minCC} — {maxCC} CC (Original: {_vehicle.OriginalEngineCC} CC)"; // تحديث نص الإرشاد
                }

                MessageBox.Show($"Vehicle saved successfully!\nVehicle ID: {_vehicle.VehicleID}", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information); // إبلاغ المستخدم بنجاح الحفظ ورقم المركبة
                _onSavedCallback?.Invoke(); // معامل Null-Conditional (?.) يستدعي Callback بأمان فقط لو لم يكن null لتحديث قائمة المركبات
            }
            else // بحال فشل Save() بقاعدة البيانات
            {
                MessageBox.Show("Failed to save vehicle record.", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error); // رسالة خطأ عامة
            }
        }
    }
}