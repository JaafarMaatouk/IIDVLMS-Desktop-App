using System;
using System.Data; // مطلوب للتعامل مع DataTable عند فحص سجل الملكية والفحوص الفنية
using DVLD_BussnessLayer; // استيراد طبقة البزنس لاختبار الكلاسات الفعلية للمركبات والأشخاص والفحوص
using Xunit; // مكتبة الاختبار الآلي xUnit (توفر سمات الاختبار مثل [Fact] ودوال التحقق Assert)

namespace IIDVLMS.UnitsTests.IntegrationTests // مسار اختبارات التكامل التي تتصل بقاعدة بيانات SQL Server حقيقية
{
    [Collection("DatabaseTests")] // يجمع اختبارات القاعدة معاً لمنع تشغيلها بالتوازي وتجنب تضارب البيانات أو تنظيفها فوق بعض
    public class VehicleAndInspectionIntegrationTests // اختبارات تكامل لدورات حياة المركبات والقيود الهندسية وكشف تلاعب العداد
    {
        public VehicleAndInspectionIntegrationTests() // ينشئه xUnit من جديد قبل تشغيل كل اختبار على حدة (عزل بين الاختبارات)
        {
            // يُنفّذ قبل كل اختبار للتأكد إننا متصلين بقاعدة الاختبار IIDVLMS_TestDB فقط (حماية لقاعدة الإنتاج من الحذف أو التعديل)
            TestDbGuard.EnsureUsingTestDatabase();
        }

        // =========================================================================
        // الاختبار 3: المركبة الكهربائية (صفر للمحرك والخزان) + حماية الوزن عند الحفظ المباشر
        // -------------------------------------------------------------------------
        // شو بساوي هاد الاختبار وليش مهم؟
        // بيتحقق من شغلتين سوا على قاعدة بيانات حقيقية:
        // 1. السيارة الكهربائية بتقبل سعة محرك = 0 وخزان وقود = 0 وبترجع تتعدل ضمن الحدود.
        // 2. حتى لو عدّلنا وزنها أول مرة ضمن الحد (1800 -> 1900 )، محاولة رفعه لـ 2161 
        //    عن طريق الحقظ مباشرة (أعلى بـ 1 كيلو من حد المصنع 2160) لازم تنرفض — يعني الحماية
        //    المزدوجة جوا _UpdateVehicle شغّالة وخط أساس الوزن ثابت وما تحرّك لـ 1900!
        // =========================================================================
        [Fact]
        public void Vehicle_Electric_AllowZeroEngineAndTank_BlockExcessWeightOnDirectSave()
        {
            int countryID = TestDbHelper.GetFirstCountryID(); // جلب أول دولة لإنشاء المالك
            int adminUserID = TestDbHelper.GetFirstActiveUserID(); // جلب مستخدم فعّال للتوثيق

            int ownerID = -1; // تتبع معرّف المالك للتنظيف النهائي
            int vehicleID = -1; // تتبع معرّف المركبة الكهربائية للتنظيف النهائي

            try
            {
                clsPerson owner = TestDbHelper.CreateUniquePersonObject(countryID); // إنشاء مالك فريد
                Assert.True(owner.Save());
                ownerID = owner.PersonID;

                clsVehicle ev = TestDbHelper.CreateUniqueVehicleObject(ownerID, adminUserID, "Electric"); // إنشاء مركبة كهربائية (بدون محرك احتراق أو خزان وقود)
                Assert.True(ev.Save());
                vehicleID = ev.VehicleID;

                // تعديل مسموح: زيادة الاستطاعة والعزم والوزن ضمن حدود المصنع مع بقاء المحرك والخزان = 0
                clsVehicle loadedEv = clsVehicle.Find(vehicleID);
                Assert.NotNull(loadedEv);
                Assert.Equal(0, loadedEv.EngineCapacityCC); // تأكيد حفظ وقراءة 0 لسعة المحرك الكهربائي
                Assert.Equal(0, loadedEv.FuelTankCapacityLiters); // تأكيد حفظ وقراءة 0 لسعة خزان الوقود

                loadedEv.HorsepowerHP = 220;    // +10% (ضمن الحد 150 - 260)
                loadedEv.TorqueNm = 330;        // +10% (ضمن الحد 225 - 390)
                loadedEv.CurbWeightKg = 1900;   // +5.5% (ضمن الحد 1440 - 2160)
                Assert.True(loadedEv.Save()); // التعديل ضمن النطاق القانوني فيجب أن ينجح

                // إعادة تحميل ومحاولة تجاوز حد الوزن المصنعي مباشرة بـ Save() بدون ValidateModificationLimits
                clsVehicle afterValidUpdate = clsVehicle.Find(vehicleID);
                Assert.NotNull(afterValidUpdate);
                Assert.Equal(220, afterValidUpdate.HorsepowerHP); // تأكيد حفظ الاستطاعة الجديدة
                Assert.Equal(1900, afterValidUpdate.CurbWeightKg); // تأكيد حفظ الوزن الحالي الجديد
                Assert.Equal(1800, afterValidUpdate.OriginalCurbWeightKg); // تأكيد ثبات خط الأساس المصنعي للوزن (1800 وليس 1900)

                // 1800 * 1.20 = 2160 ← قيمة 2161 لازم تنرفض (مع إنها كانت رح تمر لو الأساس صار 1900!)
                afterValidUpdate.CurbWeightKg = 2161; // أعلى بـ 1 كغ فقط من الحد الأقصى +20%
                Assert.False(afterValidUpdate.Save()); // إثبات أن _UpdateVehicle تعيد استدعاء الحماية داخلياً وترفض التجاوز

                // التأكد من قاعدة البيانات أن الوزن المخزّن بقي 1900 وأن القيم الصفرية للكهربائية لم تتغير
                clsVehicle finalEv = clsVehicle.Find(vehicleID);
                Assert.NotNull(finalEv);
                Assert.Equal(1900, finalEv.CurbWeightKg); // تأكيد عدم تسرب 2161 لقاعدة البيانات
                Assert.Equal(0, finalEv.EngineCapacityCC);
                Assert.Equal(0, finalEv.FuelTankCapacityLiters);
            }
            finally
            {
                if (vehicleID > 0)
                    TestDbHelper.DeleteVehicleWithChildren(vehicleID); // تنظيف المركبة الكهربائية وتوابعها أولاً
                if (ownerID > 0)
                    TestDbHelper.DeleteRowById("People", "PersonID", ownerID); // ثم تنظيف سجل المالك
            }
        }

        // =========================================================================
        // الاختبار 4: منع تكرار رقم اللوحة أو الشاصيه على مستوى قاعدة البيانات نفسها
        // -------------------------------------------------------------------------
        // شو بساوي هاد الاختبار وليش مهم؟
        // بيحاول يدخل مركبة ثانية بنفس رقم اللوحة وبعدين مركبة ثالثة بنفس رقم الهيكل
        // مباشرة عن طريق الحفظ بدون ما يستدعي هل اللوحة موجودة أو هل رقم الهيكل موجود أولاً
        // فايدته إثبات إن قيود فريد في قاعدة البيانات  نفسها بتحمي البيانات حتى لو أي شاشة
        // أو كود بالمستقبل نسي يفحص التكرار!
        // =========================================================================
        [Fact]
        public void Vehicle_DuplicatePlateAndChassis_DirectInsert_ShouldFailAtDbLayer()
        {
            int countryID = TestDbHelper.GetFirstCountryID(); // جلب أول دولة لإنشاء المالك
            int adminUserID = TestDbHelper.GetFirstActiveUserID(); // جلب مستخدم فعّال للتوثيق

            int ownerID = -1; // تتبع معرّف المالك للتنظيف النهائي
            int vehicle1ID = -1; // معرّف المركبة الأصلية السليمة
            int dupPlateVehicleID = -1; // متغير احتياطي لحذف مركبة اللوحة المكررة لو نجح إدخالها بالخطأ
            int dupChassisVehicleID = -1; // متغير احتياطي لحذف مركبة الشاصيه المكرر لو نجح إدخالها بالخطأ

            try
            {
                clsPerson owner = TestDbHelper.CreateUniquePersonObject(countryID); // إنشاء مالك فريد
                Assert.True(owner.Save());
                ownerID = owner.PersonID;

                clsVehicle original = TestDbHelper.CreateUniqueVehicleObject(ownerID, adminUserID, "Gasoline"); // حفظ المركبة الأصلية كمرجع
                Assert.True(original.Save());
                vehicle1ID = original.VehicleID;

                // محاولة إدخال نفس رقم اللوحة مباشرة (مع شاصيه مختلف لتعزل الاختبار على قيد اللوحة فقط)
                clsVehicle duplicatePlate = TestDbHelper.CreateUniqueVehicleObject(ownerID, adminUserID, "Gasoline");
                duplicatePlate.PlateNumber = original.PlateNumber; // فرض تكرار رقم اللوحة
                bool plateSaved = duplicatePlate.Save(); // استدعاء Save() مباشرة متجاوزاً فحوصات الواجهة
                dupPlateVehicleID = duplicatePlate.VehicleID; // لو نجح بالغلط حتى ننظّفه في finally
                Assert.False(plateSaved, "SQL Server must reject duplicate PlateNumber via UNIQUE constraint."); // رسالة توضيحية تظهر لو فشل الاختبار
                Assert.Equal(-1, duplicatePlate.VehicleID); // تأكيد عدم توليد معرّف صالح بعد فشل الحفظ

                // محاولة إدخال نفس رقم الشاصيه مباشرة (مع لوحة مختلفة لعزل الاختبار على قيد الشاصيه فقط)
                clsVehicle duplicateChassis = TestDbHelper.CreateUniqueVehicleObject(ownerID, adminUserID, "Gasoline");
                duplicateChassis.ChassisNumber = original.ChassisNumber; // فرض تكرار رقم الشاصيه (VIN)
                bool chassisSaved = duplicateChassis.Save();
                dupChassisVehicleID = duplicateChassis.VehicleID; // لو نجح بالغلط حتى ننظّفه في finally
                Assert.False(chassisSaved, "SQL Server must reject duplicate ChassisNumber via UNIQUE constraint.");
                Assert.Equal(-1, duplicateChassis.VehicleID); // تأكيد عدم توليد معرّف بعد رفض الإدخال

                // التأكد إن المركبة الأصلية لسا سليمة ولم تتأثر بمحاولتي الإدخال الفاشلتين
                clsVehicle reloaded = clsVehicle.Find(vehicle1ID);
                Assert.NotNull(reloaded);
                Assert.Equal(original.PlateNumber, reloaded.PlateNumber);
                Assert.Equal(original.ChassisNumber, reloaded.ChassisNumber);
            }
            finally // تنظيف أي سجل مكرر لو فشل القيد بالخطأ، ثم الأصلية، ثم المالك (احترام ترتيب Foreign Key)
            {
                if (dupChassisVehicleID > 0)
                    TestDbHelper.DeleteVehicleWithChildren(dupChassisVehicleID);
                if (dupPlateVehicleID > 0)
                    TestDbHelper.DeleteVehicleWithChildren(dupPlateVehicleID);
                if (vehicle1ID > 0)
                    TestDbHelper.DeleteVehicleWithChildren(vehicle1ID);
                if (ownerID > 0)
                    TestDbHelper.DeleteRowById("People", "PersonID", ownerID);
            }
        }

        // =========================================================================
        // الاختبار 5: الفحص الفني الدوري وكشف التلاعب بعداد المسافات (Odometer Rollback)
        // -------------------------------------------------------------------------
        // شو بساوي هاد الاختبار وليش مهم؟
        // بيختبر clsTechnicalInspection مع clsVehicle:
        // 1. بيتأكد إن السيارة الجديدة ما إلها فحص ساري ولا قراءة عداد ولا تلاعب.
        // 2. بيسجّل فحص ناجح بعداد 50,000 كم ثم فحص ثاني بعداد 65,000 كم ← طبيعي (بدون تلاعب).
        // 3. بيسجّل فحص ثالث بعداد أقل 40,000 كم ← لازم النظام يكتشف التلاعب تلقائياً
        //    ويحط IsMileageTampered = true، وترجع IsOdometerTampered() قيمة true من SQL.
        // =========================================================================
        [Fact]
        public void TechnicalInspection_OdometerRollback_ShouldDetectAndFlagTampering()
        {
            int countryID = TestDbHelper.GetFirstCountryID(); // جلب أول دولة لإنشاء المالك
            int adminUserID = TestDbHelper.GetFirstActiveUserID(); // جلب مستخدم فعّال للتوثيق

            int ownerID = -1; // تتبع معرّف المالك للتنظيف النهائي
            int vehicleID = -1; // تتبع معرّف المركبة للتنظيف النهائي

            try
            {
                clsPerson owner = TestDbHelper.CreateUniquePersonObject(countryID); // إنشاء مالك فريد
                Assert.True(owner.Save());
                ownerID = owner.PersonID;

                clsVehicle vehicle = TestDbHelper.CreateUniqueVehicleObject(ownerID, adminUserID, "Gasoline"); // إنشاء مركبة جديدة بلا أي فحوص سابقة
                Assert.True(vehicle.Save());
                vehicleID = vehicle.VehicleID;

                // التحقق من الحالة الابتدائية قبل أي فحص فني
                Assert.False(clsTechnicalInspection.HasValidTechnicalInspection(vehicleID)); // لا يوجد فحص ساري بعد
                Assert.Equal(0, clsTechnicalInspection.GetLastRecordedMileage(vehicleID)); // أعلى قراءة عداد افتراضياً صفر
                Assert.False(clsTechnicalInspection.IsOdometerTampered(vehicleID)); // لا توجد علامة تلاعب

                // الفحص الأول: عداد 50,000 كم (سليم وساري لمدة سنة)
                clsTechnicalInspection insp1 = new clsTechnicalInspection // بناء كائن الفحص عبر Object Initializer
                {
                    VehicleID = vehicleID,
                    InspectionDate = DateTime.Now.AddMonths(-6), // فحص مضى عليه 6 أشهر
                    ExpiryDate = DateTime.Now.AddMonths(6), // لا يزال سارياً لـ 6 أشهر قادمة
                    InspectionResult = true, // فحص ناجح
                    TestCenterName = "Integration Test Center",
                    PaidFees = 25m, // اللاحقة m تحدد النوع decimal للمبالغ المالية بدلاً من double
                    Mileage = 50000, // أول قراءة عداد مسجّلة
                    Notes = "First inspection",
                    CreatedByUserID = adminUserID
                };
                Assert.True(insp1.AddNew()); // حفظ الفحص الأول في القاعدة
                Assert.False(insp1.IsMileageTampered); // أول فحص لا يمكن اعتباره تلاعباً
                Assert.True(clsTechnicalInspection.HasValidTechnicalInspection(vehicleID)); // صار للمركبة فحص فني سارٍ
                Assert.Equal(50000, clsTechnicalInspection.GetLastRecordedMileage(vehicleID)); // أعلى قراءة مسجلة صارت 50,000 كم

                // الفحص الثاني: عداد أعلى 65,000 كم (تقدّم طبيعي للأمام)
                clsTechnicalInspection insp2 = new clsTechnicalInspection
                {
                    VehicleID = vehicleID,
                    InspectionDate = DateTime.Now.AddDays(-10), // قبل 10 أيام
                    ExpiryDate = DateTime.Now.AddYears(1), // صالح لسنة كاملة من اليوم
                    InspectionResult = true,
                    TestCenterName = "Integration Test Center",
                    PaidFees = 25m,
                    Mileage = 65000, // قراءة أعلى من 50,000 ← سلوك طبيعي
                    Notes = "Normal mileage increase",
                    CreatedByUserID = adminUserID
                };
                Assert.True(insp2.AddNew());
                Assert.False(insp2.IsMileageTampered); // الكائن نفسه يؤكد عدم وجود تلاعب
                Assert.False(clsTechnicalInspection.IsOdometerTampered(vehicleID)); // قاعدة البيانات كذلك تؤكد سلامة العداد
                Assert.Equal(65000, clsTechnicalInspection.GetLastRecordedMileage(vehicleID)); // تحديث أعلى قراءة إلى 65,000 كم

                // الفحص الثالث: عداد أقل 40,000 كم (تلاعب / تنزيل عداد!)
                clsTechnicalInspection insp3 = new clsTechnicalInspection
                {
                    VehicleID = vehicleID,
                    InspectionDate = DateTime.Now, // فحص اليوم
                    ExpiryDate = DateTime.Now.AddYears(1),
                    InspectionResult = true,
                    TestCenterName = "Integration Test Center",
                    PaidFees = 25m,
                    Mileage = 40000, // أقل من أعلى قراءة سابقة (65,000) ← كشف Rollback تلقائياً
                    Notes = "Simulated odometer rollback",
                    CreatedByUserID = adminUserID
                };
                Assert.True(insp3.AddNew()); // السجل يُحفظ رغم التلاعب لتوثيق الواقعة تاريخياً
                Assert.True(insp3.IsMileageTampered); // لازم الفحص الثالث يتعلّم تلقائياً كتلاعب (true)
                Assert.True(clsTechnicalInspection.IsOdometerTampered(vehicleID)); // الاستعلام من SQL لازم يعيد أن المركبة متلاعَب بعدادها

                DataTable inspections = clsTechnicalInspection.GetVehicleInspections(vehicleID); // جلب كامل سجل الفحوص للتحقق من العدد
                Assert.NotNull(inspections);
                Assert.Equal(3, inspections.Rows.Count); // تأكيد وجود الفحوص الثلاثة كاملةً دون حذف أي فحص
            }
            finally
            {
                if (vehicleID > 0)
                    TestDbHelper.DeleteVehicleWithChildren(vehicleID); // يحذف الفحوص الثلاثة وسجل الملكية ثم المركبة
                if (ownerID > 0)
                    TestDbHelper.DeleteRowById("People", "PersonID", ownerID); // ثم يحذف المالك
            }
        }
    }
}