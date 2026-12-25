using DVLD_PresentationLayer.GlobalClasses; // استدعاء الكلاسات العامة مثل بيانات المستخدم الحالي
using System; // استدعاء الأنواع الأساسية مثل EventHandler و EventArgs
using System.Drawing; // استدعاء Color و Font و Pen و Point و Size للتصميم والرسم
using System.Windows.Forms; // استدعاء أدوات WinForms لبناء لوحة التحكم

namespace DVLD_PresentationLayer.Vehicles // نطاق الأسماء الخاص بشاشات إدارة المركبات
{
    public partial class frmVehiclesDashboard : Form // يمثّل لوحة التحكم الرئيسية لإدارة المركبات
    {
        private Panel pnlHeader; // الشريط العلوي (العنوان + اسم الموظف)
        private Panel pnlSidebar; // القائمة الجانبية للتنقل بين الأقسام
        private Panel pnlContent; // المساحة التي تُعرض داخلها الشاشات الفرعية
        private Button _activeButton; // يحفظ الزر المحدد حالياً لإرجاع لونه عند تبديل القسم

        private Button btnOverview; // زر شاشة النظرة العامة للقسم
        private Button btnVehiclesList; // زر شاشة قائمة المركبات
        private Button btnRegisterVehicle; // زر شاشة تسجيل مركبة جديدة
        private Button btnTransferOwnership; // زر شاشة نقل ملكية المركبة
        private Button btnInspections; // زر شاشة الفحوص الفنية الدورية
        private Button btnViolations; // زر شاشة المخالفات المرورية
        private Button btnDetainRelease; // زر شاشة الحجز وفك الحجز
        private Button btnAccidents; // زر شاشة سجل حوادث المركبات
        private Button btnFullHistory; // زر شاشة السجل التاريخي الكامل

        private readonly Color _clrDarkCharcoal = Color.FromArgb(28, 34, 42); // readonly لأن FromArgb تُحسب وقت التشغيل
        private readonly Color _clrSidebarHover = Color.FromArgb(42, 50, 62); // لون خلفية زر القائمة الجانبية عند مرور الماوس
        private readonly Color _clrWarmGold = Color.FromArgb(212, 163, 89); // اللون الذهبي الأساسي للهوية البصرية
        private readonly Color _clrIvoryBg = Color.FromArgb(247, 246, 242); // لون الخلفية العاجي الفاتح للوحة التحكم

        public frmVehiclesDashboard() // باني الشاشة (Constructor)
        {
            InitializeComponent(); // تهيئة الفورم الأساسية المولّدة تلقائياً بملف Designer.cs
            _BuildDashboardLayout(); // بناء عناصر الواجهة برمجياً
            _NavigateTo("Overview"); // فتح شاشة النظرة العامة افتراضياً عند التشغيل
        }

        private void _BuildDashboardLayout() // دالة بناء الهيكل الكامل للوحة التحكم (هيدر + قائمة جانبية + محتوى)
        {
            this.Text = "IIDVLMS - Vehicle Management Department"; // عنوان نافذة إدارة المركبات
            this.Size = new Size(1260, 730); // الحجم الافتراضي للنافذة عند الفتح
            this.MinimumSize = new Size(1060, 630); // يمنع تصغير النافذة بشكل يخرّب تنسيق العناصر
            this.StartPosition = FormStartPosition.CenterScreen; // فتح النافذة في منتصف الشاشة
            this.BackColor = _clrIvoryBg; // تطبيق لون الخلفية العاجي العام

            // 1. Top Header Bar
            pnlHeader = new Panel // إنشاء حاوية الشريط العلوي
            {
                Dock = DockStyle.Top, // إلصاق الشريط بأعلى النافذة بعرض كامل
                Height = 50, // ارتفاع الشريط العلوي بالبكسل
                BackColor = Color.White // خلفية بيضاء للشريط العلوي
            };
            pnlHeader.Paint += (s, e) => // رسم خط ذهبي فاصل أسفل الشريط العلوي
            {
                using (Pen goldLine = new Pen(_clrWarmGold, 2)) // using تحرر القلم تلقائياً بعد الرسم
                    e.Graphics.DrawLine(goldLine, 0, pnlHeader.Height - 2, pnlHeader.Width, pnlHeader.Height - 2); // إحداثيات بداية ونهاية الخط بعرض الشريط
            };

            Label lblSystemTitle = new Label // عنوان النظام والقسم داخل الشريط العلوي
            {
                Text = "IIDVLMS  |  Vehicle Management Department", // نص العنوان
                Font = new Font("Segoe UI", 11.5F, FontStyle.Bold), // خط عريض واضح للعنوان
                ForeColor = _clrDarkCharcoal, // لون داكن فوق الخلفية البيضاء
                Location = new Point(16, 14), // موضع العنوان يسار الشريط
                AutoSize = true // ضبط حجم النص تلقائياً حتى لا يُقص
            };
            pnlHeader.Controls.Add(lblSystemTitle); // إضافة العنوان إلى الشريط العلوي

            string userName = clsGlobal.CurrentUser != null ? clsGlobal.CurrentUser.UserName : "Officer"; // جلب اسم المستخدم الحالي مع قيمة احتياطية لتجنب Null
            Label lblCurrentUser = new Label // تسمية تعرض اسم الموظف الحالي يمين الشريط
            {
                Text = $"Officer: {userName}", // نص منسق يدمج اسم المتغير مباشرة
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold), // خط عريض لإبراز اسم الموظف
                ForeColor = Color.FromArgb(166, 120, 46), // لون ذهبي داكن لوضوح النص فوق الأبيض
                Location = new Point(1100, 15), // موضع التسمية يمين الشريط
                Anchor = AnchorStyles.Top | AnchorStyles.Right, // تثبيت موقعه أعلى اليمين عند تكبير أو تصغير النافذة
                AutoSize = true // تمدد تلقائي حسب طول اسم الموظف
            };
            pnlHeader.Controls.Add(lblCurrentUser); // إضافة تسمية الموظف إلى الشريط العلوي

            // 2. Left Navigation Sidebar
            pnlSidebar = new Panel // إنشاء حاوية القائمة الجانبية
            {
                Dock = DockStyle.Left, // إلصاق القائمة بيسار النافذة
                Width = 225, // عرض ثابت للقائمة الجانبية بالبكسل
                BackColor = _clrDarkCharcoal // خلفية داكنة للقائمة الجانبية
            };
            pnlSidebar.Paint += (s, e) => // رسم حد ذهبي عمودي يفصل القائمة عن المحتوى
            {
                using (Pen border = new Pen(_clrWarmGold, 2)) // قلم ذهبي بسماكة 2 بكسل يُحرر تلقائياً
                    e.Graphics.DrawLine(border, pnlSidebar.Width - 1, 0, pnlSidebar.Width - 1, pnlSidebar.Height); // خط عمودي بأقصى يمين القائمة
            };

            Button btnClose = _CreateSidebarButton("Close Portal", (s, e) => this.Close()); // إغلاق البوابة والعودة للشاشة السابقة (وليس خروج من التطبيق)
            btnClose.Dock = DockStyle.Bottom; // تثبيت زر الإغلاق بأسفل القائمة
            btnClose.BackColor = Color.FromArgb(20, 25, 31); // درجة أغمق قليلاً لتمييز زر الإغلاق

            btnFullHistory = _CreateSidebarButton("Vehicle Full History", (s, e) => _NavigateTo("FullHistory")); // ترتيب التعريف معكوس لأن Dock=Top يكدّس من الأسفل للأعلى
            btnAccidents = _CreateSidebarButton("Vehicle Accidents", (s, e) => _NavigateTo("Accidents")); // زر الانتقال لشاشة حوادث المركبات
            btnDetainRelease = _CreateSidebarButton("Detain & Release", (s, e) => _NavigateTo("DetainRelease")); // زر الانتقال لشاشة الحجز وفك الحجز
            btnViolations = _CreateSidebarButton("Traffic Violations", (s, e) => _NavigateTo("Violations")); // زر الانتقال لشاشة المخالفات المرورية
            btnInspections = _CreateSidebarButton("Technical Inspections", (s, e) => _NavigateTo("Inspections")); // زر الانتقال لشاشة الفحوص الفنية
            btnTransferOwnership = _CreateSidebarButton("Transfer Ownership", (s, e) => _NavigateTo("TransferOwnership")); // زر الانتقال لشاشة نقل الملكية
            btnRegisterVehicle = _CreateSidebarButton("Register Vehicle", (s, e) => _NavigateTo("RegisterVehicle")); // زر الانتقال لشاشة تسجيل مركبة جديدة
            btnVehiclesList = _CreateSidebarButton("Vehicles List", (s, e) => _NavigateTo("VehiclesList")); // زر الانتقال لشاشة قائمة المركبات
            btnOverview = _CreateSidebarButton("Department Overview", (s, e) => _NavigateTo("Overview")); // زر الانتقال لشاشة النظرة العامة

            pnlSidebar.Controls.Add(btnFullHistory); // أول زر Top مضاف يظهر أخيراً في الأسفل (فوق زر الإغلاق)
            pnlSidebar.Controls.Add(btnAccidents); // إضافة زر الحوادث فوق زر السجل الكامل
            pnlSidebar.Controls.Add(btnDetainRelease); // إضافة زر الحجز وفك الحجز
            pnlSidebar.Controls.Add(btnViolations); // إضافة زر المخالفات المرورية
            pnlSidebar.Controls.Add(btnInspections); // إضافة زر الفحوص الفنية
            pnlSidebar.Controls.Add(btnTransferOwnership); // إضافة زر نقل الملكية
            pnlSidebar.Controls.Add(btnRegisterVehicle); // إضافة زر تسجيل مركبة
            pnlSidebar.Controls.Add(btnVehiclesList); // إضافة زر قائمة المركبات
            pnlSidebar.Controls.Add(btnOverview); // آخر زر Top مضاف يظهر بأعلى القائمة
            pnlSidebar.Controls.Add(btnClose); // إضافة زر الإغلاق المثبّت بالأسفل عبر Dock=Bottom

            // 3. Right Content Panel
            pnlContent = new Panel // إنشاء اللوحة الحاضنة للشاشات الفرعية
            {
                Dock = DockStyle.Fill, // يشغل كامل المساحة المتبقية بعد Header وSidebar
                BackColor = _clrIvoryBg, // خلفية عاجية متناسقة مع الفورم
                Padding = new Padding(0) // بدون هوامش داخلية لتترك المساحة للشاشات الفرعية
            };

            this.Controls.Add(pnlContent); // يُضاف أولاً ليملأ الفراغ المتبقي فقط دون أن يغطي غيره
            this.Controls.Add(pnlSidebar); // ترتيب تطبيق Dock يتم بالعكس (من آخر عنصر مضاف إلى الأول)
            this.Controls.Add(pnlHeader); // يحجز الشريط العلوي مكانه أولاً بعرض النافذة الكامل
        }

        private Button _CreateSidebarButton(string text, EventHandler onClick) // دالة مساعدة (Factory) لبناء أزرار القائمة بتصميم موحد دون تكرار الكود
        {
            Button btn = new Button // إنشاء كائن زر جديد
            {
                Text = text, // تعيين النص الظاهر على الزر
                Dock = DockStyle.Top, // تكديس الزر بعرض القائمة الجانبية
                Height = 46, // ارتفاع مريح للضغط على كل زر
                FlatStyle = FlatStyle.Flat, // نمط مسطح بدون إطار ويندوز ثلاثي الأبعاد
                TextAlign = ContentAlignment.MiddleLeft, // محاذاة النص إلى اليسار وفي منتصف الارتفاع
                Padding = new Padding(16, 0, 0, 0), // هامش داخلي يسار النص
                Font = new Font("Segoe UI", 9.8F, FontStyle.Regular), // خط عادي للحالة غير المحددة
                ForeColor = Color.FromArgb(230, 228, 222), // لون نص فاتح واضح فوق الخلفية الداكنة
                BackColor = _clrDarkCharcoal, // خلفية داكنة مطابقة للقائمة الجانبية
                Cursor = Cursors.Hand // تغيير مؤشر الماوس إلى يد عند التمرير
            };
            btn.FlatAppearance.BorderSize = 0; // إخفاء الحدود الافتراضية للزر
            btn.FlatAppearance.MouseOverBackColor = _clrSidebarHover; // لون خلفية الزر عند مرور الماوس
            btn.Click += onClick; // ربط حدث الضغط بالدالة المُمرّرة
            return btn; // إرجاع الزر الجاهز
        }

        private void _HighlightActiveButton(Button selectedBtn) // تمييز زر القسم النشط وإعادة الزر السابق لشكله العادي
        {
            if (_activeButton != null) // إعادة تنسيق الزر السابق إن وُجد
            {
                _activeButton.BackColor = _clrDarkCharcoal; // إرجاع الخلفية للداكن
                _activeButton.ForeColor = Color.FromArgb(230, 228, 222); // إرجاع النص للون الفاتح
                _activeButton.Font = new Font("Segoe UI", 9.8F, FontStyle.Regular); // إرجاع الخط للحالة العادية
                _activeButton.FlatAppearance.MouseOverBackColor = _clrSidebarHover; // إعادة تلوين التمرير الافتراضي
            }

            _activeButton = selectedBtn; // تحديث المرجع للزر الجديد
            if (_activeButton != null) // إبراز الزر الحالي باللون الذهبي والخط العريض
            {
                _activeButton.BackColor = _clrWarmGold; // تمييز خلفية الزر النشط بالذهبي
                _activeButton.ForeColor = Color.FromArgb(20, 25, 31); // نص داكن لوضوح التباين فوق الذهبي
                _activeButton.Font = new Font("Segoe UI", 10F, FontStyle.Bold); // خط عريض أكبر قليلاً للزر النشط
                _activeButton.FlatAppearance.MouseOverBackColor = _clrWarmGold; // منع تغيّر لونه عند مرور الماوس وهو نشط
            }
        }

        private void _OpenChildForm(Form childForm) // تضمين فورم فرعي داخل لوحة المحتوى كعنصر واجهة
        {
            pnlContent.Controls.Clear(); // إزالة الفورم المعروض سابقاً من اللوحة
            childForm.TopLevel = false; // ضرورية ليسمح WinForms بإضافة Form داخل Panel
            childForm.FormBorderStyle = FormBorderStyle.None; // إزالة شريط عنوان وحدود الفورم الفرعي
            childForm.Dock = DockStyle.Fill; // جعل الفورم يملأ كامل مساحة المحتوى
            pnlContent.Controls.Add(childForm); // إضافة الفورم إلى اللوحة
            childForm.Show(); // إظهاره (نستخدم Show وليس ShowDialog لأنه مدمج داخل اللوحة)
        }

        private void _NavigateTo(string route, int parameterID = -1) // موجه تنقل مركزي؛ parameterID اختياري ويُمرَّر فقط بحالة التعديل
        {
            switch (route) // اختيار الشاشة المراد فتحها حسب اسم المسار
            {
                case "Overview": // مسار شاشة النظرة العامة
                    _HighlightActiveButton(btnOverview); // تمييز زر النظرة العامة
                    _OpenChildForm(new frmVehiclesOverview()); // فتح شاشة النظرة العامة داخل اللوحة
                    break; // الخروج من switch

                case "VehiclesList": // مسار شاشة قائمة المركبات
                    _HighlightActiveButton(btnVehiclesList); // تمييز زر قائمة المركبات
                    _OpenChildForm(new frmListVehicles( // تمرير دوال Callback لتفتح القائمة الإضافة أو التعديل داخل نفس اللوحة
                        () => _NavigateTo("RegisterVehicle"), // Callback عند الضغط على إضافة مركبة جديدة
                        vehicleID => _NavigateTo("EditVehicle", vehicleID))); // Callback عند التعديل مع تمرير معرّف المركبة
                    break; // الخروج من switch

                case "RegisterVehicle": // مسار شاشة تسجيل مركبة جديدة
                    _HighlightActiveButton(btnRegisterVehicle); // تمييز زر تسجيل مركبة
                    _OpenChildForm(new frmAddUpdateVehicle(() => _NavigateTo("VehiclesList"))); // Callback للرجوع التلقائي للقائمة بعد الحفظ أو الإلغاء
                    break; // الخروج من switch

                case "EditVehicle": // مسار شاشة تعديل بيانات مركبة موجودة
                    _HighlightActiveButton(btnVehiclesList); // يبقي زر القائمة مميزاً لعدم وجود زر مستقل للتعديل
                    _OpenChildForm(new frmAddUpdateVehicle(parameterID, () => _NavigateTo("VehiclesList"))); // فتح نفس الفورم بوضع التعديل عبر تمرير parameterID
                    break; // الخروج من switch

                case "TransferOwnership": // مسار شاشة نقل ملكية المركبة
                    _HighlightActiveButton(btnTransferOwnership); // تمييز زر نقل الملكية
                    _OpenChildForm(new frmTransferVehicleOwnership()); // فتح شاشة نقل الملكية
                    break; // الخروج من switch

                case "Inspections": // مسار شاشة الفحوص الفنية
                    _HighlightActiveButton(btnInspections); // تمييز زر الفحوص الفنية
                    _OpenChildForm(new frmManageInspections()); // فتح شاشة إدارة الفحوص الفنية
                    break; // الخروج من switch

                case "Violations": // مسار شاشة المخالفات المرورية
                    _HighlightActiveButton(btnViolations); // تمييز زر المخالفات
                    _OpenChildForm(new frmManageViolations()); // فتح شاشة إدارة المخالفات
                    break; // الخروج من switch

                case "DetainRelease": // مسار شاشة الحجز وفك الحجز
                    _HighlightActiveButton(btnDetainRelease); // تمييز زر الحجز وفك الحجز
                    _OpenChildForm(new frmManageDetainedVehicles()); // فتح شاشة إدارة الحجز وفك الحجز
                    break; // الخروج من switch

                case "Accidents": // مسار شاشة حوادث المركبات
                    _HighlightActiveButton(btnAccidents); // تمييز زر الحوادث
                    _OpenChildForm(new frmManageAccidents()); // فتح شاشة إدارة حوادث المركبات
                    break; // الخروج من switch

                case "FullHistory": // مسار شاشة السجل التاريخي الكامل
                    _HighlightActiveButton(btnFullHistory); // تمييز زر السجل الكامل
                    _OpenChildForm(new frmVehicleFullHistory()); // فتح شاشة السجل التاريخي والتدقيق الجنائي
                    break; // الخروج من switch
            }
        }
    }
}