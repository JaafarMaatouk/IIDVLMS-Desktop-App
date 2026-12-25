using DVLD_BussnessLayer;
using DVLD_PresentationLayer._Arabic_Forms_;
using DVLD_PresentationLayer.GlobalClasses;
using System;
using System.Drawing; // مكتبة الرسم والألوان والأحجام والخطوط 
using System.Drawing.Drawing2D; // مكتبة الرسم المتجهي ثنائي الأبعاد؛ احتجناها لـ SmoothingMode.AntiAlias لتنعيم حواف أيقونة العين
using System.Runtime.InteropServices;// مكتبة التواصل مع ملفات النظام الأصلية (Native DLLs)؛ احتجناها لأمر [DllImport("user32.dll")]
using System.Windows.Forms;

namespace DVLD_PresentationLayer.Login
{
    public partial class frmLogin : Form
    {
        // اللوحة اليسرى اللي رح تحمل صورة البانر 
        private Panel pnlBanner;
        private PictureBox pbBanner;
        // اللوحة اليمنى اللي رح تجمع كل عناصر نموذج تسجيل الدخول
        private Panel pnlRight;
        // زر الإغلاق المخصص (لأننا رح نخفي شريط عنوان Windows الافتراضي)
        private Button btnClose;

        // حاوية زري تبديل اللغة حتى يبينوا كعنصر واحد متناسق (EN | عربي)
        private Panel pnlLangSwitch;
        // زر اختيار اللغة الإنجليزية
        private Button btnLangEn;
        // زر اختيار اللغة العربية
        private Button btnLangAr;

        // نص العنوان الترحيبي الكبير
        private Label lblWelcome;
        // النص التوضيحي الفرعي تحت العنوان
        private Label lblSubtitle;
        // لوحة رفيعة بارتفاع 4 بكسل مستخدمة كخط فاصل زخرفي ملون
        private Panel pnlDivider;

        // عنوان حقل اسم المستخدم (USERNAME)
        private Label lblUserTitle;
        // حاوية مخصصة لحقل اسم المستخدم حتى نضيف أيقونة ونرسم إطار متغير عند التركيز (Focus)
        private Panel pnlUserBox;
        // مربع كتابة اسم المستخدم (مصرّح على مستوى الكلاس حتى تشوفه باقي الدوال مثل btnLogin_Click)
        private TextBox txtUserName;

        // عنوان حقل كلمة المرور (PASSWORD)
        private Label lblPassTitle;
        // حاوية مخصصة لحقل كلمة المرور بتجمع الأيقونة + مربع النص + زر العين بإطار واحد
        private Panel pnlPassBox;
        // مربع كتابة كلمة المرور
        private TextBox txtPassword;
        // زر أيقونة العين لإظهار وإخفاء كلمة المرور
        private Button btnToggleEye;
        // نص تحذير يظهر فقط إذا كان زر Caps Lock شغّال
        private Label lblCapsWarning;

        // مربع اختيار "تذكّر بياناتي على هذا الجهاز"
        private CheckBox chkRememberMe;
        // زر تسجيل الدخول الرئيسي
        private Button btnLogin;
        // تذييل الشاشة أسفل النموذج (الإصدار وعبارة الأمان)
        private Label lblFooter;

        private bool _isPasswordVisible = false; // إخفاء كلمة المرور
        private bool _isArabicSelected = false; // إختيار خيار الانكليزي

        // ألوان الهوية البصرية للنظام  
        // اللون الأساسي الكحلي الداكن
        private readonly Color _primaryNavy = Color.FromArgb(15, 28, 56);
        // اللون الثانوي السماوي للتأكيد والتفاعل (مثل Hover والـ Focus)
        private readonly Color _accentCyan = Color.FromArgb(0, 150, 199);
        // لون خلفية النموذج الفاتحة المريحة للعين
        private readonly Color _bgLight = Color.FromArgb(248, 250, 252);
        // لون الإطارات الافتراضي (رمادي فاتح)
        private readonly Color _borderNormal = Color.FromArgb(203, 213, 225);
        // لون النصوص الثانوية الهادئة (رمادي مزرق)
        private readonly Color _textMuted = Color.FromArgb(100, 116, 139);

        // استيراد دوال Windows الأصلية (P/Invoke) من مكتبة user32.dll لسحب النافذة بالماوس بلا شريط عنوان
        // Attribute بيخبر .NET إن الدالة التالية موجودة داخل مكتبة النظام user32.dll
        [DllImport("user32.dll")]
        // دالة خارجية (extern) إجبارية أن تكون static؛ بتحرر قبضة الماوس من العنصر المضغوط لتقدر النافذة تتحرك
        private static extern bool ReleaseCapture();
        // نفس السمة لاستيراد دالة إرسال رسائل Windows
        [DllImport("user32.dll")]
        // بترسل رسالة لويندوز: hWnd هو مقبض النافذة، Msg رقم الرسالة، وwParam/lParam معاملاتها الإضافية
        private static extern int SendMessage(IntPtr hWnd, int Msg, int wParam, int lParam);

        public frmLogin()
        {
            InitializeComponent();
            // استدعاء دالتنا اللي بتبني كامل تصميم الواجهة وأحداثها بالكود (Programmatic UI)
            _BuildModernUI();
        }

        private void _BuildModernUI()
        {
            // إيقاف إعادة حساب التخطيط والرسم مؤقتاً أثناء تركيب العناصر لمنع البطء والوميض (Flicker)
            this.SuspendLayout();

            // عنوان النافذة (بيظهر في شريط المهام وعند Alt+Tab)
            this.Text = "IIDVLMS - System Login";
            // تحديد أبعاد النافذة: العرض 960 بكسل والارتفاع 620 بكسل
            this.Size = new Size(960, 620);
            // جعل النافذة تفتح بمنتصف شاشة المستخدم تلقائياً
            this.StartPosition = FormStartPosition.CenterScreen;
            // إزالة إطار وشريط عنوان Windows الافتراضي للحصول على تصميم عصري نظيف
            this.FormBorderStyle = FormBorderStyle.None;
            // تعيين لون خلفية النافذة من المتغير الموحد _bgLight
            this.BackColor = _bgLight;
            // تفعيل الرسم المزدوج بالذاكرة لمنع الوميض عند رسم الواجهة أو تحريكها
            this.DoubleBuffered = true;
            // جعل الفورم تستقبل ضغطات الكيبورد أولاً قبل العنصر النشط (مشان تحذير Caps Lock يتحدث بأي مكان)
            this.KeyPreview = true;
            // ربط حدث تحميل النافذة بدالة frmLogin_Load لتعبئة بيانات Remember Me عند الفتح
            this.Load += frmLogin_Load;
            // ربط حدث ضغط أي مفتاح بتعبير Lambda بيحدث مؤشر Caps Lock فوراً
            this.KeyDown += (s, e) => _UpdateCapsLockIndicator();
            // ربط حدث تنشيط النافذة (مثلاً عند الرجوع إلها من Alt+Tab) لتحديث حالة Caps Lock
            this.Activated += (s, e) => _UpdateCapsLockIndicator();

            // إنشاء اللوحة اليسرى المخصصة لصورة البانر باستخدام Object Initializer
            pnlBanner = new Panel
            {
                // تثبيت موقعها بأعلى يسار النافذة (X=0, Y=0)
                Location = new Point(0, 0),
                // عرض 465 بكسل وكامل ارتفاع النافذة 620 بكسل
                Size = new Size(465, 620),
                // خلفية كحلية احتياطية بحال تأخر أو غاب تحميل الصورة
                BackColor = _primaryNavy
            };

            // إنشاء أداة الصورة اللي رح تعرض البانر داخل اللوحة اليسرى
            pbBanner = new PictureBox
            {
                // جعل الصورة تملأ كامل مساحة اللوحة pnlBanner
                Dock = DockStyle.Fill,
                // تمديد الصورة لتغطي كامل الأبعاد بدون فراغات
                SizeMode = PictureBoxSizeMode.StretchImage,
                // تحميل الصورة المدمجة داخل موارد المشروع (Resources)
                Image = Properties.Resources.IIDVLMS_LoginBannerA
            };
            // السماح بسحب وتحريك النافذة كاملة عند الضغط بالماوس فوق صورة البانر
            pbBanner.MouseDown += _DragForm_MouseDown;
            // إضافة أداة الصورة إلى داخل اللوحة اليسرى
            pnlBanner.Controls.Add(pbBanner);

            // إنشاء اللوحة اليمنى التي تحتوي على نموذج تسجيل الدخول
            pnlRight = new Panel
            {
                // تبدأ مباشرة بعد اللوحة اليسرى (X=465, Y=0)
                Location = new Point(465, 0),
                // باقي عرض النافذة (960 - 465 = 495) وكامل الارتفاع (620)
                Size = new Size(495, 620),
                // لون الخلفية الفاتح الموحّد
                BackColor = _bgLight
            };
            // السماح بسحب النافذة عند الضغط على أي مساحة فارغة داخل اللوحة اليمنى
            pnlRight.MouseDown += _DragForm_MouseDown;
            // الاشتراك بحدث الرسم Paint لرسم إطار رفيع مخصص حول اللوحة اليمنى
            pnlRight.Paint += (s, e) =>
            {
                // جملة using (مختلفة عن using فوق) تضمن التخلص التلقائي من القلم Dispose() لمنع تسريب موارد الذاكرة
                using (Pen p = new Pen(_borderNormal, 1))
                {
                    // رسم مستطيل بسمك 1 بكسل (ننقص 1 من العرض والارتفاع حتى ما يختفي الحد اليميني والسلفي برا اللوحة)
                    e.Graphics.DrawRectangle(p, 0, 0, pnlRight.Width - 1, pnlRight.Height - 1);
                }
            };

            // إنشاء حاوية زر تبديل اللغة العلوي (EN | عربي)
            pnlLangSwitch = new Panel
            {
                // موقع الحاوية أعلى اللوحة اليمنى بجانب زر الإغلاق
                Location = new Point(315, 12),
                // أبعاد الحاوية (عرض 118، ارتفاع 32)
                Size = new Size(118, 32),
                // خلفية بيضاء لإبرازها فوق الخلفية الفاتحة
                BackColor = Color.White
            };
            // رسم إطار رمادي رفيع حول حاوية تبديل اللغة
            pnlLangSwitch.Paint += (s, e) =>
            {
                // إنشاء قلم بلون الإطار العادي وتحريره تلقائياً بعد الرسم
                using (Pen p = new Pen(_borderNormal, 1))
                {
                    // رسم حدود المستطيل حول pnlLangSwitch
                    e.Graphics.DrawRectangle(p, 0, 0, pnlLangSwitch.Width - 1, pnlLangSwitch.Height - 1);
                }
            };

            // إنشاء زر اختيار اللغة الإنجليزية
            btnLangEn = new Button
            {
                // النص الظاهر على الزر
                Text = "EN",
                // خط الزر وحجمه ونمطه العريض (مبدئياً هو المختار)
                Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
                // حجم الزر داخل الحاوية
                Size = new Size(56, 28),
                // موقع الزر مع هامش داخلي 2 بكسل عن الحافة العليا واليسرى
                Location = new Point(2, 2),
                // نمط مسطح عصري بدون تأثير ثلاثي الأبعاد
                FlatStyle = FlatStyle.Flat,
                // تغيير شكل المؤشر ليد عند المرور فوق الزر
                Cursor = Cursors.Hand,
                // منعه من سرقة تركيز زر Tab أثناء التنقل بين حقول الدخول
                TabStop = false
            };
            // إزالة الحد الخارجي الافتراضي للزر المسطح
            btnLangEn.FlatAppearance.BorderSize = 0;
            // عند الضغط على EN: نضبط حالة اللغة للإنجليزي ونحدث مظهر الزرين
            btnLangEn.Click += (s, e) =>
            {
                // إلغاء اختيار العربية
                _isArabicSelected = false;
                // إعادة تلوين الزرين ليعكسا الاختيار الحالي
                _UpdateLanguageSwitchUI();
            };

            // إنشاء زر اختيار اللغة العربية
            btnLangAr = new Button
            {
                // النص الظاهر على الزر
                Text = "عربي",
                // خط الزر (مبدئياً غير مختار فوزنه Regular)
                Font = new Font("Segoe UI", 9F, FontStyle.Regular),
                // نفس حجم زر EN للتناسق
                Size = new Size(56, 28),
                // بجانب زر EN مع فاصل 2 بكسل بينهما (2 + 56 + 2 = 60)
                Location = new Point(60, 2),
                // نمط مسطح عصري
                FlatStyle = FlatStyle.Flat,
                // مؤشر يد عند التمرير
                Cursor = Cursors.Hand,
                // إخراجه من دورة زر Tab
                TabStop = false
            };
            // إزالة إطار الزر الافتراضي
            btnLangAr.FlatAppearance.BorderSize = 0;
            // عند الضغط على عربي: نضبط حالة اللغة للعربية ونحدث مظهر الزرين
            btnLangAr.Click += (s, e) =>
            {
                // تفعيل اختيار العربية
                _isArabicSelected = true;
                // إعادة تلوين الزرين ليعكسا الاختيار الحالي
                _UpdateLanguageSwitchUI();
            };

            // إضافة زر الإنجليزي داخل حاوية تبديل اللغة
            pnlLangSwitch.Controls.Add(btnLangEn);
            // إضافة زر العربي داخل حاوية تبديل اللغة
            pnlLangSwitch.Controls.Add(btnLangAr);
            // تطبيق الألوان الابتدائية للزرين فوراً حسب _isArabicSelected
            _UpdateLanguageSwitchUI();

            // إنشاء زر الإغلاق المخصص أعلى يمين النافذة
            btnClose = new Button
            {
                // رمز علامة الإغلاق X
                Text = "✕",
                // خط واضح وعريض بحجم 11
                Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                // لون النص الرمادي الهادئ بالوضع العادي
                ForeColor = _textMuted,
                // خلفية شفافة حتى يندمج مع خلفية اللوحة اليمنى
                BackColor = Color.Transparent,
                // نمط مسطح بدون بروز
                FlatStyle = FlatStyle.Flat,
                // حجم مناسب ومريح للنقر بالماوس
                Size = new Size(42, 36),
                // موقعه في الزاوية العلوية اليمنى للوحة اليمنى
                Location = new Point(445, 10),
                // مؤشر يد عند المرور فوقه
                Cursor = Cursors.Hand,
                // عدم التوقف عنده بزر Tab
                TabStop = false
            };
            // إزالة إطار زر الإغلاق
            btnClose.FlatAppearance.BorderSize = 0;
            // تغيير خلفيته للون الأحمر عند مرور الماوس (نفس أسلوب Windows)
            btnClose.FlatAppearance.MouseOverBackColor = Color.FromArgb(239, 68, 68);
            // عند دخول الماوس: تحويل لون إشارة ✕ للأبيض لتباين واضح فوق الأحمر
            btnClose.MouseEnter += (s, e) => btnClose.ForeColor = Color.White;
            // عند خروج الماوس: إرجاع لون إشارة ✕ للرمادي الهادئ
            btnClose.MouseLeave += (s, e) => btnClose.ForeColor = _textMuted;
            // ربط الضغط على الزر بدالة إغلاق التطبيق
            btnClose.Click += btnClose_Click;

            // إنشاء نص الترحيب الرئيسي
            lblWelcome = new Label
            {
                // النص الظاهر
                Text = "Welcome Back",
                // خط عريض وكبير بحجم 22
                Font = new Font("Segoe UI", 22F, FontStyle.Bold),
                // اللون الكحلي الأساسي
                ForeColor = _primaryNavy,
                // ضبط حجم العنصر تلقائياً على قد النص حتى لا ينقص
                AutoSize = true,
                // موقعه داخل اللوحة اليمنى
                Location = new Point(55, 65)
            };

            // إنشاء النص التوضيحي تحت العنوان
            lblSubtitle = new Label
            {
                // وصف مختصر لبوابة النظام
                Text = "Sign in to access the IIDVLMS control portal",
                // خط عادي أصغر حجماً (10)
                Font = new Font("Segoe UI", 10F, FontStyle.Regular),
                // لون رمادي هادئ لخلق تسلسل بصري واضح بعد العنوان
                ForeColor = _textMuted,
                // ضبط الحجم تلقائياً حسب النص
                AutoSize = true,
                // محاذاة بصرية تحت العنوان
                Location = new Point(57, 108)
            };

            // إنشاء الخط الفاصل الزخرفي السماوي تحت النص الترحيبي
            pnlDivider = new Panel
            {
                // موقعه تحت النص الفرعي
                Location = new Point(58, 142),
                // عرض 65 بكسل وسمك (ارتفاع) 4 بكسل فقط
                Size = new Size(65, 4),
                // اللون السماوي المميز للنظام
                BackColor = _accentCyan
            };

            // إنشاء عنوان حقل اسم المستخدم
            lblUserTitle = new Label
            {
                // نص العنوان بأحرف كبيرة
                Text = "USERNAME",
                // خط صغير وعريض للتنسيق العصري
                Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
                // اللون الكحلي الأساسي
                ForeColor = _primaryNavy,
                // حجم تلقائي
                AutoSize = true,
                // موقعه فوق صندوق اسم المستخدم مباشرة
                Location = new Point(58, 175)
            };

            // إنشاء الحاوية ذات الإطار المخصص المتغير باستخدام الدالة المساعدة _CreateInputContainer
            pnlUserBox = _CreateInputContainer(new Point(58, 198), new Size(380, 46));
            // إنشاء أيقونة الشخص بداخل حقل اسم المستخدم
            Label lblUserIcon = new Label
            {
                // إيموجي المستخدم
                Text = "👤",
                // خط خاص بالإيموجي ليعرض الرمز بوضوح
                Font = new Font("Segoe UI Emoji", 11F),
                // لون هادئ للأيقونة
                ForeColor = _textMuted,
                // عرض 36 وارتفاع 44 لتتوسط عمودياً داخل الحاوية
                Size = new Size(36, 44),
                // إلصاقها بيسار الحاوية
                Location = new Point(4, 0),
                // محاذاة الرمز تماماً بمنتصف الـ Label أفقياً وعمودياً
                TextAlign = ContentAlignment.MiddleCenter
            };

            // إنشاء مربع إدخال اسم المستخدم
            txtUserName = new TextBox
            {
                // إخفاء إطار الـ TextBox الافتراضي لأن الحاوية pnlUserBox هي التي سترسم الإطار
                BorderStyle = BorderStyle.None,
                // خط الكتابة واضح ومريح
                Font = new Font("Segoe UI", 11.5F),
                // لون النص الكحلي الداكن
                ForeColor = _primaryNavy,
                // خلفية بيضاء مطابقة للحاوية ليبدو كأنه عنصر واحد
                BackColor = Color.White,
                // موقعه يمين الأيقونة ومرتفع 11 بكسل ليكون بمنتصف الحاوية
                Location = new Point(42, 11),
                // عرض يملأ باقي مساحة الحاوية
                Size = new Size(325, 24)
            };
            // عند دخول التركيز (الضغط داخل الحقل): تلوين إطار الحاوية بالسماوي السميك
            txtUserName.Enter += (s, e) => _SetBoxFocus(pnlUserBox, true);
            // عند خروج التركيز من الحقل: إرجاع الإطار للرمادي الرفيع
            txtUserName.Leave += (s, e) => _SetBoxFocus(pnlUserBox, false);

            // إضافة أيقونة المستخدم إلى داخل الحاوية
            pnlUserBox.Controls.Add(lblUserIcon);
            // إضافة مربع اسم المستخدم إلى داخل الحاوية
            pnlUserBox.Controls.Add(txtUserName);

            // إنشاء عنوان حقل كلمة المرور
            lblPassTitle = new Label
            {
                // نص العنوان
                Text = "PASSWORD",
                // خط صغير عريض مطابق لعنوان اسم المستخدم
                Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
                // اللون الكحلي
                ForeColor = _primaryNavy,
                // حجم تلقائي
                AutoSize = true,
                // موقعه فوق صندوق كلمة المرور
                Location = new Point(58, 268)
            };

            // إنشاء الحاوية ذات الإطار المخصص لحقل كلمة المرور
            pnlPassBox = _CreateInputContainer(new Point(58, 291), new Size(380, 46));
            // إنشاء أيقونة القفل داخل حقل كلمة المرور
            Label lblPassIcon = new Label
            {
                // إيموجي القفل
                Text = "🔒",
                // خط الإيموجي
                Font = new Font("Segoe UI Emoji", 11F),
                // لون هادئ
                ForeColor = _textMuted,
                // أبعاد مطابقة لأيقونة المستخدم
                Size = new Size(36, 44),
                // موقعه يسار الحاوية
                Location = new Point(4, 0),
                // توسيط الإيموجي بالمنتصف
                TextAlign = ContentAlignment.MiddleCenter
            };

            // إنشاء مربع إدخال كلمة المرور
            txtPassword = new TextBox
            {
                // إخفاء الإطار الافتراضي ليظهر إطار الحاوية فقط
                BorderStyle = BorderStyle.None,
                // خط واضح مطابق لحقل اسم المستخدم
                Font = new Font("Segoe UI", 11.5F),
                // لون النص الكحلي
                ForeColor = _primaryNavy,
                // خلفية بيضاء مطابقة للحاوية
                BackColor = Color.White,
                // يبدأ بعد أيقونة القفل
                Location = new Point(42, 11),
                // أقصر من txtUserName (288 بدل 325) لترك مكان لزر العين على اليمين
                Size = new Size(288, 24),
                // إخفاء الحروف المكتوبة واستبدالها برمز النقطة السوداء
                PasswordChar = '●'
            };
            // عند دخول التركيز لحقل كلمة المرور: تفعيل إطار Focus وتحديث مؤشر Caps Lock
            txtPassword.Enter += (s, e) => { _SetBoxFocus(pnlPassBox, true); _UpdateCapsLockIndicator(); };
            // عند مغادرة الحقل: إرجاع الإطار للحالة العادية
            txtPassword.Leave += (s, e) => _SetBoxFocus(pnlPassBox, false);

            // إنشاء زر العين لإظهار/إخفاء كلمة المرور
            btnToggleEye = new Button
            {
                // حجم الزر المربع داخل الحاوية
                Size = new Size(38, 38),
                // موقعه بأقصى يمين الحاوية
                Location = new Point(336, 4),
                // نمط مسطح
                FlatStyle = FlatStyle.Flat,
                // خلفية بيضاء مندمجة مع الحاوية
                BackColor = Color.White,
                // مؤشر يد عند التمرير
                Cursor = Cursors.Hand,
                // عدم إيقاف التنقل بزر Tab عنده
                TabStop = false,
                // رسم أيقونة العين المغلقة مبدئياً بالكود عبر _DrawEyeIcon(false)
                Image = _DrawEyeIcon(false)
            };
            // إزالة إطار الزر
            btnToggleEye.FlatAppearance.BorderSize = 0;
            // تأثير خفيف رمادي فاتح عند تمرير الماوس
            btnToggleEye.FlatAppearance.MouseOverBackColor = Color.FromArgb(241, 245, 249);
            // عند الضغط على زر العين: عكس حالة الظهور وتحديث النص والأيقونة
            btnToggleEye.Click += (s, e) =>
            {
                // عكس القيمة المنطقية (true تصير false والعكس)
                _isPasswordVisible = !_isPasswordVisible;
                // معامل ثلاثي: '\0' (المحرف الصفري) بيعني إظهار النص الحقيقي، أو '●' لإخفائه
                txtPassword.PasswordChar = _isPasswordVisible ? '\0' : '●';
                // إعادة رسم أيقونة العين (مفتوحة أو مشطوبة) حسب الحالة الجديدة
                btnToggleEye.Image = _DrawEyeIcon(_isPasswordVisible);
                // إعادة تركيز المؤشر لحقل كلمة المرور ليقدر المستخدم يكمل كتابة فوراً
                txtPassword.Focus();
            };

            // إضافة أيقونة القفل للحاوية
            pnlPassBox.Controls.Add(lblPassIcon);
            // إضافة مربع كلمة المرور للحاوية
            pnlPassBox.Controls.Add(txtPassword);
            // إضافة زر العين للحاوية
            pnlPassBox.Controls.Add(btnToggleEye);

            // إنشاء نص تحذير تفعيل زر Caps Lock
            lblCapsWarning = new Label
            {
                // نص التحذير
                Text = "⚠️ Caps Lock is currently ON",
                // خط صغير وعريض للانتباه
                Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
                // لون برتقالي/عنبري تحذيري
                ForeColor = Color.FromArgb(217, 119, 6),
                // حجم تلقائي
                AutoSize = true,
                // يظهر تحت صندوق كلمة المرور مباشرة
                Location = new Point(58, 343),
                // مخفي مبدئياً إلى أن تفحصه دالة _UpdateCapsLockIndicator
                Visible = false
            };

            // إنشاء مربع اختيار "تذكرني"
            chkRememberMe = new CheckBox
            {
                // النص الظاهر بجانب المربع
                Text = "Remember my credentials on this device",
                // خط مناسب
                Font = new Font("Segoe UI", 9.5F),
                // لون رمادي هادئ
                ForeColor = _textMuted,
                // حجم تلقائي
                AutoSize = true,
                // موقعه تحت سطر تحذير Caps Lock
                Location = new Point(58, 372),
                // مؤشر يد عند التمرير
                Cursor = Cursors.Hand
            };

            // إنشاء زر تسجيل الدخول الرئيسي
            btnLogin = new Button
            {
                // نص الزر مع سهم
                Text = "SIGN IN  ➔",
                // خط عريض بحجم 11
                Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                // نص أبيض لتباين قوي فوق الكحلي
                ForeColor = Color.White,
                // خلفية كحلية أساسية
                BackColor = _primaryNavy,
                // نمط مسطح عصري
                FlatStyle = FlatStyle.Flat,
                // نفس عرض حقول الإدخال (380) ليتناغم معها عمودياً
                Size = new Size(380, 48),
                // موقعه تحت مربع "تذكرني"
                Location = new Point(58, 420),
                // مؤشر يد عند التمرير
                Cursor = Cursors.Hand
            };
            // إزالة إطار الزر
            btnLogin.FlatAppearance.BorderSize = 0;
            // عند مرور الماوس (Hover): يتحول لونه للسماوي
            btnLogin.MouseEnter += (s, e) => btnLogin.BackColor = _accentCyan;
            // عند مغادرة الماوس: يعود للكحلي الأساسي
            btnLogin.MouseLeave += (s, e) => btnLogin.BackColor = _primaryNavy;
            // ربط الضغط على الزر بدالة تنفيذ التحقق والدخول
            btnLogin.Click += btnLogin_Click;

            // إنشاء نص التذييل أسفل الشاشة (تأكد بالمناقشة إنك عارف تفاصيل التجزئة SHA-256 داخل طبقة البزنس/الداتا)
            lblFooter = new Label
            {
                // نص الإصدار والحماية
                Text = "IIDVLMS v2.0  •  SHA-256 Protected Authentication",
                // خط صغير
                Font = new Font("Segoe UI", 8.5F),
                // لون رمادي فاتح غير مشتت للنظر
                ForeColor = Color.FromArgb(148, 163, 184),
                // نفس عرض الحقول لتوسيطه بالضبط تحت الزر
                Size = new Size(380, 22),
                // موقعه بأسفل اللوحة اليمنى
                Location = new Point(58, 565),
                // توسيط النص أفقياً وعمودياً داخل عرضه
                TextAlign = ContentAlignment.MiddleCenter
            };

            // تعيين زر الدخول كالزر الافتراضي: بمجرد ضغط Enter بأي مكان بالشاشة ينضغط تلقائياً
            this.AcceptButton = btnLogin;

            // إضافة كل عناصر النموذج دفعة واحدة للوحة اليمنى عبر AddRange (أرتب وأسرع من Add مكررة)
            pnlRight.Controls.AddRange(new Control[]
            {
                pnlLangSwitch, btnClose, lblWelcome, lblSubtitle, pnlDivider,
                lblUserTitle, pnlUserBox,
                lblPassTitle, pnlPassBox, lblCapsWarning,
                chkRememberMe, btnLogin, lblFooter
            });

            // إضافة اللوحة اليسرى إلى الفورم
            this.Controls.Add(pnlBanner);
            // إضافة اللوحة اليمنى إلى الفورم
            this.Controls.Add(pnlRight);

            // استئناف التخطيط والرسم (false يعني لا تنفّذ Layout فوري قسري؛ استنى دورة العرض الطبيعية)
            this.ResumeLayout(false);
        }

        // دالة لتحديث ألوان وخطوط زري اللغة (EN | عربي) لتعكس اللغة الفعالة حالياً
        private void _UpdateLanguageSwitchUI()
        {
            // إذا كان المستخدم قد اختار اللغة العربية
            if (_isArabicSelected)
            {
                // تلوين خلفية زر العربي بالسماوي لإبرازه كمختار
                btnLangAr.BackColor = _accentCyan;
                // نص أبيض ليتباين فوق السماوي
                btnLangAr.ForeColor = Color.White;
                // خط عريض للزر الفعال
                btnLangAr.Font = new Font("Segoe UI", 9F, FontStyle.Bold);

                // إرجاع زر الإنجليزي لخلفية بيضاء (غير مختار)
                btnLangEn.BackColor = Color.White;
                // نص رمادي هادئ
                btnLangEn.ForeColor = _textMuted;
                // خط عادي (غير عريض)
                btnLangEn.Font = new Font("Segoe UI", 8.5F, FontStyle.Regular);
            }
            // وإلا (اللغة الإنجليزية هي المختارة)
            else
            {
                // تلوين خلفية زر الإنجليزي بالكحلي لإبرازه كمختار
                btnLangEn.BackColor = _primaryNavy;
                // نص أبيض فوق الكحلي
                btnLangEn.ForeColor = Color.White;
                // خط عريض للزر الفعال
                btnLangEn.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);

                // إرجاع زر العربي لخلفية بيضاء
                btnLangAr.BackColor = Color.White;
                // نص رمادي هادئ
                btnLangAr.ForeColor = _textMuted;
                // خط عادي
                btnLangAr.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
            }
        }

        // دالة مساعدة (Factory Method) لإنشاء حاوية إدخال قابلة لإعادة الاستخدام بدل تكرار نفس الكود لحقلين
        private Panel _CreateInputContainer(Point location, Size size)
        {
            // إنشاء اللوحة وتحديد موقعها وحجمها وخلفية بيضاء
            Panel pnl = new Panel
            {
                // الموقع المُمرّر للدالة
                Location = location,
                // الحجم المُمرّر للدالة
                Size = size,
                // خلفية بيضاء
                BackColor = Color.White,
                // استغلال خاصية Tag الجاهزة لتخزين حالة التركيز (false مبدئياً = غير مركّز) بدون إنشاء كلاس مخصص
                Tag = false
            };
            // الاشتراك بحدث Paint لرسم الإطار ديناميكياً حسب حالة التركيز المخزنة في Tag
            pnl.Paint += (s, e) =>
            {
                // تحويل (Unboxing) قيمة Tag من object إلى bool
                bool focused = (bool)pnl.Tag;
                // إذا مركّز: اللون سماوي، وإلا: رمادي فاتح
                Color borderColor = focused ? _accentCyan : _borderNormal;
                // إذا مركّز: سماكة 2 بكسل، وإلا: سماكة 1 بكسل
                int thickness = focused ? 2 : 1;
                // إنشاء القلم وتحريره تلقائياً بعد الرسم
                using (Pen p = new Pen(borderColor, thickness))
                {
                    // رسم إطار المستطيل حول كامل حدود الحاوية
                    e.Graphics.DrawRectangle(p, 0, 0, pnl.Width - 1, pnl.Height - 1);
                }
            };
            // إرجاع الحاوية الجاهزة للمستدعي
            return pnl;
        }

        // دالة لتغيير حالة التركيز البصري للحاوية
        private void _SetBoxFocus(Panel pnl, bool isFocused)
        {
            // حفظ حالة التركيز الجديدة (true/false) داخل Tag
            pnl.Tag = isFocused;
            // إجبار اللوحة على إعادة الرسم فوراً حتى يتنفذ حدث Paint ويظهر الإطار الجديد
            pnl.Invalidate();
        }

        // دالة لفحص حالة زر Caps Lock وإظهار/إخفاء رسالة التحذير
        private void _UpdateCapsLockIndicator()
        {
            // فحص أن الـ Label قد تم إنشاؤه فعلاً (لتجنب NullReferenceException بحال استُدعيت مبكراً)
            if (lblCapsWarning != null)
                // Control.IsKeyLocked تفحص حالة قفل Caps Lock من نظام التشغيل وترجع true/false
                lblCapsWarning.Visible = Control.IsKeyLocked(Keys.CapsLock);
        }

        // دالة رسم أيقونة العين بالرسوميات المتجهة (GDI+) بدقة عالية دون الحاجة لصور خارجية
        private Bitmap _DrawEyeIcon(bool isOpen)
        {
            // إنشاء صورة نقطية فارغة بأبعاد 24×24 بكسل
            Bitmap bmp = new Bitmap(24, 24);
            // فتح سطح الرسم Graphics فوق الصورة مع using لتحريره فور الانتهاء
            using (Graphics g = Graphics.FromImage(bmp))
            {
                // تفعيل تنعيم الحواف (Anti-Aliasing) لتطلع المنحنيات ناعمة بلا تكسّر بكسلات
                g.SmoothingMode = SmoothingMode.AntiAlias;
                // لون الأيقونة سماوي إذا العين مفتوحة (كلمة المرور ظاهرة) ورمادي إذا مخفية
                Color iconColor = isOpen ? _accentCyan : _textMuted;
                // إنشاء قلم لرسم الخطوط بسمك 1.8 بكسل
                using (Pen pen = new Pen(iconColor, 1.8f))
                // إنشاء فرشاة لتعبئة البؤبؤ (كلاهما يُحرر تلقائياً بنهاية البلوك)
                using (SolidBrush brush = new SolidBrush(iconColor))
                {
                    // رسم القوس العلوي لجفن العين (الإحداثيات 2,5، العرض 20، الارتفاع 14، زاوية البداية 190، امتداد 160)
                    g.DrawArc(pen, 2, 5, 20, 14, 190, 160);
                    // رسم القوس السفلي لجفن العين (زاوية البداية 10، امتداد 160)
                    g.DrawArc(pen, 2, 5, 20, 14, 10, 160);
                    // رسم دائرة ممتلئة بمنتصف العين تمثّل البؤبؤ
                    g.FillEllipse(brush, 9, 9, 6, 6);

                    // إذا كانت كلمة المرور مخفية (isOpen == false) نرسم خط شطب مائل فوق العين
                    if (!isOpen)
                    {
                        // رسم خط من الزاوية السفلية اليسرى (4,20) إلى العلوية اليمنى (20,4)
                        g.DrawLine(pen, 4, 20, 20, 4);
                    }
                }
            }
            // إرجاع الصورة المرسومة لتُوضع على زر btnToggleEye
            return bmp;
        }

        // حدث الضغط بالماوس لسحب النافذة (تعويض عن غياب شريط العنوان المخفي)
        private void _DragForm_MouseDown(object sender, MouseEventArgs e)
        {
            // نتأكد إن الزر المضغوط هو زر الماوس الأيسر فقط
            if (e.Button == MouseButtons.Left)
            {
                // إخبار Windows بتحرير التقاط الماوس عن الأداة (مثل الصورة أو اللوحة)
                ReleaseCapture();
                // إرسال رسالة WM_NCLBUTTONDOWN (0xA1) مع HTCAPTION (0x2) ليظن Windows أننا نسحب شريط العنوان
                SendMessage(Handle, 0xA1, 0x2, 0);
            }
        }

        // حدث الضغط على زر الإغلاق ✕
        private void btnClose_Click(object sender, EventArgs e)
        {
            // إغلاق التطبيق بالكامل وإنهاء حلقة الرسائل (أفضل من this.Close() عند وجود نوافذ مخفية)
            Application.Exit();
        }

        // حدث الضغط على زر تسجيل الدخول SIGN IN
        private void btnLogin_Click(object sender, EventArgs e)
        {
            // التحقق أولاً من عدم ترك اسم المستخدم أو كلمة المرور فارغين أو مجرد مسافات (IsNullOrWhiteSpace)
            if (string.IsNullOrWhiteSpace(txtUserName.Text) || string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                // عرض رسالة تحذيرية للمستخدم تطلب إدخال الحقلين
                MessageBox.Show("Please enter both Username and Password.", "Missing Credentials",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                // وضع المؤشر بحقل اسم المستخدم ليبدأ الكتابة فوراً
                txtUserName.Focus();
                // إيقاف تنفيذ الدالة مبكراً (Guard Clause) وعدم إرسال طلب فارغ للـ BLL
                return;
            }

            // استدعاء طبقة BLL للبحث عن المستخدم ومطابقة كلمة المرور بعد قص المسافات الزائدة بـ Trim()
            clsUser user = clsUser.FindByUsernameAndPassword(txtUserName.Text.Trim(), txtPassword.Text.Trim());

            // إذا رجع كائن user (يعني الاسم وكلمة المرور صحيحين)
            if (user != null)
            {
                // إذا كان مربع "تذكرني" مفعّلاً: حفظ بيانات الدخول عبر clsGlobal
                if (chkRememberMe.Checked)
                    clsGlobal.RememberUsernameAndPassword(txtUserName.Text.Trim(), txtPassword.Text.Trim());
                // وإلا: مسح أي بيانات محفوظة مسبقاً بتمرير نصوص فارغة
                else
                    clsGlobal.RememberUsernameAndPassword("", "");

                // التحقق من حالة تفعيل الحساب (ممكن الاسم والباسورد صح لكن الأدمن معطّل الحساب)
                if (!user.IsActive)
                {
                    // إعادة التركيز لحقل اسم المستخدم
                    txtUserName.Focus();
                    // عرض رسالة خطأ تطلب التواصل مع المدير
                    MessageBox.Show("Your account is not Active. Contact Administrator.", "Inactive Account",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    // إيقاف الدخول ومنع الانتقال للشاشة الرئيسية
                    return;
                }

                // حفظ كائن المستخدم الحالي في متغير ثابت/عام ليُستخدم بصلاحيات وتدقيق كل شاشات النظام
                clsGlobal.CurrentUser = user;
                // إخفاء شاشة الدخول مؤقتاً (وليس إغلاقها، حتى تبقى متاحة عند تسجيل الخروج Logout)
                this.Hide();

                // إذا المستخدم اختار اللغة العربية من زر التبديل
                if (_isArabicSelected)
                {
                    frmMain_AR frmAr = new frmMain_AR(this);
                    frmAr.ShowDialog();
                }
                else
                {
                    frmMain frmEn = new frmMain(this);
                    frmEn.ShowDialog();
                }
                // بعد إغلاق الشاشة الرئيسية: إذا بقيت شاشة الدخول مخفية (المستخدم كبس X ولم يكبس Logout)، أغلق التطبيق بالكامل
                if (!this.Visible)
                {
                    // إنهاء البرنامج بالكامل حتى لا يبقى يعمل بالخلفية (Background Process)
                    Application.Exit();
                }
            }
            // وإلا (user == null: اسم المستخدم أو كلمة المرور خطأ)
            else
            {
                // مسح حقل كلمة المرور فقط (مع إبقاء اسم المستخدم لتسهيل إعادة المحاولة)
                txtPassword.Clear();
                // وضع المؤشر داخل حقل كلمة المرور ليعيد الكتابة مباشرة
                txtPassword.Focus();
                // عرض رسالة خطأ عامة بدون كشف أي حقل هو الخطأ (أفضل أمنياً ضد تخمين أسماء المستخدمين)
                MessageBox.Show("Invalid Username or Password.", "Authentication Failed",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // حدث يُنفَّذ تلقائياً عند تحميل الشاشة لأول مرة قبل ظهورها
        private void frmLogin_Load(object sender, EventArgs e)
        {
            // تعريف متغيرين نصيين فارغين لاستقبال القيم المسترجعة
            string UserName = "", Password = "";

            // قراءة البيانات المحفوظة مسبقاً: كلمة ref تسمح للدالة بتعديل UserName و Password وإرجاعهما هنا
            if (clsGlobal.GetStoredCredential(ref UserName, ref Password))
            {
                // تعبئة اسم المستخدم المحفوظ داخل الحقل
                txtUserName.Text = UserName;
                // تعبئة كلمة المرور المحفوظة داخل الحقل
                txtPassword.Text = Password;
                // تفعيل علامة الصح على مربع "تذكرني"
                chkRememberMe.Checked = true;
            }
            // إذا ما في بيانات محفوظة مسبقاً
            else
            {
                // إبقاء مربع "تذكرني" غير محدّد
                chkRememberMe.Checked = false;
            }

            // فحص حالة Caps Lock فور فتح الشاشة ليظهر التحذير مباشرة إذا كان مفعّلاً من قبل
            _UpdateCapsLockIndicator();
        }
    }
}