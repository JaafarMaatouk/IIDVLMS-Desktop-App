using System.Drawing; // استدعاء Color للتلوين
using System.Windows.Forms; // استدعاء أدوات WinForms (Form, Panel, PictureBox, Padding, DockStyle)

namespace DVLD_PresentationLayer.Vehicles // نطاق الأسماء الخاص بشاشات إدارة المركبات
{
    public partial class frmVehiclesOverview : Form // شاشة النظرة العامة الترحيبية داخل بوابة إدارة المركبات
    {
        public frmVehiclesOverview() // باني الشاشة (Constructor)
        {
            InitializeComponent(); // تهيئة الفورم الأساسية المولّدة تلقائياً بملف Designer.cs
            _BuildUI(); // بناء وتنسيق عناصر الشاشة برمجياً
        }

        private void _BuildUI() // دالة إنشاء إطار العرض وصورة قسم المركبات
        {
            this.BackColor = Color.FromArgb(247, 246, 242); // تطبيق لون الخلفية العاجي الفاتح ليتناسق مع لوحة التحكم
            // هامش أيسر ملاصق للقائمة الجانبية (8px) وهامش أيمن أنيق (12px)
            this.Padding = new Padding(8, 10, 12, 10); // هوامش داخلية حول الإطار (يسار، أعلى، يمين، أسفل)

            Panel pnlFrame = new Panel // إنشاء لوحة تعمل كإطار داكن رفيع حول الصورة
            {
                Dock = DockStyle.Fill, // تمديد الإطار لملء كامل مساحة الشاشة بعد احتساب الهوامش
                BackColor = Color.FromArgb(28, 34, 42), // لون داكن (Charcoal) يشكّل حدود الإطار
                Padding = new Padding(2) // سماكة الإطار الظاهر حول الصورة بمقدار 2 بكسل من جميع الجهات
            };

            PictureBox picDepartment = new PictureBox // عنصر عرض صورة قسم إدارة المركبات
            {
                Dock = DockStyle.Fill, // تمديد الصورة لملء كامل مساحة الإطار
                BackColor = Color.FromArgb(28, 34, 42), // خلفية داكنة متطابقة مع الإطار بحال تأخر التحميل
                SizeMode = PictureBoxSizeMode.StretchImage, // مط الصورة لتغطي كامل المساحة دون ترك فراغات
                Image = Properties.Resources.VehicleDepartment // تحميل الصورة المدمجة مباشرة من موارد المشروع (Resources)
            };

            pnlFrame.Controls.Add(picDepartment); // وضع عنصر الصورة داخل الإطار الداكن
            this.Controls.Add(pnlFrame); // إضافة الإطار إلى الفورم ليظهر كواجهة النظرة العامة
        }
    }
}