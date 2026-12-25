using System; // استدعاء الأنواع الأساسية مثل StringComparison و Convert
using System.Data; // استدعاء DataTable و DataRow لمعالجة الجداول الخمسة
using System.Drawing; // استدعاء Color و Font و Point و Size للتصميم
using System.Windows.Forms; // استدعاء أدوات WinForms لبناء الشاشة
using DVLD_BussnessLayer; // استدعاء طبقة الأعمال لجلب المركبة وسجلاتها الخمسة

namespace DVLD_PresentationLayer.Vehicles // نطاق الأسماء الخاص بشاشات إدارة المركبات
{
    public partial class frmVehicleFullHistory : Form // شاشة السجل التاريخي الكامل والتدقيق الجنائي للمركبة
    {
        private clsVehicle _selectedVehicle; // يحفظ كائن المركبة الحالية بعد البحث عنها برقم اللوحة

        private readonly Color _clrDarkCharcoal = Color.FromArgb(28, 34, 42); // readonly لأن Color.FromArgb تُحسب وقت التشغيل
        private readonly Color _clrWarmGold = Color.FromArgb(212, 163, 89); // اللون الذهبي الأساسي للهوية البصرية
        private readonly Color _clrDeepGold = Color.FromArgb(166, 120, 46); // درجة ذهبي أغمق لتوضيح النص فوق الخلفية البيضاء
        private readonly Color _clrIvoryBg = Color.FromArgb(247, 246, 242); // لون الخلفية العاجي الفاتح للفورم

        private TextBox txtPlateSearch; // مربع إدخال رقم اللوحة للبحث
        private Button btnSearch; // زر تحميل السجل الكامل

        private Label lblVehicleTitleVal; // عرض رقم المركبة واللوحة والماركة والموديل والسنة
        private Label lblOwnerVal; // بيانات المالك الحالي
        private Label lblSpecsVal; // رقم الهيكل (VIN) ومواصفات الهيكل وفئة الرخصة
        private Label lblMechanicalSpecsVal; // المواصفات الميكانيكية والمحرك وناقل الحركة والوزن
        private Label lblStatusBadgesVal; // ملخص الحالة القانونية والامتثال (فعالة/محجوزة/مخالفات/فحص)
        private Label lblForensicBadgesVal; // ملخص الحوادث وآخر قراءة عداد وكشف التلاعب

        private TabControl tabHistory; // عنصر التبويبات الذي يجمع السجلات الخمسة في شاشة واحدة
        private TabPage tpOwnership; // تبويب سجل نقل الملكية
        private TabPage tpInspections; // تبويب سجل الفحوص الفنية
        private TabPage tpViolations; // تبويب سجل المخالفات المرورية
        private TabPage tpDetentions; // تبويب سجل الحجز وفك الحجز
        private TabPage tpAccidents; // تبويب سجل الحوادث

        private DataGridView dgvOwnership; // جدول عرض تاريخ الملكية
        private DataGridView dgvInspections; // جدول عرض الفحوص الفنية
        private DataGridView dgvViolations; // جدول عرض المخالفات المرورية
        private DataGridView dgvDetentions; // جدول عرض الحجوزات
        private DataGridView dgvAccidents; // جدول عرض الحوادث

        public frmVehicleFullHistory() // باني الشاشة (Constructor)
        {
            InitializeComponent(); // تهيئة الفورم الأساسية المولّدة تلقائياً في Designer.cs
            _BuildUI(); // بناء كامل عناصر الشاشة وتنسيقها برمجياً
        }

        private void _BuildUI() // دالة بناء وتوزيع عناصر الشاشة برمجياً
        {
            this.BackColor = _clrIvoryBg; // تطبيق لون الخلفية العام
            this.Padding = new Padding(8, 10, 12, 10); // هوامش داخلية تفصل العناصر عن حواف الفورم

            Panel pnlTitle = new Panel { Dock = DockStyle.Top, Height = 38, BackColor = Color.Transparent }; // حاوية شفافة لعنوان الشاشة بأعلى الفورم
            Label lblTitle = new Label // عنوان الشاشة الرئيسي
            {
                Text = "Vehicle Complete Lifecycle & Forensic Audit History", // نص العنوان
                Font = new Font("Segoe UI", 14.5F, FontStyle.Bold), // خط كبير وعريض للعنوان
                ForeColor = _clrDarkCharcoal, // لون داكن واضح فوق الخلفية العاجية
                Location = new Point(2, 4), // موضع العنوان داخل حاويته
                AutoSize = true // ضبط حجم الـ Label تلقائياً على قد النص
            };
            pnlTitle.Controls.Add(lblTitle); // إضافة العنوان إلى حاويته

            // Search & Summary Card
            Panel pnlSummary = new Panel // بطاقة البحث والملخص البيضاء أسفل العنوان
            {
                Dock = DockStyle.Top, // تثبيت البطاقة تحت العنوان بعرض كامل
                Height = 216, // ارتفاع ثابت يتسع للبحث و6 أسطر ملخص
                BackColor = Color.White, // خلفية بيضاء لإبراز البطاقة
                BorderStyle = BorderStyle.FixedSingle // إطار رفيع حول البطاقة لتمييزها عن الخلفية
            };

            Label lblSearchPrompt = new Label // تسمية مربع البحث عن المركبة
            {
                Text = "Search Vehicle by Plate Number:", // النص التوجيهي للبحث
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold), // خط عريض واضح
                ForeColor = _clrDarkCharcoal, // لون داكن فوق الأبيض
                Location = new Point(14, 15), // موضع التسمية أعلى يسار البطاقة
                AutoSize = true // ملاءمة الحجم للنص
            };
            txtPlateSearch = new TextBox // مربع إدخال رقم اللوحة
            {
                Font = new Font("Segoe UI", 10F), // خط مريح لكتابة رقم اللوحة
                Location = new Point(225, 12), // موضع المربع بجانب التسمية
                Size = new Size(195, 27) // أبعاد المربع
            };
            txtPlateSearch.KeyDown += (s, e) => // تفعيل البحث مباشرة عند ضغط زر Enter داخل صندوق اللوحة
            {
                if (e.KeyCode == Keys.Enter) // التحقق أن المفتاح المضغوط هو Enter
                {
                    e.SuppressKeyPress = true; // يمنع صوت التنبيه (Beep) الافتراضي لويندوز عند ضغط Enter
                    _LoadFullVehicleHistory(); // تنفيذ البحث وتحميل كامل السجل
                }
            };

            btnSearch = new Button // إنشاء زر البحث وتحميل السجل
            {
                Text = "Load Full History", // النص الظاهر على الزر
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold), // خط عريض واضح
                BackColor = _clrDarkCharcoal, // خلفية داكنة
                ForeColor = _clrWarmGold, // نص ذهبي
                FlatStyle = FlatStyle.Flat, // نمط مسطح بدون بروز ويندوز الافتراضي
                Location = new Point(430, 11), // موضع الزر بجانب مربع البحث
                Size = new Size(155, 29), // أبعاد الزر
                Cursor = Cursors.Hand // مؤشر يد عند التمرير
            };
            btnSearch.FlatAppearance.BorderColor = _clrWarmGold; // تلوين إطار الزر بالذهبي
            btnSearch.FlatAppearance.BorderSize = 1; // سماكة إطار 1 بكسل
            btnSearch.Click += (s, e) => _LoadFullVehicleHistory(); // ربط الضغط على الزر بدالة جلب السجلات

            Panel pnlLine = new Panel // لوحة بارتفاع 1 بكسل تعمل كخط أفقي فاصل بين البحث والملخص
            {
                Location = new Point(14, 48), // موقع الخط أسفل شريط البحث
                Size = new Size(920, 1), // عرض 920 بكسل وارتفاع 1 بكسل
                BackColor = Color.LightGray // لون رمادي فاتح للخط الفاصل
            };

            lblVehicleTitleVal = new Label // السطر الأول: عنوان وهوية المركبة
            {
                Text = "Vehicle: Enter a plate number above to view its complete record.", // نص توجيهي يظهر قبل إجراء البحث
                Font = new Font("Segoe UI", 10.5F, FontStyle.Bold), // خط أكبر قليلاً لإبراز هوية المركبة
                ForeColor = _clrDeepGold, // ذهبي داكن للوضوح فوق الأبيض
                Location = new Point(14, 56), // موضع السطر الأول
                AutoSize = true // تمدد تلقائي للنص
            };

            lblOwnerVal = new Label // السطر الثاني: بيانات المالك الحالي
            {
                Text = "Current Owner: ---", // قيمة مؤقتة "---" لحين تحميل بيانات المركبة
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold), // خط عريض لإبراز اسم المالك
                ForeColor = _clrDarkCharcoal, // لون نص داكن
                Location = new Point(14, 83), // موضع السطر الثاني
                AutoSize = true // تمدد تلقائي للنص
            };

            lblSpecsVal = new Label // السطر الثالث: رقم الهيكل واللون والبودي والفئة
            {
                Text = "Registration & Body: ---", // قيمة مؤقتة قبل البحث
                Font = new Font("Segoe UI", 9.5F), // خط عادي للتفاصيل
                ForeColor = Color.FromArgb(60, 60, 60), // رمادي داكن مقروء
                Location = new Point(14, 108), // موضع السطر الثالث
                AutoSize = true // تمدد تلقائي للنص
            };

            lblMechanicalSpecsVal = new Label // السطر الرابع: المحرك والقدرة والعزم وناقل الحركة
            {
                Text = "Mechanical & Engine Specs: ---", // قيمة مؤقتة قبل البحث
                Font = new Font("Segoe UI", 9.5F), // خط عادي للتفاصيل الميكانيكية
                ForeColor = Color.FromArgb(40, 55, 71), // لون كحلي رمادي لتمييز السطر الميكانيكي
                Location = new Point(14, 132), // موضع السطر الرابع
                AutoSize = true // تمدد تلقائي للنص
            };

            lblStatusBadgesVal = new Label // السطر الخامس: شارات الامتثال القانوني الأربعة
            {
                Text = "Compliance Summary: ---", // قيمة مؤقتة قبل البحث
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold), // خط عريض للتحذيرات القانونية
                ForeColor = Color.DimGray, // لون حيادي قبل التلوين بالأخضر أو الأحمر حسب النتيجة
                Location = new Point(14, 158), // موضع السطر الخامس
                AutoSize = true // تمدد تلقائي للنص
            };

            lblForensicBadgesVal = new Label // السطر السادس: شارات الحوادث وسلامة العداد
            {
                Text = "Forensic & Safety Check: ---", // قيمة مؤقتة قبل البحث
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold), // خط عريض للتحذير الجنائي
                ForeColor = Color.DimGray, // لون حيادي قبل التقييم
                Location = new Point(14, 183), // موضع السطر السادس
                AutoSize = true // تمدد تلقائي للنص
            };

            pnlSummary.Controls.AddRange(new Control[] // إضافة عناصر البطاقة دفعة واحدة (أرتب وأسرع من Add منفصلة)
            {
                lblSearchPrompt, txtPlateSearch, btnSearch, pnlLine, // عناصر البحث والخط الفاصل
                lblVehicleTitleVal, lblOwnerVal, lblSpecsVal, lblMechanicalSpecsVal, lblStatusBadgesVal, lblForensicBadgesVal // أسطر الملخص الستة
            });

            Panel pnlSpacer = new Panel { Dock = DockStyle.Top, Height = 8, BackColor = Color.Transparent }; // فاصل عمودي شفاف بين البطاقة والتبويبات

            // 5 Categorized History Tabs
            tabHistory = new TabControl // حاوية التبويبات الخمسة
            {
                Dock = DockStyle.Fill, // يشغل كامل المساحة المتبقية من الشاشة
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold) // خط عريض لعناوين التبويبات
            };

            tpOwnership = new TabPage("1. Ownership Transfers (0)"); // يبدأ العداد بـ (0) ويتحدث ديناميكياً بعد البحث
            tpInspections = new TabPage("2. Technical Inspections (0)"); // تبويب الفحوص الفنية مع عداد
            tpViolations = new TabPage("3. Traffic Violations (0)"); // تبويب المخالفات المرورية مع عداد
            tpDetentions = new TabPage("4. Detain & Release Log (0)"); // تبويب الحجز وفك الحجز مع عداد
            tpAccidents = new TabPage("5. Accidents History (0)"); // تبويب سجل الحوادث مع عداد

            dgvOwnership = _CreateStyledGrid(); // استخدام دالة Factory لتوحيد التصميم دون تكراره 5 مرات
            dgvInspections = _CreateStyledGrid(); // جدول الفحوص الفنية
            dgvViolations = _CreateStyledGrid(); // جدول المخالفات المرورية
            dgvDetentions = _CreateStyledGrid(); // جدول الحجوزات
            dgvAccidents = _CreateStyledGrid(); // جدول الحوادث

            tpOwnership.Controls.Add(dgvOwnership); // وضع جدول الملكية داخل تبويبه
            tpInspections.Controls.Add(dgvInspections); // وضع جدول الفحوص داخل تبويبه
            tpViolations.Controls.Add(dgvViolations); // وضع جدول المخالفات داخل تبويبه
            tpDetentions.Controls.Add(dgvDetentions); // وضع جدول الحجوزات داخل تبويبه
            tpAccidents.Controls.Add(dgvAccidents); // وضع جدول الحوادث داخل تبويبه

            tabHistory.TabPages.AddRange(new TabPage[] { tpOwnership, tpInspections, tpViolations, tpDetentions, tpAccidents }); // إضافة التبويبات الخمسة دفعة واحدة

            this.Controls.Add(tabHistory); // يُضاف Fill أولاً حتى يحجز فقط ما تبقى بعد عناصر Top
            this.Controls.Add(pnlSpacer); // WinForms يطبق ترتيب Dock بالعكس (من آخر عنصر مضاف للأول)
            this.Controls.Add(pnlSummary); // إضافة بطاقة البحث والملخص
            this.Controls.Add(pnlTitle); // يُضاف أخيراً ليتربع بأعلى الشاشة فوق الجميع
        }

        private DataGridView _CreateStyledGrid() // دالة مساعدة تنشئ DataGridView موحّداً للعرض فقط
        {
            DataGridView dgv = new DataGridView // إنشاء كائن الجدول
            {
                Dock = DockStyle.Fill, // الجدول يملأ كامل مساحة التبويب
                BackgroundColor = Color.White, // خلفية بيضاء للجدول
                BorderStyle = BorderStyle.FixedSingle, // إطار رفيع حول الجدول
                AllowUserToAddRows = false, // إخفاء السطر الفارغ المخصص لإضافة سجل جديد
                AllowUserToDeleteRows = false, // منع حذف السجلات بزر Delete من الجدول
                ReadOnly = true, // جعل البيانات للقراءة والتدقيق فقط دون تعديل مباشر
                SelectionMode = DataGridViewSelectionMode.FullRowSelect, // تحديد الصف بالكامل عند الضغط على أي خلية
                MultiSelect = false, // السماح بتحديد سطر واحد فقط في كل مرة
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None, // إيقاف ضغط الأعمدة ليتفعل التمرير الأفقي بالعرض المحدد
                ScrollBars = ScrollBars.Both, // تفعيل شريط التمرير الأفقي والعمودي معاً
                RowHeadersVisible = false, // إخفاء عمود الترويسة الفارغ أقصى اليسار لمظهر أنظف
                Font = new Font("Segoe UI", 9F) // خط موحّد لخلايا الجدول
            };
            dgv.ColumnHeadersDefaultCellStyle.BackColor = _clrDarkCharcoal; // خلفية داكنة لعناوين الأعمدة
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = _clrWarmGold; // خط ذهبي لعناوين الأعمدة
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold); // خط عريض لعناوين الأعمدة
            dgv.ColumnHeadersDefaultCellStyle.WrapMode = DataGridViewTriState.False; // منع التفاف عنوان العمود لأكثر من سطر
            dgv.DefaultCellStyle.WrapMode = DataGridViewTriState.False; // منع التفاف نص الخلايا للحفاظ على ارتفاع صف موحد
            dgv.DefaultCellStyle.SelectionBackColor = Color.FromArgb(236, 222, 196); // لون ذهبي فاتح لتظليل السطر المحدد
            dgv.DefaultCellStyle.SelectionForeColor = Color.Black; // نص أسود فوق التظليل الذهبي الفاتح
            dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(250, 249, 246); // تلوين متناوب للأسطر لتسهيل القراءة
            dgv.EnableHeadersVisualStyles = false; // ضرورية لكي يطبق WinForms ألوان العناوين المخصصة بدل سمة النظام
            dgv.ColumnHeadersHeight = 34; // ارتفاع شريط عناوين الأعمدة
            dgv.RowTemplate.Height = 28; // ارتفاع كل سطر بيانات
            return dgv; // إرجاع الجدول المنسّق
        }

        private clsVehicle _FindVehicleByPlate(string plate) // البحث عن المركبة عبر رقم اللوحة وإرجاع كائنها الكامل
        {
            DataTable dt = clsVehicle.GetAllVehicles(); // جلب جدول جميع المركبات من طبقة البزنس
            foreach (DataRow row in dt.Rows) // المرور على كل صف لمطابقة رقم اللوحة
            {
                if (row["PlateNumber"].ToString().Equals(plate, StringComparison.OrdinalIgnoreCase)) // مقارنة غير حساسة لحالة الأحرف (a == A)
                    return clsVehicle.Find(Convert.ToInt32(row["VehicleID"])); // تحويل المعرّف لـ int واستدعاء Find لتحميل الكائن الكامل
            }
            return null; // لم يُعثر على مركبة تطابق اللوحة المدخلة
        }

        private void _LoadFullVehicleHistory() // دالة جلب وتعبئة كامل التاريخ والملخص الجنائي للمركبة
        {
            string plate = txtPlateSearch.Text.Trim(); // حذف المسافات الزائدة من بداية ونهاية النص
            if (string.IsNullOrEmpty(plate)) // Guard Clause لمنع تنفيذ البحث إذا كان الحقل فارغاً
            {
                MessageBox.Show("Please enter a Plate Number.", "Input Required", MessageBoxButtons.OK, MessageBoxIcon.Warning); // تنبيه لإدخال رقم اللوحة
                return; // خروج مبكر
            }

            _selectedVehicle = _FindVehicleByPlate(plate); // البحث عن المركبة وتخزينها
            if (_selectedVehicle == null) // في حال عدم وجود مركبة بهذه اللوحة يتم تصفير بيانات الملخص
            {
                lblVehicleTitleVal.Text = "Vehicle: Not Found"; // إظهار عدم العثور
                lblOwnerVal.Text = "Current Owner: ---"; // تصفير المالك
                lblSpecsVal.Text = "Registration & Body: ---"; // تصفير مواصفات الهيكل
                lblMechanicalSpecsVal.Text = "Mechanical & Engine Specs: ---"; // تصفير المواصفات الميكانيكية
                lblStatusBadgesVal.Text = "Compliance Summary: ---"; // تصفير ملخص الامتثال
                lblForensicBadgesVal.Text = "Forensic & Safety Check: ---"; // تصفير الملخص الجنائي
                MessageBox.Show("No vehicle found matching this Plate Number.", "Not Found", MessageBoxButtons.OK, MessageBoxIcon.Error); // رسالة خطأ للمستخدم
                return; // خروج مبكر
            }

            int vid = _selectedVehicle.VehicleID; // اختصار معرّف المركبة لتمريره لجميع الاستعلامات التالية
            clsPerson owner = _selectedVehicle.OwnerInfo; // جلب بيانات المالك المرتبط بالمركبة
            clsLicenseClass lc = clsLicenseClass.Find(_selectedVehicle.RequiredLicenseClassID); // جلب بيانات فئة الرخصة المطلوبة

            lblVehicleTitleVal.Text = $"Vehicle #{vid}: [{_selectedVehicle.PlateNumber}]  {_selectedVehicle.Make} {_selectedVehicle.Model} ({_selectedVehicle.ManufactureYear})"; // دمج المتغيرات في نص واحد عبر $""
            lblOwnerVal.Text = owner != null // فحص Null لتجنب خطأ في حال تعذر تحميل كائن المالك
                ? $"Current Owner: {owner.FirstName} {owner.SecondName} {owner.LastName}  |  National No: {owner.NationalNo}  |  Phone: {owner.Phone}" // عرض الاسم الكامل والرقم الوطني والهاتف
                : $"Current Owner ID: {_selectedVehicle.CurrentOwnerPersonID}"; // بديل احتياطي يعرض الرقم المعرّف فقط

            lblSpecsVal.Text = // تجميع رقم الشاصي واللون والهيكل وفئة الرخصة
                $"VIN: {_selectedVehicle.ChassisNumber}  |  Color: {_selectedVehicle.Color}  |  Body: {_selectedVehicle.BodyType} " + // رقم الهيكل واللون ونوع البودي
                $"({_selectedVehicle.NumberOfDoors} Doors, {_selectedVehicle.SeatingCapacity} Seats)  |  Class: {(lc != null ? lc.ClassName : "N/A")}"; // حماية من Null لاسم فئة الرخصة

            string engineSummary = _selectedVehicle.FuelType.Equals("Electric", StringComparison.OrdinalIgnoreCase) // تمييز السيارات الكهربائية حتى لا تعرض سعة محرك وأسطوانات 0
                ? "Electric Motor" // وصف بديل للسيارات الكهربائية
                : $"{_selectedVehicle.EngineCapacityCC} CC ({_selectedVehicle.CylindersCount} Cyl)"; // سعة المحرك وعدد الأسطوانات لغير الكهربائية

            lblMechanicalSpecsVal.Text = // تجميع المواصفات الميكانيكية في سطر واحد
                $"Engine: {engineSummary}  |  Power: {_selectedVehicle.HorsepowerHP} HP  |  Torque: {_selectedVehicle.TorqueNm} Nm  |  " + // المحرك والحصان والعزم
                $"Fuel: {_selectedVehicle.FuelType} (Tank: {_selectedVehicle.FuelTankCapacityLiters} L)  |  " + // نوع الوقود وسعة الخزان
                $"Gearbox: {_selectedVehicle.TransmissionType} ({_selectedVehicle.DriveType})  |  Weight: {_selectedVehicle.CurbWeightKg:N0} Kg"; // :N0 لتنسيق الرقم بفواصل آلاف دون منازل عشرية

            bool isDetained = clsDetainedVehicle.IsVehicleDetained(vid); // فحص إذا كانت المركبة محجوزة حالياً
            bool hasUnpaid = clsTrafficViolation.HasUnpaidViolations(vid); // فحص وجود مخالفات غير مدفوعة
            bool hasInspection = clsTechnicalInspection.HasValidTechnicalInspection(vid); // فحص صلاحية الفحص الفني الحالي

            lblStatusBadgesVal.Text = // تجميع شارات الامتثال الأربعة
                $"Status: {(_selectedVehicle.IsActive ? "ACTIVE" : "INACTIVE (SCRAPPED)")}   |   " + // تحويل القيم المنطقية إلى أوصاف نصية واضحة
                $"Impoundment: {(isDetained ? "DETAINED" : "CLEAR")}   |   " + // حالة الحجز
                $"Violations: {(hasUnpaid ? "UNPAID FINES EXIST" : "ALL CLEAR")}   |   " + // حالة المخالفات
                $"Inspection: {(hasInspection ? "VALID" : "EXPIRED / NONE")}"; // حالة الفحص الفني
            lblStatusBadgesVal.ForeColor = (_selectedVehicle.IsActive && !isDetained && !hasUnpaid && hasInspection) // أخضر فقط عند تحقق كل شروط السلامة القانونية الأربعة
                ? Color.FromArgb(22, 101, 52) // أخضر داكن (مستوفاة للشروط)
                : Color.FromArgb(185, 28, 28); // أحمر داكن (يوجد عائق أو مخالفة)

            // Load all 5 tables
            DataTable dtOwn = clsVehicleOwnership.GetOwnershipHistory(vid); // جلب تاريخ نقل الملكية
            DataTable dtInsp = clsTechnicalInspection.GetVehicleInspections(vid); // جلب سجل الفحوص الفنية
            DataTable dtViol = clsTrafficViolation.GetVehicleViolations(vid); // جلب سجل المخالفات المرورية
            DataTable dtDet = clsDetainedVehicle.GetVehicleDetainHistory(vid); // جلب سجل الحجز وفك الحجز
            DataTable dtAcc = clsVehicleAccident.GetVehicleAccidents(vid); // جلب سجل الحوادث

            int lastMileage = clsTechnicalInspection.GetLastRecordedMileage(vid); // أعلى/آخر قراءة عداد مسجلة بالفحوص
            bool isTampered = clsTechnicalInspection.IsOdometerTampered(vid); // فحص تاريخي إذا كُشف تلاعب بالعداد بأي فحص سابق

            lblForensicBadgesVal.Text = // تجميع شارات التدقيق الجنائي
                $"Accidents Recorded: {dtAcc.Rows.Count}   |   " + // عدد الحوادث من عدد صفوف الجدول
                $"Last Odometer: {lastMileage:N0} KM   |   " + // عرض الكيلومترات مفصولة بفواصل آلاف
                $"Odometer Integrity: {(isTampered ? "TAMPERED (ROLLED BACK!)" : "CLEAN")}"; // حالة سلامة العداد
            lblForensicBadgesVal.ForeColor = isTampered ? Color.FromArgb(185, 28, 28) : Color.FromArgb(22, 101, 52); // أحمر عند كشف تلاعب وأخضر إذا سليم

            dgvOwnership.DataSource = dtOwn; // ربط جدول الملكية بالعرض
            dgvInspections.DataSource = dtInsp; // ربط جدول الفحوص بالعرض
            dgvViolations.DataSource = dtViol; // ربط جدول المخالفات بالعرض
            dgvDetentions.DataSource = dtDet; // ربط جدول الحجز بالعرض
            dgvAccidents.DataSource = dtAcc; // ربط جدول الحوادث بالعرض

            _FormatColumns(dgvOwnership); // توحيد عرض أعمدة جدول الملكية
            _FormatColumns(dgvInspections); // توحيد عرض أعمدة جدول الفحوص
            _FormatColumns(dgvViolations); // توحيد عرض أعمدة جدول المخالفات
            _FormatColumns(dgvDetentions); // توحيد عرض أعمدة جدول الحجز
            _FormatColumns(dgvAccidents); // توحيد عرض أعمدة جدول الحوادث

            if (dgvAccidents.Columns.Contains("SeverityLevel")) // التحقق من وجود العمود أولاً لتجنب استثناء إذا غاب من الـ DataTable
                dgvAccidents.Columns["SeverityLevel"].Visible = false; // إخفاء عمود المستوى الرقمي الداخلي مع بقائه متاحاً بالبيانات

            tpOwnership.Text = $"1. Ownership Transfers ({dtOwn.Rows.Count})"; // تحديث عنوان تبويب الملكية بعدد السجلات
            tpInspections.Text = $"2. Technical Inspections ({dtInsp.Rows.Count})"; // تحديث عنوان تبويب الفحوص بعدد السجلات
            tpViolations.Text = $"3. Traffic Violations ({dtViol.Rows.Count})"; // تحديث عنوان تبويب المخالفات بعدد السجلات
            tpDetentions.Text = $"4. Detain & Release Log ({dtDet.Rows.Count})"; // تحديث عنوان تبويب الحجز بعدد السجلات
            tpAccidents.Text = $"5. Accidents History ({dtAcc.Rows.Count})"; // تحديث عنوان تبويب الحوادث بعدد السجلات
        }

        private void _FormatColumns(DataGridView dgv) // ضبط عرض موحد لجميع أعمدة الجدول
        {
            foreach (DataGridViewColumn col in dgv.Columns) // المرور على الأعمدة المولّدة تلقائياً بعد تعيين DataSource
                col.Width = 160; // عرض ثابت 160 بكسل يتكامل مع شريط التمرير الأفقي
        }
    }
}