using System; 
using System.Data.SqlClient;
using DVLD_BussnessLayer; 
using DVLD_DataAccessLayer; 
using Xunit; 

namespace IIDVLMS.UnitsTests.IntegrationTests // مسار اختبارات التكامل التي تتصل بقاعدة بيانات SQL Server حقيقية
{
    // يمنع تشغيل اختبارات الداتابيز بالتوازي مع بعض أو مع غيرها
    // حتى ما يصير تعارض أثناء القراءة أو الكتابة أو التنظيف على SQL Server
    [CollectionDefinition("DatabaseTests", DisableParallelization = true)] // يعرّف مجموعة الاختبارات DatabaseTests ويوقف التشغيل المتوازي لها
    public class DatabaseTestCollection // Marker Class فارغ لأن السمة CollectionDefinition لازم تتعلّق على كلاس public
    {
    }
    // حارس الأمان: بيتأكد إن سلسلة الاتصال رايحة فعلياً لقاعدة الاختبار IIDVLMS_TestDB فقط
    // ولو كانت رايحة للقاعدة الأصلية IIDVLMS_DB بيوقف الاختبار فوراً قبل أي استعلام SQL
    internal static class TestDbGuard // كلاس ثابت مرئي داخل مشروع الاختبارات فقط ولا يمكن عمل new منه
    {
        private const string ExpectedTestDatabaseName = "IIDVLMS_TestDB"; // ثابت وقت الترجمة يحدد اسم قاعدة الاختبار الوحيدة المسموحة

        public static void EnsureUsingTestDatabase() // دالة فحص أمان تُستدعى قبل كل اختبار وقبل أي استعلام حذف/قراءة مباشر
        {
            string cs = clsDataAccessSettings.ConnectionString; // جلب سلسلة الاتصال الفعلية المعتمدة بطبقة البيانات
            Assert.False(string.IsNullOrWhiteSpace(cs), "Connection string is empty or missing."); // يوقف الاختبار فوراً إذا كانت سلسلة الاتصال فارغة أو مسافات أو null

            SqlConnectionStringBuilder builder = new SqlConnectionStringBuilder(cs); // يحلّل سلسلة الاتصال لخصائص منظّمة ويفهم Database وInitial Catalog معاً
            Assert.Equal(ExpectedTestDatabaseName, builder.InitialCatalog, ignoreCase: true); // يتأكد من مطابقة اسم القاعدة تماماً (دون حساسية لحالة الأحرف) لمنع خداع Contains
        }
    }

    // كائن صغير يجمع كل المعرّفات المؤقتة لمشتري تجريبي حتى ينحذفوا كلهم بنظافة داخل finally
    internal sealed class QualifiedBuyerFixture // sealed يمنع الوراثة منه لأنه مجرد حاوية بيانات بسيطة لمشروع الاختبارات
    {
        public int PersonID { get; set; } = -1; // معرّف المشتري بجدول People (-1 تعني لم يُنشأ بعد)
        public int LocalAppID { get; set; } = -1; // معرّف طلب الرخصة الفرعي بجدول LocalDrivingLicenseApplications
        public int BaseAppID { get; set; } = -1; // معرّف الطلب الأب بجدول Applications
        public int DriverID { get; set; } = -1; // معرّف السائق بجدول Drivers (يُنشأ عند إصدار الرخصة)
        public int LicenseID { get; set; } = -1; // معرّف الرخصة الصادرة بجدول Licenses
    }

    // أدوات مساعدة داخلية لمشروع الاختبارات فقط:
    // 1. توليد نصوص فريدة بـ Guid حتى ما تتضارب بيانات الاختبار مع البيانات الموجودة
    // 2. جلب أول ID صالح من جداول الثوابت (الدول، الأدوار، المستخدم الفعّال) بدل أرقام ثابتة
    // 3. دوال مساعدة لإنشاء أشخاص ومركبات ومشترين مؤهّلين
    // 4. حذف السجلات التجريبية فقط داخل finally (مع قائمة بيضاء آمنة وحارس TestDbGuard)
    internal static class TestDbHelper // كلاس مساعد ثابت يجمع أدوات الإعداد والتنظيف لإعادة استخدامها بكل اختبارات التكامل
    {
        // ⚠️ طابق أسماء الجداول الـ 5 هدول مع نتيجة استعلام SSMS قبل تشغيل Run All
        private static readonly string[] VehicleChildTables = // مصفوفة الجداول التابعة لجدول Vehicles (readonly لأن const لا تقبل مصفوفات)
        {
            "VehicleAccidents", // جدول الحوادث (مرتبط بـ VehicleID)
            "TrafficViolations", // جدول المخالفات المرورية
            "TechnicalInspections", // جدول الفحوص الفنية الدورية
            "DetainedVehicles", // جدول حجوزات المركبات
            "VehicleOwnershipHistory" // جدول سجل الملكية والمبيعات
        };

        public static string CreateUniqueTag(int maxLength = 8) // يولّد نصاً فريداً بطول افتراضي 8 محارف لمنع تضارب البيانات الفريدة
        {
            string raw = Guid.NewGuid().ToString("N").ToUpperInvariant(); // يولّد معرّف GUID من 32 محرفاً بدون شرطات ("N") وبحروف كبيرة محايدة للغة
            return raw.Length > maxLength ? raw.Substring(0, maxLength) : raw; // يقتطع أول maxLength محرفاً إذا كان النص أطول من المطلوب
        }

        public static int GetFirstCountryID() // يجلب أول معرّف دولة/محافظة صالح لتلبية قيد المفتاح الأجنبي بدل تثبيت رقم يدوي
        {
            // ملاحظة: اسم جدول الدول/المحافظات في القاعدة هو dbo.Governorates بدل Countries
            return ExecuteScalarInt("SELECT TOP 1 * FROM dbo.Governorates ORDER BY 1;"); // يجلب أول صف مرتباً تصاعدياً حسب العمود الأول ويعيد قيمته كـ int
        }

        public static int GetFirstRoleID() // يجلب أول معرّف دور وظيفي متاح لربط المستخدمين التجريبيين به
        {
            return ExecuteScalarInt("SELECT TOP 1 RoleID FROM Roles ORDER BY RoleID;"); // يختار أصغر RoleID فعلي بجدول Roles
        }

        public static int GetFirstActiveUserID() // يجلب أول مستخدم فعّال لتوثيق CreatedByUserID وDetainedByUserID
        {
            return ExecuteScalarInt("SELECT TOP 1 UserID FROM Users WHERE IsActive = 1 ORDER BY UserID;"); // IsActive = 1 يضمن عدم اختيار مستخدم معطّل
        }

        public static clsPerson CreateUniquePersonObject(int countryID) // يبني كائن شخص ببيانات فريدة بالذاكرة (دون حفظه بقاعدة البيانات)
        {
            string tag = CreateUniqueTag(8); // توليد وسم فريد مشترك لتمييز الاسم والرقم الوطني والإيميل

            return new clsPerson // تعبئة خصائص الشخص دفعة واحدة عبر Object Initializer
            {
                FirstName = "Test", // اسم أول ثابت لتمييز سجلات الاختبار بسهولة
                SecondName = "Auto", // اسم ثانٍ ثابت
                ThirdName = "Integration", // اسم ثالث ثابت
                LastName = tag, // ربط الكنية بالوسم الفريد
                NationalNo = "T" + tag, // رقم وطني فريد يبدأ بـ T لمنع تكرار قيد UNIQUE بجدول People
                DateOfBirth = new DateTime(1998, 5, 10), // تاريخ ميلاد يجعل عمر الشخص فوق 18 عاماً ومؤهلاً للرخص
                Gendor = 0, // قيمة الجنس حسب تمثيل القاعدة (0 = ذكر، 1 = أنثى)
                Address = "Test Street", // عنوان تجريبي افتراضي
                Phone = "0900000000", // رقم هاتف تجريبي افتراضي
                Email = $"test.{tag.ToLowerInvariant()}@iidvlms.local", // إيميل فريد بحروف صغيرة بنطاق محلي غير حقيقي
                NationalityCountryID = countryID, // ربط بدولة/محافظة موجودة فعلاً لتحقيق قيد Foreign Key
                ImagePath = "" // بدون صورة لأن اختبارات التكامل تركّز على القاعدة لا على الملفات
            };
        }

        public static clsVehicle CreateUniqueVehicleObject(int ownerPersonID, int createdByUserID, string fuelType = "Gasoline") // يبني مركبة فريدة (بنزين افتراضياً أو كهربائية) دون حفظها
        {
            string plateTag = CreateUniqueTag(8); // وسم فريد لرقم اللوحة
            string vinTag = CreateUniqueTag(10); // وسم فريد بطول 10 محارف لرقم الشاصيه (VIN)
            bool isElectric = string.Equals(fuelType, "Electric", StringComparison.OrdinalIgnoreCase); // فحص إذا كانت كهربائية دون حساسية لحالة الأحرف

            return new clsVehicle // تعبئة كامل المواصفات التسجيلية والميكانيكية عبر Object Initializer
            {
                PlateNumber = "TST-" + plateTag, // رقم لوحة فريد لمنع تعارض قيد UNIQUE
                ChassisNumber = "VIN-" + vinTag, // رقم شاصيه فريد لمنع تعارض قيد UNIQUE
                Make = isElectric ? "Tesla" : "Toyota", // شركة مصنّعة متناسبة مع نوع الوقود
                Model = isElectric ? "Model3" : "Corolla", // موديل متناسب مع نوع الوقود
                ManufactureYear = 2024, // سنة صنع حديثة صالحة
                Color = "White", // لون افتراضي قابل للتعديل بالاختبارات
                FuelType = fuelType, // نوع الوقود المُمرّر (مثلاً Gasoline أو Electric)
                RequiredLicenseClassID = 3, // فئة الرخصة العادية (Class 3) المطلوبة لقيادة المركبة
                CurrentOwnerPersonID = ownerPersonID, // ربط المركبة بمالكها التجريبي الحالي
                RegistrationDate = DateTime.Now, // توثيق تاريخ التسجيل الحالي
                IsActive = true, // المركبة تبدأ فعّالة (غير مشطوبة)
                CreatedByUserID = createdByUserID, // توثيق الموظف/المستخدم المسجّل للعملية
                BodyType = "Sedan", // نوع الهيكل
                NumberOfDoors = 4, // عدد الأبواب
                SeatingCapacity = 5, // عدد المقاعد
                EngineCapacityCC = isElectric ? 0 : 1600, // 0 للكهربائية و1600 لسيارة الاحتراق (يُعتمد كخط أساس مصنعي)
                CylindersCount = isElectric ? 0 : 4, // 0 أسطوانات للكهربائية و4 لمحرك البنزين
                HorsepowerHP = isElectric ? 200 : 120, // الاستطاعة الحصانية الأساسية للمقارنة بحدود التعديل
                TorqueNm = isElectric ? 300 : 160, // عزم الدوران الأساسي
                TransmissionType = "Automatic", // نوع ناقل الحركة
                DriveType = "FWD", // نظام دفع أمامي
                FuelTankCapacityLiters = isElectric ? 0 : 55, // 0 لتر للكهربائية و55 لتراً للبنزين
                CurbWeightKg = isElectric ? 1800 : 1350 // الوزن الفارغ بالكغ (البطاريات ترفع وزن الكهربائية)
            };
        }

        public static void DeleteVehicleWithChildren(int vehicleID) // يحذف مركبة مع كل سجلاتها التابعة بقاعدة الاختبار فقط
        {
            if (vehicleID <= 0) // تجاهل المعرّفات غير الصالحة (مثل -1 قبل نجاح الإضافة)
                return;

            TestDbGuard.EnsureUsingTestDatabase(); // صمام أمان إلزامي قبل تنفيذ أي DELETE مباشر لضمان إننا على IIDVLMS_TestDB

            using (SqlConnection conn = new SqlConnection(clsDataAccessSettings.ConnectionString)) // فتح اتصال وإغلاقه/تحريره تلقائياً عند الخروج من using
            {
                conn.Open(); // فتح الاتصال فعلياً بـ SQL Server مرة واحدة لكل عمليات الحذف المتتالية

                // أولاً نحذف كل السجلات المرتبطة بالمركبة حتى ما يرفض SQL Server بسبب Foreign Keys
                foreach (string tableName in VehicleChildTables) // المرور على الجداول الـ 5 التابعة للمركبة واحداً تلو الآخر
                {
                    using (SqlCommand cmd = new SqlCommand($"DELETE FROM dbo.{tableName} WHERE VehicleID = @VehicleID;", conn)) // بناء أمر حذف مع بارامتر لمنع SQL Injection
                    {
                        cmd.Parameters.AddWithValue("@VehicleID", vehicleID); // تمرير معرّف المركبة بأمان داخل البارامتر
                        cmd.ExecuteNonQuery(); // تنفيذ الحذف (لا يُرجع جدولاً بل عدد الصفوف المتأثرة)
                    } // تحرير SqlCommand تلقائياً بعد انتهاء اللفة
                }

                // ثم نحذف المركبة نفسها بعد تنظيف جميع الجداول الأبناء
                using (SqlCommand cmd = new SqlCommand("DELETE FROM dbo.Vehicles WHERE VehicleID = @VehicleID;", conn)) // أمر حذف صف المركبة الأساسي
                {
                    cmd.Parameters.AddWithValue("@VehicleID", vehicleID); // تمرير معرّف المركبة بالبارامتر
                    cmd.ExecuteNonQuery(); // تنفيذ الحذف النهائي للمركبة
                }
            } // إغلاق الاتصال بقاعدة البيانات تلقائياً
        }

        public static void DeleteRowById(string tableName, string pkColumnName, int id) // دالة حذف عامة آمنة لسطر واحد بالاعتماد على القائمة البيضاء
        {
            if (id <= 0) // تجاهل أي معرّف لم يُولّد بعد (مثل -1)
                return;

            TestDbGuard.EnsureUsingTestDatabase(); // فحص إلزامي يضمن عدم تنفيذ DELETE على القاعدة الأصلية أبداً

            string deleteSql = BuildSafeDeleteQuery(tableName, pkColumnName); // التحقق من أن الجدول والعمود ضمن القائمة البيضاء وبناء جملة SQL آمنة

            using (SqlConnection conn = new SqlConnection(clsDataAccessSettings.ConnectionString)) // إنشاء اتصال يُغلق تلقائياً بعد الانتهاء
            using (SqlCommand cmd = new SqlCommand(deleteSql, conn)) // إنشاء أمر الحذف وربطه بالاتصال (Dispose تلقائي)
            {
                cmd.Parameters.AddWithValue("@ID", id); // تمرير قيمة المعرّف كبارامتر لمنع SQL Injection
                conn.Open(); // فتح الاتصال بـ SQL Server
                cmd.ExecuteNonQuery(); // تنفيذ أمر DELETE بالقاعدة
            }
        }

        private static string BuildSafeDeleteQuery(string tableName, string pkColumnName) // دالة داخلية تحمي من تمرير اسم جدول أو عمود غير مسموح به
        {
            // قائمة بيضاء بالجداول المسموح تنظيفها فقط لمنع حذف أي جدول بالغلط
            switch (tableName + "." + pkColumnName) // دمج اسم الجدول مع اسم المفتاح الأساسي لمطابقتهما معاً كزوج واحد
            {
                case "InternationalLicenses.InternationalLicenseID": // مسموح: جدول الرخص الدولية
                case "DetainedLicenses.DetainID": // مسموح: جدول حجز الرخص
                case "Licenses.LicenseID": // مسموح: جدول الرخص المحلية
                case "Drivers.DriverID": // مسموح: جدول السائقين
                case "LocalDrivingLicenseApplications.LocalDrivingLicenseApplicationID": // مسموح: طلبات الرخص المحلية
                case "Applications.ApplicationID": // مسموح: جدول الطلبات الأساسية
                case "Users.UserID": // مسموح: جدول المستخدمين
                case "People.PersonID": // مسموح: جدول الأشخاص
                    return $"DELETE FROM {tableName} WHERE {pkColumnName} = @ID;"; // إرجاع الاستعلام الآمن فقط لأحد الأزواج المعتمدة أعلاه
                default: // أي جدول أو عمود آخر غير مذكور بالقائمة البيضاء
                    throw new ArgumentException($"Unsupported cleanup target: {tableName}.{pkColumnName}"); // رفض العملية فوراً برمي استثناء واضح
            }
        }

        private static int ExecuteScalarInt(string query) // دالة مساعدة خاصة تنفّذ استعلاماً يعيد قيمة رقمية مفردة (سطر واحد وعمود واحد)
        {
            TestDbGuard.EnsureUsingTestDatabase(); // التأكد قبل التنفيذ أن الاستعلام موجه لقاعدة الاختبار فقط

            using (SqlConnection conn = new SqlConnection(clsDataAccessSettings.ConnectionString)) // فتح اتصال وإغلاقه تلقائياً
            using (SqlCommand cmd = new SqlCommand(query, conn)) // إنشاء الأمر بالاستعلام المطلوب وتحريره تلقائياً
            {
                conn.Open(); // فتح الاتصال فعلياً مع SQL Server
                object result = cmd.ExecuteScalar(); // إرجاع قيمة أول عمود من أول صف فقط (أسرع من DataReader)
                Assert.NotNull(result); // التأكد أن الجدول ليس فارغاً وأن الاستعلام أعاد قيمة فعلية
                return Convert.ToInt32(result); // تحويل القيمة من object إلى int وإرجاعها
            }
        }
    }
}