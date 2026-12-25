using DVLD_BussnessLayer; // استدعاء طبقة الأعمال للوصول لكلاسات المركبات والأشخاص والرخص ونقل الملكية
using DVLD_PresentationLayer.GlobalClasses; // استدعاء الكلاسات العامة مثل بيانات المستخدم الحالي
using System; // استدعاء الأنواع الأساسية مثل Environment و Convert
using System.Collections.Generic; // استدعاء List<T> لتجميع أسباب فشل الشروط
using System.Data; // استدعاء DataTable و DataRow لمعالجة الجداول
using System.Drawing; // استدعاء Color و Font و Point و Size للتصميم
using System.Windows.Forms; // استدعاء أدوات WinForms لبناء الشاشة

namespace DVLD_PresentationLayer.Vehicles // نطاق الأسماء الخاص بشاشات إدارة المركبات
{
    public partial class frmTransferVehicleOwnership : Form // شاشة نقل ملكية المركبة والتحقق من الشروط القانونية الخمسة
    {
        private clsVehicle _selectedVehicle; // يحفظ كائن المركبة المختارة بعد البحث عنها برقم اللوحة
        private clsPerson _buyerPerson; // يحفظ كائن المشتري الجديد بعد البحث عنه

        private readonly Color _clrDarkCharcoal = Color.FromArgb(28, 34, 42); // readonly لأن FromArgb تُحسب وقت التشغيل ولا تقبل const
        private readonly Color _clrWarmGold = Color.FromArgb(212, 163, 89); // اللون الذهبي الأساسي للهوية البصرية
        private readonly Color _clrDeepGold = Color.FromArgb(166, 120, 46); // ذهبي أغمق لوضوح النص فوق الخلفية البيضاء
        private readonly Color _clrIvoryBg = Color.FromArgb(247, 246, 242); // لون الخلفية العاجي الفاتح للفورم

        private TextBox txtPlateSearch; // مربع إدخال رقم اللوحة للبحث عن المركبة
        private Button btnFindVehicle; // زر البحث عن المركبة
        private Label lblVehicleInfoVal; // يعرض ملخص المركبة المختارة
        private Label lblCurrentOwnerVal; // يعرض اسم المالك الحالي ورقمه الوطني
        private Label lblRequiredClassVal; // يعرض فئة الرخصة المطلوبة لقيادة المركبة
        private Label lblForensicNoticeVal; // يعرض ملخص الحوادث وسلامة العداد قبل إتمام البيع

        private TextBox txtBuyerSearch; // مربع إدخال الرقم الوطني أو معرّف المشتري
        private Button btnFindBuyer; // زر البحث عن المشتري الجديد
        private Label lblBuyerNameVal; // يعرض الاسم الكامل للمشتري
        private Label lblBuyerNationalNoVal; // يعرض الرقم الوطني للمشتري

        private Label lblRule1Status; // مؤشر الشرط 1 (المشتري غير المالك الحالي)
        private Label lblRule2Status; // مؤشر الشرط 2 (مركبة فعالة وغير محجوزة)
        private Label lblRule3Status; // مؤشر الشرط 3 (لا مخالفات غير مدفوعة)
        private Label lblRule4Status; // مؤشر الشرط 4 (فحص فني ساري الصلاحية)
        private Label lblRule5Status; // مؤشر الشرط 5 (رخصة فعالة مطابقة للفئة للمشتري)

        private NumericUpDown numSalePrice; // أداة رقمية لمنع إدخال نص أو سعر سالب
        private TextBox txtNotes; // مربع ملاحظات عملية نقل الملكية
        private Button btnTransfer; // زر تأكيد وتنفيذ نقل الملكية
        private DataGridView dgvHistory; // جدول سجل انتقال الملكية أسفل الشاشة

        public frmTransferVehicleOwnership() // باني الشاشة (Constructor)
        {
            InitializeComponent(); // تهيئة الفورم الأساسية المولّدة تلقائياً في Designer.cs
            _BuildUI(); // بناء وتوزيع كامل عناصر الواجهة برمجياً
            _LoadAllHistory(); // عرض سجل كل عمليات نقل الملكية افتراضياً عند فتح الشاشة
        }

        private void _BuildUI() // دالة بناء عناصر الشاشة وتوزيعها برمجياً
        {
            this.BackColor = _clrIvoryBg; // تطبيق لون الخلفية العاجي العام
            this.AutoScroll = true; // تفعيل التمرير تلقائياً بحال كانت الشاشة أصغر من المحتوى
            this.Padding = new Padding(8, 10, 12, 10); // هوامش داخلية تفصل العناصر عن حواف الفورم

            Panel pnlTitle = new Panel { Dock = DockStyle.Top, Height = 38, BackColor = Color.Transparent }; // حاوية شفافة لعنوان الشاشة بالأعلى
            Label lblTitle = new Label // عنوان الشاشة الرئيسي
            {
                Text = "Vehicle Ownership Transfer & Legal Compliance Check", // نص العنوان
                Font = new Font("Segoe UI", 14.5F, FontStyle.Bold), // خط كبير وعريض
                ForeColor = _clrDarkCharcoal, // لون داكن واضح فوق الخلفية العاجية
                Location = new Point(2, 4), // موضع العنوان داخل حاويته
                AutoSize = true // ملاءمة الحجم مع طول النص
            };
            pnlTitle.Controls.Add(lblTitle); // إضافة العنوان إلى لوحته

            // Top Selection Panel (Vehicle + Buyer)
            Panel pnlSelection = new Panel // البطاقة العلوية التي تجمع البحث عن المركبة والمشتري
            {
                Dock = DockStyle.Top, // تثبيت البطاقة أسفل العنوان بعرض كامل
                Height = 178, // ارتفاع ثابت للبطاقة العلوية
                BackColor = Color.White, // خلفية بيضاء لإبراز البطاقة
                BorderStyle = BorderStyle.FixedSingle // إطار رفيع حول البطاقة
            };

            // Left Half: Vehicle Search
            Label lblVehHdr = new Label // عنوان القسم الأيسر (اختيار المركبة)
            {
                Text = "1. Select Vehicle (Plate Number)", // نص العنوان
                Font = new Font("Segoe UI", 10F, FontStyle.Bold), // خط عريض متوسط
                ForeColor = _clrDeepGold, // ذهبي داكن للوضوح فوق الأبيض
                Location = new Point(14, 10), // موضع العنوان أعلى اليسار
                AutoSize = true // تمدد تلقائي للنص
            };
            pnlSelection.Controls.Add(lblVehHdr); // إضافة العنوان للبطاقة

            txtPlateSearch = new TextBox { Font = new Font("Segoe UI", 9.5F), Location = new Point(14, 38), Size = new Size(175, 26) }; // مربع إدخال رقم اللوحة
            pnlSelection.Controls.Add(txtPlateSearch); // إضافة مربع البحث للبطاقة

            btnFindVehicle = _CreateGoldButton("Find Vehicle", 196, 37, 110, BtnFindVehicle_Click); // إنشاء الزر عبر Factory وربطه مباشرة بدالة البحث
            pnlSelection.Controls.Add(btnFindVehicle); // إضافة زر البحث عن المركبة للبطاقة

            lblVehicleInfoVal = _AddStatusLine(pnlSelection, "Vehicle:", "Not Selected", 14, 74); // تنشئ العنوان والقيمة وترجع Label القيمة فقط للتحديث لاحقاً
            lblCurrentOwnerVal = _AddStatusLine(pnlSelection, "Current Owner:", "---", 14, 98); // سطر عرض المالك الحالي
            lblRequiredClassVal = _AddStatusLine(pnlSelection, "Required Class:", "---", 14, 122); // سطر عرض فئة الرخصة المطلوبة
            lblForensicNoticeVal = _AddStatusLine(pnlSelection, "Forensic Audit:", "---", 14, 146); // سطر عرض حالة العداد والحوادث

            // Vertical Divider
            Panel pnlDiv = new Panel { Location = new Point(465, 10), Size = new Size(1, 155), BackColor = Color.LightGray }; // خط عمودي بعرض 1 بكسل للفصل بين القسمين
            pnlSelection.Controls.Add(pnlDiv); // إضافة الخط الفاصل للبطاقة

            // Right Half: Buyer Search
            Label lblBuyerHdr = new Label // عنوان القسم الأيمن (اختيار المشتري)
            {
                Text = "2. Select New Owner / Buyer (National No)", // نص العنوان
                Font = new Font("Segoe UI", 10F, FontStyle.Bold), // خط عريض متوسط
                ForeColor = _clrDeepGold, // ذهبي داكن فوق الأبيض
                Location = new Point(485, 10), // موضع العنوان يمين الفاصل العمودي
                AutoSize = true // تمدد تلقائي للنص
            };
            pnlSelection.Controls.Add(lblBuyerHdr); // إضافة عنوان المشتري للبطاقة

            txtBuyerSearch = new TextBox { Font = new Font("Segoe UI", 9.5F), Location = new Point(485, 38), Size = new Size(185, 26) }; // مربع إدخال الرقم الوطني أو معرّف المشتري
            pnlSelection.Controls.Add(txtBuyerSearch); // إضافة مربع بحث المشتري للبطاقة

            btnFindBuyer = _CreateGoldButton("Find Buyer", 678, 37, 110, BtnFindBuyer_Click); // إنشاء زر البحث عن المشتري وربطه بالحدث
            pnlSelection.Controls.Add(btnFindBuyer); // إضافة زر البحث عن المشتري للبطاقة

            lblBuyerNameVal = _AddStatusLine(pnlSelection, "Buyer Name:", "Not Selected", 485, 78); // سطر عرض اسم المشتري
            lblBuyerNationalNoVal = _AddStatusLine(pnlSelection, "National No:", "---", 485, 106); // سطر عرض الرقم الوطني للمشتري

            Panel pnlSpacer1 = new Panel { Dock = DockStyle.Top, Height = 8, BackColor = Color.Transparent }; // فاصل عمودي شفاف بين البطاقتين

            // Middle Panel: 5 Legal Constraints + Transfer Action
            Panel pnlRules = new Panel // البطاقة الوسطى لعرض الشروط القانونية الخمسة وتفاصيل الصفقة
            {
                Dock = DockStyle.Top, // تثبيت البطاقة بعرض كامل
                Height = 175, // ارتفاع ثابت يتسع للخمس شروط وأدوات التأكيد
                BackColor = Color.White, // خلفية بيضاء لإبراز البطاقة
                BorderStyle = BorderStyle.FixedSingle // إطار رفيع حول البطاقة
            };

            Label lblRulesHdr = new Label // عنوان بطاقة الشروط القانونية
            {
                Text = "3. Five Mandatory Legal Transfer Validations", // نص العنوان
                Font = new Font("Segoe UI", 10F, FontStyle.Bold), // خط عريض متوسط
                ForeColor = _clrDeepGold, // ذهبي داكن فوق الأبيض
                Location = new Point(14, 10), // موضع العنوان أعلى يسار البطاقة
                AutoSize = true // تمدد تلقائي للنص
            };
            pnlRules.Controls.Add(lblRulesHdr); // إضافة العنوان للبطاقة

            lblRule1Status = _AddRuleLabel(pnlRules, "Rule 1: Buyer must be different from Current Owner", 14, 38); // إضافة الشرط 1 بحالة مبدئية [PENDING]
            lblRule2Status = _AddRuleLabel(pnlRules, "Rule 2: Vehicle must be active and NOT detained", 14, 62); // إضافة الشرط 2 بحالة مبدئية [PENDING]
            lblRule3Status = _AddRuleLabel(pnlRules, "Rule 3: Vehicle must have ZERO unpaid traffic violations", 14, 86); // إضافة الشرط 3 بحالة مبدئية [PENDING]
            lblRule4Status = _AddRuleLabel(pnlRules, "Rule 4: Vehicle must hold a valid Technical Inspection", 14, 110); // إضافة الشرط 4 بحالة مبدئية [PENDING]
            lblRule5Status = _AddRuleLabel(pnlRules, "Rule 5: Buyer must hold an active License of Required Class", 14, 134); // إضافة الشرط 5 بحالة مبدئية [PENDING]

            // Right Side of Middle Panel: Sale Price & Confirm Button
            Label lblPrice = new Label // تسمية حقل سعر البيع
            {
                Text = "Sale Price ($):", // نص التسمية
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold), // خط عريض
                ForeColor = _clrDarkCharcoal, // لون داكن واضح
                Location = new Point(540, 38), // موضع التسمية يمين الشروط
                AutoSize = true // ملاءمة الحجم للنص
            };
            numSalePrice = new NumericUpDown // أداة رقمية لضبط سعر البيع
            {
                Font = new Font("Segoe UI", 9.5F), // حجم خط مريح للأرقام
                Location = new Point(665, 35), // موضع الحقل بجانب تسمية السعر
                Size = new Size(170, 26), // أبعاد الحقل
                Minimum = 0, // منع السعر السالب
                Maximum = 10000000, // الحد الأقصى المسموح به لسعر البيع
                DecimalPlaces = 2, // إظهار خانتين عشريتين للمبالغ المالية
                Value = 5000 // قيمة افتراضية عند فتح الشاشة
            };
            pnlRules.Controls.Add(lblPrice); // إضافة تسمية السعر للبطاقة
            pnlRules.Controls.Add(numSalePrice); // إضافة حقل السعر للبطاقة

            Label lblNotes = new Label // تسمية حقل ملاحظات نقل الملكية
            {
                Text = "Transfer Notes:", // نص التسمية
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold), // خط عريض
                ForeColor = _clrDarkCharcoal, // لون داكن واضح
                Location = new Point(540, 74), // موضع التسمية أسفل السعر
                AutoSize = true // ملاءمة الحجم للنص
            };
            txtNotes = new TextBox // مربع إدخال ملاحظات النقل
            {
                Font = new Font("Segoe UI", 9.5F), // خط عادي للنص المدخل
                Location = new Point(665, 71), // موضع المربع بجانب التسمية
                Size = new Size(270, 26) // أبعاد المربع
            };
            pnlRules.Controls.Add(lblNotes); // إضافة تسمية الملاحظات للبطاقة
            pnlRules.Controls.Add(txtNotes); // إضافة مربع الملاحظات للبطاقة

            btnTransfer = _CreateGoldButton("Confirm Ownership Transfer", 665, 115, 270, BtnTransfer_Click); // إنشاء زر تأكيد النقل وربطه بحدث النقر
            btnTransfer.Height = 36; // تكبير ارتفاع زر التأكيد لإبرازه عن أزرار البحث
            pnlRules.Controls.Add(btnTransfer); // إضافة زر التأكيد للبطاقة

            Panel pnlSpacer2 = new Panel { Dock = DockStyle.Top, Height = 8, BackColor = Color.Transparent }; // فاصل عمودي شفاف بين بطاقة الشروط والجدول

            dgvHistory = _CreateStyledGrid(); // بناء جدول سجل الملكية بالتنسيق الموحّد

            this.Controls.Add(dgvHistory); // يُضاف Fill أولاً حتى يشغل فقط ما تبقى من المساحة بعد عناصر Top
            this.Controls.Add(pnlSpacer2); // WinForms يطبق ترتيب Dock بالعكس (من آخر عنصر مضاف إلى الأول)
            this.Controls.Add(pnlRules); // إضافة بطاقة الشروط القانونية
            this.Controls.Add(pnlSpacer1); // إضافة الفاصل الأول
            this.Controls.Add(pnlSelection); // إضافة بطاقة البحث عن المركبة والمشتري
            this.Controls.Add(pnlTitle); // آخر عنصر Top مضاف يتربع بأعلى الشاشة
        }

        private Button _CreateGoldButton(string text, int x, int y, int width, EventHandler onClick) // Factory لبناء أزرار ذهبية موحّدة وتمرير حدث الضغط كمعامل
        {
            Button btn = new Button // إنشاء كائن زر جديد
            {
                Text = text, // نص الزر
                Font = new Font("Segoe UI", 9F, FontStyle.Bold), // خط عريض موحّد
                BackColor = _clrDarkCharcoal, // خلفية داكنة
                ForeColor = _clrWarmGold, // نص ذهبي
                FlatStyle = FlatStyle.Flat, // نمط مسطح عصري بدون بروز ويندوز
                Location = new Point(x, y), // موقع الزر
                Size = new Size(width, 28), // عرض مخصص وارتفاع 28 بكسل
                Cursor = Cursors.Hand // مؤشر يد عند التمرير
            };
            btn.FlatAppearance.BorderColor = _clrWarmGold; // لون الإطار الذهبي
            btn.FlatAppearance.BorderSize = 1; // سماكة الإطار 1 بكسل
            btn.Click += onClick; // ربط الزر بالدالة المُمرّرة
            return btn; // إرجاع الزر الجاهز
        }

        private Label _AddStatusLine(Panel parent, string title, string initialVal, int x, int y) // ينشئ زوج (عنوان ثابت + قيمة متغيرة) داخل اللوحة
        {
            Label lblT = new Label // تسمية العنوان الثابت
            {
                Text = title, // نص العنوان الثابت
                Font = new Font("Segoe UI", 9F, FontStyle.Bold), // خط عريض للعنوان
                ForeColor = Color.DimGray, // لون رمادي هادئ لتمييزه عن القيمة
                Location = new Point(x, y), // موضع العنوان
                AutoSize = true // تمدد تلقائي للنص
            };
            Label lblV = new Label // تسمية القيمة المتغيرة
            {
                Text = initialVal, // القيمة الابتدائية قبل البحث
                Font = new Font("Segoe UI", 9F, FontStyle.Bold), // خط عريض لإبراز القيمة
                ForeColor = _clrDarkCharcoal, // لون داكن واضح للقيمة
                Location = new Point(x + 108, y), // إزاحة ثابتة بمقدار 108 بكسل لمحاذاة القيم عمودياً
                AutoSize = true // تمدد تلقائي للنص
            };
            parent.Controls.Add(lblT); // إضافة العنوان للوحة الأب
            parent.Controls.Add(lblV); // إضافة القيمة للوحة الأب
            return lblV; // إرجاع Label القيمة فقط للتحكم به وتحديثه لاحقاً
        }

        private Label _AddRuleLabel(Panel parent, string ruleText, int x, int y) // إنشاء نص شرط قانوني بحالة ابتدائية [PENDING]
        {
            Label lbl = new Label // إنشاء تسمية الشرط
            {
                Text = $"[PENDING]  {ruleText}", // وضع البادئة المبدئية [PENDING]
                Font = new Font("Segoe UI", 9F, FontStyle.Bold), // خط عريض لوضوح الحالة
                ForeColor = Color.DimGray, // لون رمادي حيادي قبل التقييم
                Location = new Point(x, y), // موضع الشرط داخل بطاقة القواعد
                AutoSize = true // تمدد تلقائي للنص
            };
            parent.Controls.Add(lbl); // إضافة الشرط إلى بطاقة القواعد
            return lbl; // إرجاع المرجع لتحديث النص واللون لاحقاً
        }

        private DataGridView _CreateStyledGrid() // تجهيز جدول عرض للقراءة فقط بتصميم موحد
        {
            DataGridView dgv = new DataGridView // إنشاء كائن الجدول
            {
                Dock = DockStyle.Fill, // يشغل كامل المساحة السفلية المتبقية
                BackgroundColor = Color.White, // خلفية بيضاء للجدول
                BorderStyle = BorderStyle.FixedSingle, // إطار رفيع حول الجدول
                AllowUserToAddRows = false, // إخفاء صف الإضافة الفارغ بأسفل الجدول
                AllowUserToDeleteRows = false, // منع حذف السجلات بزر Delete
                ReadOnly = true, // جعل الجدول للعرض فقط ومنع تعديل الخلايا
                SelectionMode = DataGridViewSelectionMode.FullRowSelect, // تحديد الصف بالكامل عند النقر
                MultiSelect = false, // السماح بتحديد سطر واحد فقط
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None, // إيقاف ضغط الأعمدة لتفعيل التمرير الأفقي بالعرض المحدد
                ScrollBars = ScrollBars.Both, // تفعيل شريط التمرير الأفقي والعمودي
                RowHeadersVisible = false, // إخفاء عمود الترويسة الجانبي أقصى اليسار
                Font = new Font("Segoe UI", 9F) // خط موحّد للخلايا
            };
            dgv.ColumnHeadersDefaultCellStyle.BackColor = _clrDarkCharcoal; // خلفية داكنة لعناوين الأعمدة
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = _clrWarmGold; // نص ذهبي لعناوين الأعمدة
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold); // خط عريض لعناوين الأعمدة
            dgv.ColumnHeadersDefaultCellStyle.WrapMode = DataGridViewTriState.False; // منع التفاف العنوان لسطرين
            dgv.DefaultCellStyle.WrapMode = DataGridViewTriState.False; // الحفاظ على ارتفاع صف موحّد
            dgv.DefaultCellStyle.SelectionBackColor = Color.FromArgb(236, 222, 196); // لون ذهبي فاتح للصف المحدد
            dgv.DefaultCellStyle.SelectionForeColor = Color.Black; // نص أسود فوق التظليل الفاتح
            dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(250, 249, 246); // تلوين متناوب للأسطر لسهولة القراءة
            dgv.EnableHeadersVisualStyles = false; // ضرورية لتفعيل ألوان الترويسة المخصصة بدل سمة النظام
            dgv.ColumnHeadersHeight = 34; // ارتفاع شريط العناوين
            dgv.RowTemplate.Height = 28; // ارتفاع كل سطر بيانات
            return dgv; // إرجاع الجدول المنسّق
        }

        private clsVehicle _FindVehicleByPlate(string plate) // البحث عن المركبة برقم اللوحة وإرجاع كائنها الكامل
        {
            DataTable dt = clsVehicle.GetAllVehicles(); // جلب جدول كل المركبات من طبقة البزنس
            foreach (DataRow row in dt.Rows) // فحص الصفوف واحداً تلو الآخر
            {
                if (row["PlateNumber"].ToString().Equals(plate, StringComparison.OrdinalIgnoreCase)) // مقارنة غير حساسة لحالة الأحرف (A == a)
                    return clsVehicle.Find(Convert.ToInt32(row["VehicleID"])); // تحويل المعرّف لـ int وتحميل الكائن الكامل
            }
            return null; // إرجاع null بحال لم تُعثر على لوحة مطابقة
        }

        private void BtnFindVehicle_Click(object sender, EventArgs e) // حدث البحث عن المركبة المراد نقل ملكيتها
        {
            string plate = txtPlateSearch.Text.Trim(); // قص المسافات الزائدة من طرفي النص
            if (string.IsNullOrEmpty(plate)) // Guard Clause لمنع البحث بقيمة فارغة
            {
                MessageBox.Show("Please enter a Plate Number.", "Input Required", MessageBoxButtons.OK, MessageBoxIcon.Warning); // تنبيه لإدخال رقم اللوحة
                return; // خروج مبكر
            }

            _selectedVehicle = _FindVehicleByPlate(plate); // البحث عن المركبة وتخزينها
            if (_selectedVehicle == null) // تصفير الحقول وإعادة الشروط لحالة الانتظار إذا لم تُوجد المركبة
            {
                lblVehicleInfoVal.Text = "Not Found"; // إظهار عدم العثور على المركبة
                lblCurrentOwnerVal.Text = "---"; // تصفير المالك الحالي
                lblRequiredClassVal.Text = "---"; // تصفير الفئة المطلوبة
                lblForensicNoticeVal.Text = "---"; // تصفير التدقيق الجنائي
                lblForensicNoticeVal.ForeColor = _clrDarkCharcoal; // إعادة اللون للحيادي
                MessageBox.Show("No vehicle found with this Plate Number.", "Not Found", MessageBoxButtons.OK, MessageBoxIcon.Error); // رسالة خطأ للمستخدم
                _EvaluateRulesPreview(); // إعادة تقييم الشروط فوراً لتعود لحالة [PENDING]
                return; // خروج مبكر
            }

            lblVehicleInfoVal.Text = $"{_selectedVehicle.PlateNumber} - {_selectedVehicle.Make} {_selectedVehicle.Model} ({_selectedVehicle.ManufactureYear})"; // عرض ملخص المركبة
            clsPerson owner = _selectedVehicle.OwnerInfo; // جلب بيانات المالك الحالي المرتبطة بالمركبة
            lblCurrentOwnerVal.Text = owner != null ? $"{owner.FirstName} {owner.LastName} ({owner.NationalNo})" : $"Person ID: {_selectedVehicle.CurrentOwnerPersonID}"; // بديل احتياطي لمنع NullReferenceException

            clsLicenseClass lc = clsLicenseClass.Find(_selectedVehicle.RequiredLicenseClassID); // جلب اسم فئة الرخصة المطلوبة لقيادة هذه المركبة
            lblRequiredClassVal.Text = lc != null ? lc.ClassName : $"Class ID: {_selectedVehicle.RequiredLicenseClassID}"; // عرض اسم الفئة أو رقمها احتياطياً

            int accidentsCount = clsVehicleAccident.GetAccidentsCount(_selectedVehicle.VehicleID); // جلب إجمالي الحوادث المسجّلة
            int lastMileage = clsTechnicalInspection.GetLastRecordedMileage(_selectedVehicle.VehicleID); // جلب آخر/أعلى قراءة عداد من الفحوص الفنية
            bool isTampered = clsTechnicalInspection.IsOdometerTampered(_selectedVehicle.VehicleID); // فحص تاريخي لأي تلاعب سابق بالعداد

            lblForensicNoticeVal.Text = isTampered // تحذير فوري للموظف قبل إتمام نقل الملكية (معلوماتي ولا يحجب النقل بذاته)
                ? $"Odometer: TAMPERED! ({lastMileage:N0} KM) | Accidents: {accidentsCount}" // :N0 لعرض الرقم بفواصل آلاف بدون كسور
                : $"Odometer: CLEAN ({lastMileage:N0} KM) | Accidents: {accidentsCount}"; // عرض أن العداد سليم مع عدد الحوادث
            lblForensicNoticeVal.ForeColor = isTampered ? Color.FromArgb(185, 28, 28) : Color.FromArgb(22, 101, 52); // أحمر للتلاعب وأخضر للسليم

            _LoadVehicleHistory(_selectedVehicle.VehicleID); // تصفية الجدول السفلي ليعرض سجل هذه المركبة فقط
            _EvaluateRulesPreview(); // تحديث فحص الشروط الخمسة بعد اختيار المركبة
        }

        private void BtnFindBuyer_Click(object sender, EventArgs e) // حدث البحث عن المشتري الجديد
        {
            string query = txtBuyerSearch.Text.Trim(); // قراءة وقص نص البحث
            if (string.IsNullOrEmpty(query)) // منع البحث بقيمة فارغة
            {
                MessageBox.Show("Please enter Buyer National No or Person ID.", "Input Required", MessageBoxButtons.OK, MessageBoxIcon.Warning); // تنبيه للمستخدم
                return; // خروج مبكر
            }

            clsPerson p = clsPerson.Find(query); // البحث أولاً بالرقم الوطني
            if (p == null && int.TryParse(query, out int id)) // إذا لم يُوجد وكان الإدخال رقماً صحيحاً، نحاول البحث بـ PersonID بأمان
                p = clsPerson.Find(id); // استدعاء نسخة Find التي تستقبل الرقم المعرّف (Overloading)

            if (p == null) // في حال عدم العثور على المشتري
            {
                _buyerPerson = null; // تفريغ المرجع حتى لا يُستخدم مشترٍ قديم في النقل
                lblBuyerNameVal.Text = "Not Found"; // إظهار عدم العثور
                lblBuyerNationalNoVal.Text = "---"; // تصفير الرقم الوطني
                MessageBox.Show("No person found matching this identifier.", "Buyer Not Found", MessageBoxButtons.OK, MessageBoxIcon.Error); // رسالة خطأ للمستخدم
                _EvaluateRulesPreview(); // تحديث الشروط المرتبطة بالمشتري لتعود [PENDING]
                return; // خروج مبكر
            }

            _buyerPerson = p; // حفظ كائن المشتري في حقل الكلاس
            lblBuyerNameVal.Text = $"{p.FirstName} {p.SecondName} {p.LastName}".Trim(); // Trim لإزالة أي فراغ زائد في الأطراف
            lblBuyerNationalNoVal.Text = p.NationalNo; // عرض الرقم الوطني للمشتري
            _EvaluateRulesPreview(); // تحديث الشرطين 1 و5 المرتبطين بالمشتري
        }

        private void _SetRuleDisplay(Label lbl, bool? passed, string text) // bool? تقبل 3 حالات: null انتظار، true مقبول، false مرفوض
        {
            if (passed == null) // حالة عدم اكتمال المدخلات بعد
            {
                lbl.Text = $"[PENDING]  {text}"; // عرض حالة الانتظار
                lbl.ForeColor = Color.DimGray; // لون رمادي حيادي
            }
            else if (passed.Value) // استخراج القيمة المنطقية بعد التأكد أنها ليست null
            {
                lbl.Text = $"[PASS]     {text}"; // عرض نجاح الشرط
                lbl.ForeColor = Color.FromArgb(22, 101, 52); // أخضر داكن
            }
            else // حالة فشل الشرط القانوني
            {
                lbl.Text = $"[FAIL]     {text}"; // عرض فشل الشرط
                lbl.ForeColor = Color.FromArgb(185, 28, 28); // أحمر داكن
            }
        }

        private List<string> _EvaluateRulesPreview() // تقييم الشروط الخمسة وتلوينها وإرجاع قائمة بأسباب الفشل إن وُجدت
        {
            List<string> failedReasons = new List<string>(); // تجميع جميع الشروط الفاشلة لعرضها دفعة واحدة برسالة واحدة

            // Rule 1: Different Owner
            if (_selectedVehicle == null || _buyerPerson == null) // يتطلب توفر المركبة والمشتري معاً لإجراء المقارنة (تم تصحيح ||)
            {
                _SetRuleDisplay(lblRule1Status, null, "Rule 1: Buyer must be different from Current Owner"); // إبقاء الشرط 1 بانتظار اكتمال الطرفين
            }
            else // عند توفر المركبة والمشتري معاً
            {
                bool r1 = (_selectedVehicle.CurrentOwnerPersonID != _buyerPerson.PersonID); // منع نقل الملكية لنفس المالك الحالي
                _SetRuleDisplay(lblRule1Status, r1, "Rule 1: Buyer must be different from Current Owner"); // تحديث مظهر الشرط 1
                if (!r1) failedReasons.Add("- Rule 1 Failed: The selected buyer is already the current owner of this vehicle."); // تسجيل سبب الفشل إن وُجد
            }

            // Rule 2: Active and Not Detained
            if (_selectedVehicle == null) // عند عدم اختيار مركبة بعد
            {
                _SetRuleDisplay(lblRule2Status, null, "Rule 2: Vehicle must be active and NOT detained"); // إبقاء الشرط 2 بانتظار المركبة
            }
            else // عند توفر المركبة
            {
                bool r2 = _selectedVehicle.IsActive && !clsDetainedVehicle.IsVehicleDetained(_selectedVehicle.VehicleID); // يجب أن تكون المركبة غير مشطوبة وغير محجوزة
                _SetRuleDisplay(lblRule2Status, r2, "Rule 2: Vehicle must be active and NOT detained"); // تحديث مظهر الشرط 2
                if (!r2) failedReasons.Add("- Rule 2 Failed: Vehicle is either inactive (scrapped) or currently detained."); // تسجيل سبب الفشل إن وُجد
            }

            // Rule 3: Zero Unpaid Violations
            if (_selectedVehicle == null) // عند عدم اختيار مركبة بعد
            {
                _SetRuleDisplay(lblRule3Status, null, "Rule 3: Vehicle must have ZERO unpaid traffic violations"); // إبقاء الشرط 3 بانتظار المركبة
            }
            else // عند توفر المركبة
            {
                bool r3 = !clsTrafficViolation.HasUnpaidViolations(_selectedVehicle.VehicleID); // يُشترط تسديد كافة المخالفات قبل نقل الملكية
                _SetRuleDisplay(lblRule3Status, r3, "Rule 3: Vehicle must have ZERO unpaid traffic violations"); // تحديث مظهر الشرط 3
                if (!r3) failedReasons.Add("- Rule 3 Failed: Vehicle has unpaid traffic violations that must be settled first."); // تسجيل سبب الفشل إن وُجد
            }

            // Rule 4: Valid Technical Inspection
            if (_selectedVehicle == null) // عند عدم اختيار مركبة بعد
            {
                _SetRuleDisplay(lblRule4Status, null, "Rule 4: Vehicle must hold a valid Technical Inspection"); // إبقاء الشرط 4 بانتظار المركبة
            }
            else // عند توفر المركبة
            {
                bool r4 = clsTechnicalInspection.HasValidTechnicalInspection(_selectedVehicle.VehicleID); // التحقق من وجود فحص فني ناجح وساري الصلاحية
                _SetRuleDisplay(lblRule4Status, r4, "Rule 4: Vehicle must hold a valid Technical Inspection"); // تحديث مظهر الشرط 4
                if (!r4) failedReasons.Add("- Rule 4 Failed: Vehicle does not have a valid, unexpired technical inspection."); // تسجيل سبب الفشل إن وُجد
            }

            // Rule 5: Buyer holds active License of Required Class
            if (_selectedVehicle == null || _buyerPerson == null) // يتطلب وجود المركبة (لمعرفة الفئة المطلوبة) والمشتري معاً (تم تصحيح ||)
            {
                _SetRuleDisplay(lblRule5Status, null, "Rule 5: Buyer must hold an active License of Required Class"); // إبقاء الشرط 5 بانتظار الطرفين
            }
            else // عند توفر المركبة والمشتري معاً
            {
                int activeLicenseID = clsLicense.GetActiveLicenseIDByPersonID(_buyerPerson.PersonID, _selectedVehicle.RequiredLicenseClassID); // ترجع معرّف الرخصة الفعّالة أو -1 إذا لا توجد
                bool r5 = (activeLicenseID != -1); // ينجح الشرط فقط إذا كان المشتري يملك رخصة فعالة مطابقة لفئة المركبة
                _SetRuleDisplay(lblRule5Status, r5, "Rule 5: Buyer must hold an active License of Required Class"); // تحديث مظهر الشرط 5
                if (!r5) failedReasons.Add("- Rule 5 Failed: Buyer does not hold an active driving license matching the vehicle's required class."); // تسجيل سبب الفشل إن وُجد
            }

            return failedReasons; // إرجاع القائمة فارغة يعني أن جميع الشروط مستوفاة
        }

        private void BtnTransfer_Click(object sender, EventArgs e) // حدث الضغط على زر تأكيد نقل الملكية
        {
            if (_selectedVehicle == null || _buyerPerson == null) // التأكد من اختيار الطرفين قبل محاولة النقل
            {
                MessageBox.Show("Please select both a Vehicle and a Buyer before transferring ownership.", "Missing Information", MessageBoxButtons.OK, MessageBoxIcon.Warning); // تنبيه لاختيار المركبة والمشتري
                return; // إيقاف العملية
            }

            List<string> failedReasons = _EvaluateRulesPreview(); // إعادة فحص الشروط الخمسة لحظة الضغط لضمان عدم تغير أي حالة
            if (failedReasons.Count > 0) // منع تنفيذ العملية بحال فشل أي شرط قانوني واحد أو أكثر
            {
                MessageBox.Show( // عرض رسالة تضم جميع الأسباب المانعة للنقل دفعة واحدة
                    "Ownership Transfer Blocked due to the following legal rules:\n\n" + string.Join(Environment.NewLine, failedReasons), // دمج الأسباب بأسطر منفصلة داخل رسالة واحدة
                    "Legal Validation Failed", // عنوان نافذة الرفض
                    MessageBoxButtons.OK, // زر موافق فقط
                    MessageBoxIcon.Error); // أيقونة خطأ حمراء
                return; // منع تنفيذ النقل
            }

            int userID = clsGlobal.CurrentUser != null ? clsGlobal.CurrentUser.UserID : 1; // رقم الموظف المنفّذ للتدقيق مع قيمة افتراضية بحال غياب جلسة مستخدم
            if (clsVehicleOwnership.TransferOwnership( // تفويض التنفيذ الفعلي لطبقة البزنس لتحديث المالك وتوثيق السجل
                _selectedVehicle.VehicleID, // معرّف المركبة
                _buyerPerson.PersonID, // معرّف المشتري الجديد
                numSalePrice.Value, // قيمة البيع من نوع decimal
                txtNotes.Text.Trim(), // ملاحظات النقل بعد قص المسافات
                userID, // معرّف الموظف المنفّذ
                out _)) // Discard (_) لتجاهل معامل الإخراج لعدم الحاجة لاستخدامه هنا
            {
                MessageBox.Show("Vehicle ownership transferred and ownership history updated successfully!", "Transfer Completed", MessageBoxButtons.OK, MessageBoxIcon.Information); // رسالة نجاح نقل الملكية
                _selectedVehicle = clsVehicle.Find(_selectedVehicle.VehicleID); // إعادة جلب المركبة من القاعدة لتحديث بيانات المالك الحالي في الذاكرة
                lblCurrentOwnerVal.Text = $"{_buyerPerson.FirstName} {_buyerPerson.LastName} ({_buyerPerson.NationalNo})"; // تحديث اسم المالك الجديد على الشاشة فوراً
                _LoadVehicleHistory(_selectedVehicle.VehicleID); // تحديث الجدول ليظهر القيد الجديد
                _EvaluateRulesPreview(); // إعادة الفحص (الشرط 1 سيصير FAIL لأن المشتري أصبح هو المالك الحالي)
            }
            else // في حال رفض النقل من طبقة البزنس أو قاعدة البيانات
            {
                MessageBox.Show("Ownership transfer could not be completed. Please verify all legal requirements.", "Transfer Rejected", MessageBoxButtons.OK, MessageBoxIcon.Error); // رسالة فشل النقل
            }
        }

        private void _LoadAllHistory() // تجميع سجلات نقل الملكية لجميع المركبات في جدول واحد
        {
            DataTable dtAll = null; // سيُنشأ مخطط الأعمدة عند أول مركبة لها جدول سجل
            DataTable dtVehicles = clsVehicle.GetAllVehicles(); // جلب قائمة جميع المركبات
            foreach (DataRow vRow in dtVehicles.Rows) // المرور على كل مركبة مسجّلة
            {
                int vid = Convert.ToInt32(vRow["VehicleID"]); // استخراج معرّف المركبة
                DataTable dtVehHist = clsVehicleOwnership.GetOwnershipHistory(vid); // جلب تاريخ ملكية المركبة الحالية
                if (dtAll == null) // فقط عند أول مركبة
                    dtAll = dtVehHist.Clone(); // Clone تنسخ بنية الأعمدة فقط دون البيانات لتطابق الأعمدة تماماً
                foreach (DataRow hRow in dtVehHist.Rows) // المرور على سجلات ملكية هذه المركبة
                    dtAll.ImportRow(hRow); // نسخ كل صف من سجل المركبة إلى الجدول الموحد
            }

            if (dtAll != null) // حماية بحال عدم وجود أي مركبات مسجلة بالنظام
            {
                dgvHistory.DataSource = dtAll; // ربط الجدول الموحّد بالـ DataGridView
                _FormatHistoryColumns(); // تطبيق عرض الأعمدة المخصص
            }
        }

        private void _LoadVehicleHistory(int vehicleID) // عرض سجل انتقال الملكية لمركبة محددة فقط
        {
            dgvHistory.DataSource = clsVehicleOwnership.GetOwnershipHistory(vehicleID); // جلب وربط سجل المركبة المطلوبة
            _FormatHistoryColumns(); // تطبيق عرض الأعمدة المخصص
        }

        private void _FormatHistoryColumns() // تخصيص عرض الأعمدة حسب طول محتواها
        {
            foreach (DataGridViewColumn col in dgvHistory.Columns) // المرور على جميع الأعمدة المولّدة
                col.Width = 155; // عرض افتراضي موحد لكل الأعمدة
            if (dgvHistory.Columns.Contains("OwnershipID")) dgvHistory.Columns["OwnershipID"].Width = 95; // تصغير عمود الرقم المعرّف
            if (dgvHistory.Columns.Contains("OwnerFullName")) dgvHistory.Columns["OwnerFullName"].Width = 220; // توسيع عمود اسم المالك
            if (dgvHistory.Columns.Contains("Notes")) dgvHistory.Columns["Notes"].Width = 240; // توسيع عمود الملاحظات
        }
    }
}