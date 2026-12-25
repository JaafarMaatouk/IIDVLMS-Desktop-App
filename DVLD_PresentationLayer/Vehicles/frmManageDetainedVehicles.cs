using DVLD_BussnessLayer; // استدعاء طبقة الأعمال للوصول إلى كلاسات المركبات والحجز
using DVLD_PresentationLayer.GlobalClasses; // استدعاء الكلاسات العامة مثل بيانات المستخدم الحالي
using System; // استدعاء الأنواع الأساسية مثل EventArgs و DateTime
using System.Data; // استدعاء DataTable و DataRow للتعامل مع الجداول
using System.Drawing; // استدعاء Color و Font و Point و Size للتصميم
using System.Windows.Forms; // استدعاء أدوات WinForms لبناء الواجهة

namespace DVLD_PresentationLayer.Vehicles // نطاق الأسماء الخاص بشاشات إدارة المركبات
{
    public partial class frmManageDetainedVehicles : Form // شاشة إدارة حجز المركبات وفك الحجز عنها
    {
        private clsVehicle _vehicleToDetain; // يحفظ كائن المركبة التي تم العثور عليها تمهيداً لحجزها
        private int _selectedDetainID = -1; // يحفظ رقم سجل الحجز النشط المحدد بالجدول (-1 يعني لا يوجد سجل نشط محدد)
        private DataTable _dtDetained; // يحتفظ بجدول سجلات الحجز بالذاكرة لتطبيق الفلترة بدون إعادة طلب القاعدة

        private readonly Color _clrDarkCharcoal = Color.FromArgb(28, 34, 42); // readonly لأن FromArgb تُحسب وقت التشغيل ولا تقبل const
        private readonly Color _clrWarmGold = Color.FromArgb(212, 163, 89); // اللون الذهبي الأساسي للهوية البصرية
        private readonly Color _clrDeepGold = Color.FromArgb(166, 120, 46); // درجة ذهبي أغمق لوضوح العناوين فوق الخلفية البيضاء
        private readonly Color _clrIvoryBg = Color.FromArgb(247, 246, 242); // لون الخلفية العاجي الفاتح للفورم

        // Detain Controls
        private TextBox txtDetainPlate; // حقل إدخال رقم اللوحة للبحث قبل الحجز
        private Button btnFindForDetain; // زر البحث عن المركبة المطلوب حجزها
        private Label lblDetainVehicleVal; // يعرض ملخص المركبة وحالتها (جاهزة للحجز أم محجوزة أصلاً)
        private TextBox txtDetainReason; // حقل سبب الحجز (إجباري)
        private TextBox txtDetainNotes; // حقل ملاحظات إضافية (اختياري)
        private NumericUpDown numDetainFees; // أداة رقمية لضبط غرامة الحجز ومنع الإدخال النصي أو السالب
        private Button btnDetainVehicle; // زر تنفيذ عملية الحجز

        // Release Controls
        private Label lblSelectedDetainVal; // يعرض تفاصيل سجل الحجز المحدد حالياً من الجدول
        private Label lblReleaseHint; // نص توضيحي يشرح أثر فك الحجز على نقل الملكية
        private Button btnReleaseVehicle; // زر فك الحجز (يتفعل فقط عند تحديد سجل نشط غير مُفرج عنه)

        // Filter & Grid
        private ComboBox cmbFilter; // قائمة تصفية الجدول (الكل / المحجوزة حالياً / المُفرج عنها)
        private DataGridView dgvDetained; // جدول عرض كامل سجل الحجوزات

        public frmManageDetainedVehicles() // باني الشاشة (Constructor)
        {
            InitializeComponent(); // تهيئة الفورم الأساسية المولّدة تلقائياً بملف Designer.cs
            _BuildUI(); // بناء وتوزيع كامل عناصر الواجهة برمجياً
            _LoadDetainedVehicles(); // جلب سجلات الحجز وعرضها فور فتح الشاشة
        }

        private void _BuildUI() // دالة بناء عناصر الواجهة وتنسيقها برمجياً
        {
            this.BackColor = _clrIvoryBg; // تطبيق لون الخلفية العام
            this.Padding = new Padding(8, 10, 12, 10); // هوامش داخلية تفصل العناصر عن حواف الفورم (يسار، أعلى، يمين، أسفل)

            Panel pnlTitle = new Panel { Dock = DockStyle.Top, Height = 38, BackColor = Color.Transparent }; // حاوية شفافة لعنوان الشاشة بالأعلى
            Label lblTitle = new Label // إنشاء عنوان الشاشة الرئيسي
            {
                Text = "Vehicle Impoundment (Detain & Release Control)", // نص العنوان الظاهر بأعلى الشاشة
                Font = new Font("Segoe UI", 14.5F, FontStyle.Bold), // خط عريض وكبير للعنوان الرئيسي
                ForeColor = _clrDarkCharcoal, // لون النص داكن لتباين واضح فوق الخلفية العاجية
                Location = new Point(2, 4), // موقع العنوان داخل حاويته
                AutoSize = true // تمدد الـ Label تلقائياً على قد النص حتى لا ينقص
            };
            pnlTitle.Controls.Add(lblTitle); // إضافة العنوان إلى لوحة العنوان

            // Split Top Operations Panel
            Panel pnlTopCards = new Panel // بطاقة العمليات العلوية المقسومة لقسمين (يسار: حجز، يمين: فك حجز)
            {
                Dock = DockStyle.Top, // تثبيت البطاقة تحت العنوان بعرض كامل
                Height = 220, // ارتفاع ثابت للبطاقة العلوية
                BackColor = Color.White, // خلفية بيضاء لإبراز البطاقة فوق الفورم العاجي
                BorderStyle = BorderStyle.FixedSingle // إطار رفيع يميّز البطاقة عن الخلفية العاجية
            };

            // Left Section: Detain Vehicle
            Label lblDetainHdr = new Label // عنوان القسم الأيسر (الحجز)
            {
                Text = "1. Detain / Impound a Vehicle", // نص عنوان قسم الحجز
                Font = new Font("Segoe UI", 10F, FontStyle.Bold), // خط عريض متوسط لعنوان القسم
                ForeColor = _clrDeepGold, // لون ذهبي داكن لوضوح العنوان فوق الأبيض
                Location = new Point(14, 10), // موضع العنوان أعلى يسار البطاقة
                AutoSize = true // ملاءمة حجم التسمية مع طول النص
            };
            pnlTopCards.Controls.Add(lblDetainHdr); // إضافة عنوان القسم للبطاقة

            Label lblPlate = new Label { Text = "Plate No:", Font = new Font("Segoe UI", 9.5F), Location = new Point(14, 38), AutoSize = true }; // تسمية حقل رقم اللوحة
            txtDetainPlate = new TextBox { Font = new Font("Segoe UI", 9.5F), Location = new Point(95, 35), Size = new Size(145, 26) }; // مربع إدخال رقم اللوحة
            btnFindForDetain = _CreateGoldButton("Find", 248, 34, 75, BtnFindForDetain_Click); // إنشاء زر البحث بدالة مساعدة وربطه بحدث الضغط مباشرة

            lblDetainVehicleVal = new Label // تسمية لعرض بيانات المركبة التي عُثر عليها
            {
                Text = "Vehicle: Not Selected", // حالة ابتدائية قبل البحث عن أي مركبة
                Font = new Font("Segoe UI", 9F, FontStyle.Bold), // خط عريض لتمييز حالة المركبة
                ForeColor = _clrDarkCharcoal, // لون نص داكن مبدئياً
                Location = new Point(14, 66), // موضع التسمية أسفل حقل البحث
                AutoSize = true // تمدد تلقائي حسب طول اسم المركبة
            };

            Label lblReason = new Label { Text = "Reason *:", Font = new Font("Segoe UI", 9.5F), Location = new Point(14, 92), AutoSize = true }; // علامة * تدل أن الحقل إجباري
            txtDetainReason = new TextBox { Font = new Font("Segoe UI", 9.5F), Location = new Point(95, 89), Size = new Size(340, 26) }; // مربع نص لإدخال سبب الحجز

            Label lblNotes = new Label { Text = "Notes:", Font = new Font("Segoe UI", 9.5F), Location = new Point(14, 128), AutoSize = true }; // تسمية حقل الملاحظات الاختيارية
            txtDetainNotes = new TextBox { Font = new Font("Segoe UI", 9.5F), Location = new Point(95, 125), Size = new Size(340, 26) }; // مربع نص لإدخال ملاحظات إضافية

            Label lblFees = new Label { Text = "Fine ($):", Font = new Font("Segoe UI", 9.5F), Location = new Point(14, 168), AutoSize = true }; // تسمية حقل غرامة الحجز
            numDetainFees = new NumericUpDown { Font = new Font("Segoe UI", 9.5F), Location = new Point(95, 165), Size = new Size(130, 26), DecimalPlaces = 2, Minimum = 0, Maximum = 100000, Value = 150 }; // يسمح بغرامة 0 كحد أدنى مع خانتين عشريتين وقيمة افتراضية 150

            btnDetainVehicle = _CreateGoldButton("Detain Vehicle", 250, 163, 185, BtnDetainVehicle_Click); // إنشاء زر تنفيذ الحجز وربطه بحدث النقر
            btnDetainVehicle.Height = 32; // رفع ارتفاع الزر لتمييزه كإجراء الحجز الرئيسي

            pnlTopCards.Controls.AddRange(new Control[] { lblPlate, txtDetainPlate, btnFindForDetain, lblDetainVehicleVal, lblReason, txtDetainReason, lblNotes, txtDetainNotes, lblFees, numDetainFees, btnDetainVehicle }); // إضافة عناصر القسم الأيسر دفعة واحدة (أسرع وأرتب)

            // Divider
            Panel pnlDiv = new Panel { Location = new Point(465, 10), Size = new Size(1, 196), BackColor = Color.LightGray }; // خط عمودي بعرض 1 بكسل يفصل بين الحجز وفك الحجز
            pnlTopCards.Controls.Add(pnlDiv); // إضافة الخط الفاصل إلى البطاقة

            // Right Section: Release Detained Vehicle
            Label lblRelHdr = new Label // عنوان القسم الأيمن (فك الحجز)
            {
                Text = "2. Release Detained Vehicle (Select Row Below)", // نص يشرح طريقة اختيار السجل
                Font = new Font("Segoe UI", 10F, FontStyle.Bold), // خط عريض متناسق مع عنوان القسم الأيسر
                ForeColor = _clrDeepGold, // لون ذهبي داكن للوضوح فوق الأبيض
                Location = new Point(485, 10), // موضع العنوان يمين الفاصل العمودي
                AutoSize = true // تمدد تلقائي على قدر النص
            };
            pnlTopCards.Controls.Add(lblRelHdr); // إضافة عنوان القسم الأيمن للبطاقة

            lblSelectedDetainVal = new Label // تسمية تعرض تفاصيل الحجز المحدد من الجدول
            {
                Text = "Selected Detain Record: None (Click an active detained row below)", // رسالة توجيهية قبل اختيار سجل من الجدول
                Font = new Font("Segoe UI", 9F, FontStyle.Bold), // خط عريض لإبراز السجل النشط
                ForeColor = _clrDarkCharcoal, // لون مبدئي حيادي قبل الاختيار
                Location = new Point(485, 44), // موضع التسمية تحت عنوان القسم الأيمن
                AutoSize = true // تمدد تلقائي لتجنب قص النص
            };
            pnlTopCards.Controls.Add(lblSelectedDetainVal); // إضافة التسمية للبطاقة

            lblReleaseHint = new Label // نص إرشادي أسفل ملخص السجل المحدد
            {
                Text = "Releasing a vehicle records the release date and releasing officer,\nand automatically re-enables ownership transfer eligibility.", // \n لكسر النص على سطرين
                Font = new Font("Segoe UI", 9F), // خط عادي للنص التوضيحي
                ForeColor = Color.DimGray, // لون رمادي هادئ للنص الثانوي
                Location = new Point(485, 76), // موضع الإرشاد أسفل السجل المحدد
                AutoSize = true // ملاءمة الحجم للسطرين تلقائياً
            };
            pnlTopCards.Controls.Add(lblReleaseHint); // إضافة النص الإرشادي للبطاقة

            btnReleaseVehicle = _CreateGoldButton("Release Selected Vehicle", 485, 130, 225, BtnReleaseVehicle_Click); // إنشاء زر فك الحجز وربطه بحدث النقر
            btnReleaseVehicle.Height = 36; // تكبير الزر لإبرازه كإجراء فك الحجز الرئيسي
            pnlTopCards.Controls.Add(btnReleaseVehicle); // إضافة زر فك الحجز للبطاقة

            // Filter Bar
            Panel pnlBar = new Panel { Dock = DockStyle.Top, Height = 42, BackColor = Color.Transparent }; // شريط التصفية فوق الجدول
            Label lblFilter = new Label { Text = "Filter Registry:", Font = new Font("Segoe UI", 9.5F, FontStyle.Bold), Location = new Point(2, 12), AutoSize = true }; // تسمية قائمة التصفية
            cmbFilter = new ComboBox { Font = new Font("Segoe UI", 9.5F), Location = new Point(105, 9), Size = new Size(200, 26), DropDownStyle = ComboBoxStyle.DropDownList }; // DropDownList يمنع كتابة نص حر خارج الخيارات
            cmbFilter.Items.AddRange(new object[] { "All Detention Records", "Currently Detained Only", "Released Vehicles Only" }); // تعبئة خيارات الفلترة الثلاثة
            cmbFilter.SelectedIndex = 0; // اختيار عرض جميع السجلات افتراضياً
            cmbFilter.SelectedIndexChanged += (s, e) => _ApplyFilter(); // تنفيذ التصفية فوراً بمجرد تغيير الخيار
            pnlBar.Controls.AddRange(new Control[] { lblFilter, cmbFilter }); // إضافة التسمية والقائمة لشريط التصفية

            // Grid
            dgvDetained = _CreateStyledGrid(); // بناء الجدول بتنسيق موحّد وللقراءة فقط
            dgvDetained.SelectionChanged += DgvDetained_SelectionChanged; // تحديث لوحة فك الحجز تلقائياً كل ما غيّر المستخدم السطر المحدد

            this.Controls.Add(dgvDetained); // يُضاف Fill أولاً ليملأ فقط ما تبقى بعد عناصر Top
            this.Controls.Add(pnlBar); // WinForms يطبّق ترتيب Dock بالعكس (من آخر عنصر مضاف إلى الأول)
            this.Controls.Add(pnlTopCards); // إضافة بطاقة العمليات العلوية فوق شريط الفلترة
            this.Controls.Add(pnlTitle); // آخر عنصر Top مضاف يتربع بأعلى الشاشة
        }

        private Button _CreateGoldButton(string text, int x, int y, int width, EventHandler onClick) // Factory لبناء أزرار ذهبية موحّدة دون تكرار الخصائص
        {
            Button btn = new Button // إنشاء كائن زر جديد
            {
                Text = text, // تعيين النص الظاهر على الزر
                Font = new Font("Segoe UI", 9F, FontStyle.Bold), // خط عريض موحّد لكل الأزرار
                BackColor = _clrDarkCharcoal, // خلفية داكنة للزر
                ForeColor = _clrWarmGold, // نص ذهبي للزر
                FlatStyle = FlatStyle.Flat, // تصميم مسطح بدون بروز ويندوز ثلاثي الأبعاد
                Location = new Point(x, y), // موقع الزر حسب الإحداثيات الممررة
                Size = new Size(width, 28), // عرض مخصص وارتفاع افتراضي 28 بكسل
                Cursor = Cursors.Hand // تغيير مؤشر الماوس إلى يد عند التمرير
            };
            btn.FlatAppearance.BorderColor = _clrWarmGold; // لون إطار الزر
            btn.FlatAppearance.BorderSize = 1; // سماكة إطار الزر (1 بكسل)
            btn.Click += onClick; // ربط حدث النقر بالدالة المُمرّرة
            return btn; // إرجاع الزر الجاهز
        }

        private DataGridView _CreateStyledGrid() // دالة مساعدة تُرجع DataGridView جاهزاً للعرض والتدقيق فقط
        {
            DataGridView dgv = new DataGridView // إنشاء كائن الجدول
            {
                Dock = DockStyle.Fill, // الجدول يشغل كامل المساحة السفلية المتبقية
                BackgroundColor = Color.White, // خلفية بيضاء للمنطقة الفارغة داخل الجدول
                BorderStyle = BorderStyle.FixedSingle, // إطار رفيع حول الجدول
                AllowUserToAddRows = false, // إخفاء سطر الإضافة الفارغ بأسفل الجدول
                AllowUserToDeleteRows = false, // منع حذف السجلات عبر زر Delete من الكيبورد
                ReadOnly = true, // منع تعديل الخلايا مباشرة داخل الجدول
                SelectionMode = DataGridViewSelectionMode.FullRowSelect, // تحديد الصف بالكامل عند النقر على أي خلية فيه
                MultiSelect = false, // السماح بتحديد سجل واحد فقط في كل مرة
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None, // إيقاف ضغط الأعمدة حتى يظهر شريط التمرير الأفقي بوضوح
                ScrollBars = ScrollBars.Both, // تفعيل التمرير الأفقي والعمودي معاً
                RowHeadersVisible = false, // إخفاء عمود الترويسة الجانبي أقصى اليسار
                Font = new Font("Segoe UI", 9F) // خط موحّد لخلايا البيانات
            };
            dgv.ColumnHeadersDefaultCellStyle.BackColor = _clrDarkCharcoal; // خلفية داكنة لعناوين الأعمدة
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = _clrWarmGold; // خط ذهبي لعناوين الأعمدة
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold); // خط عريض لعناوين الأعمدة
            dgv.ColumnHeadersDefaultCellStyle.WrapMode = DataGridViewTriState.False; // منع التفاف عنوان العمود لأكثر من سطر
            dgv.DefaultCellStyle.WrapMode = DataGridViewTriState.False; // منع التفاف محتوى الخلايا للحفاظ على ارتفاع صف موحد
            dgv.DefaultCellStyle.SelectionBackColor = Color.FromArgb(236, 222, 196); // لون ذهبي فاتح لتمييز السطر المحدد
            dgv.DefaultCellStyle.SelectionForeColor = Color.Black; // نص أسود فوق التظليل الذهبي الفاتح لسهولة القراءة
            dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(250, 249, 246); // تلوين متناوب للأسطر لراحة العين
            dgv.EnableHeadersVisualStyles = false; // ضرورية لإلغاء سمة ويندوز والسماح بتطبيق ألوان العناوين المخصصة
            dgv.ColumnHeadersHeight = 34; // ارتفاع شريط العناوين
            dgv.RowTemplate.Height = 28; // ارتفاع كل سطر بيانات
            return dgv; // إرجاع الجدول المنسّق
        }

        private clsVehicle _FindVehicleByPlate(string plate) // البحث عن المركبة عبر رقم اللوحة وإرجاع كائنها الكامل
        {
            DataTable dt = clsVehicle.GetAllVehicles(); // جلب جدول المركبات من طبقة البزنس
            foreach (DataRow row in dt.Rows) // فحص صفوف الجدول صفاً تلو الآخر
            {
                if (row["PlateNumber"].ToString().Equals(plate, StringComparison.OrdinalIgnoreCase)) // مقارنة غير حساسة لحالة الأحرف (A == a)
                    return clsVehicle.Find(Convert.ToInt32(row["VehicleID"])); // تحويل المعرّف لـ int وتحميل كامل بيانات المركبة
            }
            return null; // لم يتم العثور على مركبة مطابقة للوحة
        }

        private void BtnFindForDetain_Click(object sender, EventArgs e) // حدث الضغط على زر البحث قبل الحجز
        {
            string plate = txtDetainPlate.Text.Trim(); // إزالة المسافات الزائدة من أول وآخر النص
            if (string.IsNullOrEmpty(plate)) // Guard Clause لمنع البحث بقيمة فارغة
            {
                MessageBox.Show("Please enter a Plate Number.", "Input Required", MessageBoxButtons.OK, MessageBoxIcon.Warning); // تنبيه المستخدم بإدخال رقم اللوحة
                return; // إيقاف تنفيذ الدالة مبكراً
            }

            _vehicleToDetain = _FindVehicleByPlate(plate); // تخزين المركبة المكتشفة في حقل الكلاس لاستخدامها عند الضغط على Detain
            if (_vehicleToDetain == null) // معالجة عدم وجود المركبة
            {
                lblDetainVehicleVal.Text = "Vehicle: Not Found"; // تحديث نص الحالة لعدم العثور
                MessageBox.Show("Vehicle not found.", "Not Found", MessageBoxButtons.OK, MessageBoxIcon.Error); // رسالة خطأ للمستخدم
                return; // الخروج المبكر لعدم وجود مركبة
            }

            bool alreadyDetained = clsDetainedVehicle.IsVehicleDetained(_vehicleToDetain.VehicleID); // فحص إذا المركبة عليها حجز فعّال حالياً (غير مُفرج عنه)
            lblDetainVehicleVal.Text = alreadyDetained // عرض الحالة مباشرة بناءً على نتيجة الفحص
                ? $"Vehicle: {_vehicleToDetain.PlateNumber} [ALREADY DETAINED]" // نص ينبّه بأن المركبة محجوزة مسبقاً
                : $"Vehicle: {_vehicleToDetain.PlateNumber} ({_vehicleToDetain.Make} {_vehicleToDetain.Model}) - Ready"; // نص يوضّح أن المركبة جاهزة للحجز
            lblDetainVehicleVal.ForeColor = alreadyDetained ? Color.FromArgb(185, 28, 28) : Color.FromArgb(22, 101, 52); // أحمر إذا محجوزة مسبقاً، أخضر إذا جاهزة للحجز
        }

        private void BtnDetainVehicle_Click(object sender, EventArgs e) // حدث الضغط على زر تنفيذ الحجز
        {
            if (_vehicleToDetain == null) // التحقق الأول: يجب اختيار مركبة قبل الحجز
            {
                MessageBox.Show("Please find and select a vehicle first.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning); // تحذير لعدم اختيار مركبة
                return; // إيقاف الحجز
            }

            if (clsDetainedVehicle.IsVehicleDetained(_vehicleToDetain.VehicleID)) // التحقق الثاني: منع فتح حجزين نشطين لنفس المركبة
            {
                MessageBox.Show("This vehicle is already detained.", "Already Detained", MessageBoxButtons.OK, MessageBoxIcon.Warning); // تحذير بوجود حجز قائم
                return; // إيقاف الحجز
            }

            if (string.IsNullOrWhiteSpace(txtDetainReason.Text)) // التحقق الثالث: رفض سبب فارغ أو مجرد مسافات
            {
                MessageBox.Show("Please enter the reason for detaining this vehicle.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning); // تحذير لإدخال سبب الحجز
                return; // إيقاف الحجز
            }

            clsDetainedVehicle detain = new clsDetainedVehicle // تجهيز كائن سجل الحجز الجديد عبر Object Initializer
            {
                VehicleID = _vehicleToDetain.VehicleID, // ربط سجل الحجز بمعرّف المركبة
                DetainDate = DateTime.Now, // توثيق تاريخ ووقت الحجز لحظياً
                DetainReason = txtDetainReason.Text.Trim(), // حفظ سبب الحجز بعد قص المسافات
                FineFees = numDetainFees.Value, // قيمة الغرامة من نوع decimal
                IsReleased = false, // كل حجز جديد يبدأ بحالة "غير مُفرج عنه"
                Notes = txtDetainNotes.Text.Trim(), // حفظ الملاحظات الاختيارية بعد قص المسافات
                DetainedByUserID = clsGlobal.CurrentUser != null ? clsGlobal.CurrentUser.UserID : 1 // توثيق الموظف المنفذ مع قيمة احتياطية بحال غياب الجلسة
            };

            if (detain.Detain()) // تنفيذ الحفظ بقاعدة البيانات عبر طبقة البزنس
            {
                MessageBox.Show("Vehicle detained successfully.", "Detained", MessageBoxButtons.OK, MessageBoxIcon.Information); // إبلاغ المستخدم بنجاح الحجز
                txtDetainReason.Clear(); // تفريغ حقل سبب الحجز بعد نجاح العملية
                txtDetainNotes.Clear(); // تفريغ حقل الملاحظات لتجهيز إدخال جديد
                lblDetainVehicleVal.Text = $"Vehicle: {_vehicleToDetain.PlateNumber} [ALREADY DETAINED]"; // تحديث حالة المركبة فوراً على الواجهة
                lblDetainVehicleVal.ForeColor = Color.FromArgb(185, 28, 28); // تحويل لون الحالة للأحمر
                _LoadDetainedVehicles(); // إعادة تحميل الجدول ليظهر سجل الحجز الجديد فوراً
            }
            else // في حال فشل حفظ سجل الحجز في القاعدة
            {
                MessageBox.Show("Failed to detain vehicle.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); // رسالة خطأ للمستخدم
            }
        }

        private string _FindColumnName(DataGridView dgv, params string[] candidates) // بحث مرن عن اسم عمود داخل DataGridView؛ params تقبل أي عدد من الأسماء المحتملة
        {
            foreach (DataGridViewColumn col in dgv.Columns) // المرور على جميع أعمدة الجدول المعروضة
            {
                string normalized = col.Name.Replace(" ", "").Replace("_", ""); // توحيد الاسم بحذف الفراغات والشرطات السفلية قبل المقارنة
                foreach (string candidate in candidates) // مقارنة اسم العمود مع كل اسم محتمل
                {
                    if (normalized.Equals(candidate, StringComparison.OrdinalIgnoreCase)) // مطابقة بدون حساسية لحالة الأحرف
                        return col.Name; // إرجاع الاسم الحقيقي للعمود كما هو بالجدول
                }
            }
            return null; // لم يُعثر على أي اسم مطابق
        }

        private string _FindDataTableColumnName(DataTable dt, params string[] candidates) // نفس فكرة الدالة السابقة لكن مخصصة لأعمدة DataTable (تستخدم ColumnName)
        {
            if (dt == null) return null; // حماية من NullReferenceException إذا لم يُحمّل الجدول بعد
            foreach (DataColumn col in dt.Columns) // المرور على جميع أعمدة جدول الذاكرة
            {
                string normalized = col.ColumnName.Replace(" ", "").Replace("_", ""); // إزالة الفراغات والشرطات لتوحيد الاسم
                foreach (string candidate in candidates) // فحص الأسماء المحتملة واحد تلو الآخر
                {
                    if (normalized.Equals(candidate, StringComparison.OrdinalIgnoreCase)) // مطابقة غير حساسة لحالة الأحرف
                        return col.ColumnName; // إرجاع الاسم الأصلي للعمود في DataTable
                }
            }
            return null; // إرجاع null عند عدم وجود تطابق
        }

        private void DgvDetained_SelectionChanged(object sender, EventArgs e) // تُنفَّذ كل ما انتقل المستخدم لتحديد سطر آخر بالجدول
        {
            if (dgvDetained.CurrentRow == null || dgvDetained.Columns.Count == 0) return; // خروج آمن إذا الجدول فارغ أو بلا سطر محدد

            string releasedCol = _FindColumnName(dgvDetained, "IsReleased", "Released"); // البحث المرن عن عمود حالة الإفراج أياً كان اسمه بالاستعلام
            string releaseDateCol = _FindColumnName(dgvDetained, "ReleaseDate"); // خيار بديل لتحديد الحالة عبر تاريخ الإفراج
            string detainIdCol = _FindColumnName(dgvDetained, "DetainID", "ID"); // البحث عن اسم عمود معرّف الحجز
            string plateCol = _FindColumnName(dgvDetained, "PlateNumber", "PlateNo"); // البحث عن اسم عمود رقم اللوحة
            string vehicleIdCol = _FindColumnName(dgvDetained, "VehicleID"); // بديل للعرض إذا غاب عمود اللوحة

            bool isReleased = false; // القيمة الافتراضية لحالة الإفراج
            if (releasedCol != null && dgvDetained.CurrentRow.Cells[releasedCol].Value != null && dgvDetained.CurrentRow.Cells[releasedCol].Value != DBNull.Value) // التحقق أن القيمة ليست null ولا DBNull قبل التحويل
            {
                isReleased = Convert.ToBoolean(dgvDetained.CurrentRow.Cells[releasedCol].Value); // قراءة الحالة المنطقية مباشرة
            }
            else if (releaseDateCol != null) // طريقة بديلة: إذا وُجد تاريخ إفراج غير فارغ فالمركبة مُفرج عنها
            {
                object relDateVal = dgvDetained.CurrentRow.Cells[releaseDateCol].Value; // قراءة قيمة خلية تاريخ الإفراج
                isReleased = (relDateVal != null && relDateVal != DBNull.Value && !string.IsNullOrWhiteSpace(relDateVal.ToString())); // اعتبار وجود تاريخ غير فارغ دليلاً على الإفراج
            }

            object idVal = detainIdCol != null ? dgvDetained.CurrentRow.Cells[detainIdCol].Value : dgvDetained.CurrentRow.Cells[0].Value; // الرجوع لأول عمود احتياطياً إذا لم يطابق اسم DetainID
            int detainID = (idVal != null && idVal != DBNull.Value) ? Convert.ToInt32(idVal) : -1; // -1 يدل على عدم صلاحية المعرّف

            string plate; // تحديد النص الأنسب لعرض هوية المركبة المحددة
            if (plateCol != null && dgvDetained.CurrentRow.Cells[plateCol].Value != null) // فحص توفر عمود اللوحة وقيمته
                plate = dgvDetained.CurrentRow.Cells[plateCol].Value.ToString(); // الأولوية لعرض رقم اللوحة
            else if (vehicleIdCol != null && dgvDetained.CurrentRow.Cells[vehicleIdCol].Value != null) // بديل إذا غابت اللوحة
                plate = $"Vehicle #{dgvDetained.CurrentRow.Cells[vehicleIdCol].Value}"; // بديل أول: عرض رقم المركبة
            else // في حال عدم توفر العمودين
                plate = "Selected Vehicle"; // بديل أخير في حال غياب العمودين

            if (!isReleased && detainID != -1) // إذا السجل حجز نشط فعلاً
            {
                _selectedDetainID = detainID; // حفظ المعرّف ليستخدمه زر فك الحجز
                lblSelectedDetainVal.Text = $"Selected Detain ID #{detainID} | Plate: {plate} (Active Detention)"; // عرض بيانات الحجز النشط
                lblSelectedDetainVal.ForeColor = Color.FromArgb(185, 28, 28); // أحمر للتنبيه بأنه حجز قائم
                btnReleaseVehicle.Enabled = true; // تفعيل زر فك الحجز
            }
            else // إذا السجل مُفرج عنه مسبقاً
            {
                _selectedDetainID = -1; // تصفير المعرّف لمنع فك الحجز مرتين
                lblSelectedDetainVal.Text = $"Detain ID #{detainID} | Plate: {plate} (Already Released)"; // عرض أن الحجز مُفرج عنه
                lblSelectedDetainVal.ForeColor = Color.FromArgb(22, 101, 52); // أخضر يدل على أن الحجز منتهٍ
                btnReleaseVehicle.Enabled = false; // تعطيل الزر لمنع ضغطة خاطئة
            }
        }

        private void BtnReleaseVehicle_Click(object sender, EventArgs e) // حدث الضغط على زر فك الحجز
        {
            if (_selectedDetainID == -1) // حماية إضافية بحال استُدعيت الدالة دون تحديد سجل نشط
            {
                MessageBox.Show("Please select an active detained vehicle row from the table.", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Warning); // تنبيه لاختيار سجل نشط
                return; // إيقاف العملية
            }

            if (MessageBox.Show($"Confirm releasing Detain Record #{_selectedDetainID}?", "Confirm Release", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes) // تأكيد الموظف قبل التنفيذ
            {
                int userID = clsGlobal.CurrentUser != null ? clsGlobal.CurrentUser.UserID : 1; // توثيق الموظف الذي نفذ فك الحجز (مع بديل احتياطي)
                if (clsDetainedVehicle.ReleaseByDetainID(_selectedDetainID, userID)) // تنفيذ فك الحجز عبر طبقة البزنس وتحديث تاريخ الإفراج
                {
                    MessageBox.Show("Vehicle released from impoundment successfully!", "Released", MessageBoxButtons.OK, MessageBoxIcon.Information); // رسالة نجاح فك الحجز
                    _selectedDetainID = -1; // تصفير المعرّف المحدد بعد إتمام فك الحجز
                    _LoadDetainedVehicles(); // تحديث الجدول لتظهر الحالة الجديدة
                }
                else // في حال فشل التحديث في قاعدة البيانات
                {
                    MessageBox.Show("Failed to release vehicle.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); // رسالة خطأ للمستخدم
                }
            }
        }

        private void _LoadDetainedVehicles() // جلب كافة سجلات الحجز من القاعدة وربطها بالجدول
        {
            _dtDetained = clsDetainedVehicle.GetAllDetainedVehicles(); // تخزين البيانات في حقل الكلاس _dtDetained
            dgvDetained.DataSource = _dtDetained; // ربط الجدول بمصدر البيانات لعرض الصفوف والأعمدة تلقائياً
            foreach (DataGridViewColumn col in dgvDetained.Columns) // المرور على جميع الأعمدة المولّدة
                col.Width = 145; // عرض ثابت موحّد يتكامل مع شريط التمرير الأفقي
            _ApplyFilter(); // الحفاظ على الفلتر المختار حالياً بعد كل تحديث
        }

        private void _ApplyFilter() // تصفية البيانات محلياً في الذاكرة عبر RowFilter دون إعادة الاتصال بقاعدة البيانات
        {
            if (_dtDetained == null) return; // خروج آمن قبل تحميل البيانات

            string releasedCol = _FindDataTableColumnName(_dtDetained, "IsReleased", "Released"); // البحث المرن عن عمود الإفراج في DataTable
            string releaseDateCol = _FindDataTableColumnName(_dtDetained, "ReleaseDate"); // البحث عن عمود تاريخ الإفراج كخيار بديل

            if (cmbFilter.SelectedIndex == 1) // المحجوزة حالياً فقط (Currently Detained Only)
            {
                if (releasedCol != null) // إذا توفر عمود منطقي لحالة الإفراج
                    _dtDetained.DefaultView.RowFilter = $"[{releasedCol}] = false"; // الأقواس المربعة تحمي اسم العمود إذا احتوى مسافات
                else if (releaseDateCol != null) // البديل عند الاعتماد على تاريخ الإفراج
                    _dtDetained.DefaultView.RowFilter = $"[{releaseDateCol}] IS NULL"; // غياب تاريخ الإفراج يعني أن المركبة ما زالت محجوزة
            }
            else if (cmbFilter.SelectedIndex == 2) // المُفرج عنها فقط (Released Vehicles Only)
            {
                if (releasedCol != null) // إذا توفر عمود منطقي لحالة الإفراج
                    _dtDetained.DefaultView.RowFilter = $"[{releasedCol}] = true"; // إظهار الصفوف المُفرج عنها فقط
                else if (releaseDateCol != null) // البديل عند الاعتماد على تاريخ الإفراج
                    _dtDetained.DefaultView.RowFilter = $"[{releaseDateCol}] IS NOT NULL"; // وجود تاريخ إفراج يعني انتهاء الحجز
            }
            else // عرض جميع السجلات (All Detention Records)
            {
                _dtDetained.DefaultView.RowFilter = ""; // تفريغ الفلتر لإظهار كل الصفوف
            }
        }
    }
}