using System;
using System.Data;
using DVLD_BussnessLayer;
using Xunit;

namespace IIDVLMS.UnitsTests.IntegrationTests
{
    [Collection("DatabaseTests")]
    public class VehicleAndInspectionIntegrationTests
    {
        public VehicleAndInspectionIntegrationTests()
        {
            // يُنفّذ قبل كل اختبار للتأكد إننا متصلين بقاعدة الاختبار IIDVLMS_TestDB فقط
            TestDbGuard.EnsureUsingTestDatabase();
        }

        // =========================================================================
        // الاختبار 6: دورة حياة المركبة الكاملة + طرق البحث الثلاث + الملكية الأولى
        // -------------------------------------------------------------------------
        // شو بساوي هاد الاختبار وليش مهم؟
        // بيغطي أساسيات clsVehicle مع clsVehicleOwnership ضد SQL Server:
        // 1. بيضيف مركبة جديدة وبيتأكد إن سجل الملكية الأول انحفظ تلقائياً في سجل الملاك.
        // 2. بيبحث عنها بـ Find و FindByPlateNumber و FindByChassisNumber وبيطابق النتيجة.
        // 3. بيفحص تكرار اللوحة والشاصيه مع excludeID (ممنوع لغيرها، ومسموح لنفسها).
        // 4. بيعدّل اللون وعدد الأسطوانات (CylindersCount بدون ليمت) وبيعِيد قراءتها من SQL
        //    ليتأكد إن التعديل انحفظ وإن قيم المصنع الأصلية ما تغيّرت.
        // =========================================================================
        [Fact]
        public void Vehicle_FullCrudInitialOwnershipAndAllFindMethods_ShouldStayConsistent()
        {
            int countryID = TestDbHelper.GetFirstCountryID();
            int adminUserID = TestDbHelper.GetFirstActiveUserID();

            int ownerID = -1;
            int vehicleID = -1;

            try
            {
                clsPerson owner = TestDbHelper.CreateUniquePersonObject(countryID);
                Assert.True(owner.Save());
                ownerID = owner.PersonID;

                clsVehicle vehicle = TestDbHelper.CreateUniqueVehicleObject(ownerID, adminUserID, "Gasoline");
                string plate = vehicle.PlateNumber;
                string chassis = vehicle.ChassisNumber;

                // الإضافة (AddNew -> Update)
                Assert.True(vehicle.Save());
                Assert.True(vehicle.VehicleID > 0);
                Assert.Equal(clsVehicle.enMode.Update, vehicle.Mode);
                vehicleID = vehicle.VehicleID;

                // مطابقة طرق البحث الثلاث (ID / اللوحة / الشاصيه)
                clsVehicle byId = clsVehicle.Find(vehicleID);
                clsVehicle byPlate = clsVehicle.FindByPlateNumber(plate);
                clsVehicle byChassis = clsVehicle.FindByChassisNumber(chassis);

                Assert.NotNull(byId);
                Assert.NotNull(byPlate);
                Assert.NotNull(byChassis);
                Assert.Equal(byId.VehicleID, byPlate.VehicleID);
                Assert.Equal(byId.VehicleID, byChassis.VehicleID);

                // التأكد إن قيم Original* انقرأت من أعمدة Factory* المطابقة للقيم الابتدائية
                Assert.Equal(1600, byId.OriginalEngineCC);
                Assert.Equal(120, byId.OriginalHorsepowerHP);
                Assert.Equal(160, byId.OriginalTorqueNm);
                Assert.Equal(55, byId.OriginalFuelTankLiters);
                Assert.Equal(1350, byId.OriginalCurbWeightKg);

                // فحص منطق excludeID لمنع التكرار عند الإضافة والسماح لنفس المركبة عند التعديل
                Assert.True(clsVehicle.IsPlateNumberExist(plate));
                Assert.False(clsVehicle.IsPlateNumberExist(plate, vehicleID));
                Assert.True(clsVehicle.IsChassisNumberExist(chassis));
                Assert.False(clsVehicle.IsChassisNumberExist(chassis, vehicleID));

                // التأكد إن سجل الملكية الأول انكتب تلقائياً عند إضافة المركبة
                DataTable ownershipHistory = clsVehicleOwnership.GetOwnershipHistory(vehicleID);
                Assert.NotNull(ownershipHistory);
                Assert.Equal(1, ownershipHistory.Rows.Count);

                // تعديل اللون وعدد الأسطوانات (CylindersCount بدون ليمت)
                byId.Color = "Black";
                byId.CylindersCount = 6;
                Assert.True(byId.Save());

                // إعادة قراءة من SQL للتأكد إن التعديل انحفظ وبقيت قيم المصنع ثابتة
                clsVehicle reloaded = clsVehicle.Find(vehicleID);
                Assert.NotNull(reloaded);
                Assert.Equal("Black", reloaded.Color);
                Assert.Equal(6, reloaded.CylindersCount);
                Assert.Equal(1600, reloaded.OriginalEngineCC);
            }
            finally
            {
                // تنظيف المركبة وسجلاتها الفرعية أولاً ثم المالك
                if (vehicleID > 0)
                    TestDbHelper.DeleteVehicleWithChildren(vehicleID);
                if (ownerID > 0)
                    TestDbHelper.DeleteRowById("People", "PersonID", ownerID);
            }
        }

        // =========================================================================
        // الاختبار 7: إثبات إغلاق ثغرة «تحرك خط الأساس» (Immutable Factory Baseline)
        // -------------------------------------------------------------------------
        // شو بساوي هاد الاختبار وليش هو أهم اختبار بالمركبات؟
        // بيحاكي الثغرة الحقيقية اللي كانت تصير لو عدّلنا المحرك مرتين ورا بعض:
        // 1. بيضيف سيارة بمحرك مصنعي 1600 CC (الحد الأعلى +25% هو 2000 CC).
        // 2. بيعدّل المحرك أول مرة لـ 2000 CC وبيحفظ ← لازم ينجح!
        // 3. بيعيد تحميل السيارة من SQL (كأنه سكّر الفورم وفتحه من جديد) ← لازم يلاقي
        //    السعة الحالية 2000، بس OriginalEngineCC لسا 1600 (جاية من FactoryEngineCC).
        // 4. بيحاول يعدّل المحرك مرة تانية لـ 2001 CC (زيادة 1 CC بس فوق حد المصنع، لكنها
        //    كانت رح تمر لو قارنا مع 2000!) ← لازم تنرفض بالواجهة وبـ Save() المباشر وتبقى 2000.
        // =========================================================================
        [Fact]
        public void Vehicle_FactoryBaseline_CumulativeEngineEdit_ShouldBlockSecondExceedingUpdate()
        {
            int countryID = TestDbHelper.GetFirstCountryID();
            int adminUserID = TestDbHelper.GetFirstActiveUserID();

            int ownerID = -1;
            int vehicleID = -1;

            try
            {
                clsPerson owner = TestDbHelper.CreateUniquePersonObject(countryID);
                Assert.True(owner.Save());
                ownerID = owner.PersonID;

                clsVehicle vehicle = TestDbHelper.CreateUniqueVehicleObject(ownerID, adminUserID, "Gasoline");
                vehicle.EngineCapacityCC = 1600;
                Assert.True(vehicle.Save());
                vehicleID = vehicle.VehicleID;

                // لازم OriginalEngineCC يتثبّت بالذاكرة مباشرة بعد _AddNewVehicle()
                Assert.Equal(1600, vehicle.OriginalEngineCC);

                // التعديل الأول: رفع السعة من 1600 إلى 2000 CC (+25% بالضبط)
                clsVehicle firstLoad = clsVehicle.Find(vehicleID);
                Assert.NotNull(firstLoad);
                Assert.Equal(1600, firstLoad.OriginalEngineCC);

                firstLoad.EngineCapacityCC = 2000;
                Assert.True(firstLoad.ValidateModificationLimits(out string firstError));
                Assert.True(string.IsNullOrEmpty(firstError));
                Assert.True(firstLoad.Save());

                // حتى بعد الحفظ بنفس الكائن، خط الأساس لازم يضل 1600 ما يتحرك لـ 2000
                Assert.Equal(1600, firstLoad.OriginalEngineCC);

                // محاكاة إغلاق الشاشة وإعادة فتح السيارة من قاعدة البيانات
                clsVehicle secondLoad = clsVehicle.Find(vehicleID);
                Assert.NotNull(secondLoad);
                Assert.Equal(2000, secondLoad.EngineCapacityCC);
                Assert.Equal(1600, secondLoad.OriginalEngineCC);

                // محاولة التعديل الثاني: 2001 CC (أعلى بـ 1 CC فقط من حد المصنع 2000)
                secondLoad.EngineCapacityCC = 2001;
                Assert.False(secondLoad.ValidateModificationLimits(out string secondError));
                Assert.False(string.IsNullOrWhiteSpace(secondError));
                Assert.Contains("1600", secondError);
                Assert.Contains("2000", secondError);

                // وحتى لو حدا استدعى Save() مباشرة متجاوزاً الواجهة ← لازم _UpdateVehicle ترفضه!
                Assert.False(secondLoad.Save());

                // التحقق النهائي من SQL إن القيمة المخزّنة ما تغيّرت وبقيت 2000
                clsVehicle finalReload = clsVehicle.Find(vehicleID);
                Assert.NotNull(finalReload);
                Assert.Equal(2000, finalReload.EngineCapacityCC);
                Assert.Equal(1600, finalReload.OriginalEngineCC);
            }
            finally
            {
                if (vehicleID > 0)
                    TestDbHelper.DeleteVehicleWithChildren(vehicleID);
                if (ownerID > 0)
                    TestDbHelper.DeleteRowById("People", "PersonID", ownerID);
            }
        }

        // =========================================================================
        // الاختبار 8: المركبة الكهربائية (صفر للمحرك والخزان) + حماية الوزن عند Save المباشر
        // -------------------------------------------------------------------------
        // شو بساوي هاد الاختبار وليش مهم؟
        // بيتحقق من شغلتين سوا على قاعدة بيانات حقيقية:
        // 1. السيارة الكهربائية بتقبل سعة محرك = 0 وخزان وقود = 0 وبترجع تتعدل ضمن الحدود.
        // 2. حتى لو عدّلنا وزنها أول مرة ضمن الحد (1800 -> 1900 Kg)، محاولة رفعه لـ 2161 Kg
        //    عن طريق Save() مباشرة (أعلى بـ 1 Kg من حد المصنع 2160) لازم تنرفض — يعني الحماية
        //    المزدوجة جوا _UpdateVehicle شغّالة وخط أساس الوزن ثابت وما تحرّك لـ 1900!
        // =========================================================================
        [Fact]
        public void Vehicle_Electric_AllowZeroEngineAndTank_BlockExcessWeightOnDirectSave()
        {
            int countryID = TestDbHelper.GetFirstCountryID();
            int adminUserID = TestDbHelper.GetFirstActiveUserID();

            int ownerID = -1;
            int vehicleID = -1;

            try
            {
                clsPerson owner = TestDbHelper.CreateUniquePersonObject(countryID);
                Assert.True(owner.Save());
                ownerID = owner.PersonID;

                clsVehicle ev = TestDbHelper.CreateUniqueVehicleObject(ownerID, adminUserID, "Electric");
                Assert.True(ev.Save());
                vehicleID = ev.VehicleID;

                // تعديل مسموح: زيادة الاستطاعة والعزم والوزن ضمن حدود المصنع مع بقاء المحرك والخزان = 0
                clsVehicle loadedEv = clsVehicle.Find(vehicleID);
                Assert.NotNull(loadedEv);
                Assert.Equal(0, loadedEv.EngineCapacityCC);
                Assert.Equal(0, loadedEv.FuelTankCapacityLiters);

                loadedEv.HorsepowerHP = 220;    // +10% (ضمن الحد 150 - 260)
                loadedEv.TorqueNm = 330;        // +10% (ضمن الحد 225 - 390)
                loadedEv.CurbWeightKg = 1900;   // +5.5% (ضمن الحد 1440 - 2160)
                Assert.True(loadedEv.Save());

                // إعادة تحميل ومحاولة تجاوز حد الوزن المصنعي مباشرة بـ Save() بدون ValidateModificationLimits
                clsVehicle afterValidUpdate = clsVehicle.Find(vehicleID);
                Assert.NotNull(afterValidUpdate);
                Assert.Equal(220, afterValidUpdate.HorsepowerHP);
                Assert.Equal(1900, afterValidUpdate.CurbWeightKg);
                Assert.Equal(1800, afterValidUpdate.OriginalCurbWeightKg);

                // 1800 * 1.20 = 2160 ← قيمة 2161 لازم تنرفض (مع إنها كانت رح تمر لو الأساس صار 1900!)
                afterValidUpdate.CurbWeightKg = 2161;
                Assert.False(afterValidUpdate.Save());

                // التأكد من SQL إن الوزن المخزّن بقي 1900
                clsVehicle finalEv = clsVehicle.Find(vehicleID);
                Assert.NotNull(finalEv);
                Assert.Equal(1900, finalEv.CurbWeightKg);
                Assert.Equal(0, finalEv.EngineCapacityCC);
                Assert.Equal(0, finalEv.FuelTankCapacityLiters);
            }
            finally
            {
                if (vehicleID > 0)
                    TestDbHelper.DeleteVehicleWithChildren(vehicleID);
                if (ownerID > 0)
                    TestDbHelper.DeleteRowById("People", "PersonID", ownerID);
            }
        }

        // =========================================================================
        // الاختبار 9: منع تكرار رقم اللوحة أو الشاصيه على مستوى قاعدة البيانات نفسها
        // -------------------------------------------------------------------------
        // شو بساوي هاد الاختبار وليش مهم؟
        // بيحاول يدخل مركبة ثانية بنفس PlateNumber وبعدين مركبة ثالثة بنفس ChassisNumber
        // مباشرة عن طريق Save() بدون ما يستدعي IsPlateNumberExist أو IsChassisNumberExist أولاً.
        // فايدته إثبات إن قيود UNIQUE في SQL Server نفسها بتحمي البيانات حتى لو أي شاشة
        // أو كود بالمستقبل نسي يفحص التكرار!
        // =========================================================================
        [Fact]
        public void Vehicle_DuplicatePlateAndChassis_DirectInsert_ShouldFailAtDbLayer()
        {
            int countryID = TestDbHelper.GetFirstCountryID();
            int adminUserID = TestDbHelper.GetFirstActiveUserID();

            int ownerID = -1;
            int vehicle1ID = -1;
            int dupPlateVehicleID = -1;
            int dupChassisVehicleID = -1;

            try
            {
                clsPerson owner = TestDbHelper.CreateUniquePersonObject(countryID);
                Assert.True(owner.Save());
                ownerID = owner.PersonID;

                clsVehicle original = TestDbHelper.CreateUniqueVehicleObject(ownerID, adminUserID, "Gasoline");
                Assert.True(original.Save());
                vehicle1ID = original.VehicleID;

                // محاولة إدخال نفس رقم اللوحة مباشرة (مع شاصيه مختلف)
                clsVehicle duplicatePlate = TestDbHelper.CreateUniqueVehicleObject(ownerID, adminUserID, "Gasoline");
                duplicatePlate.PlateNumber = original.PlateNumber;
                bool plateSaved = duplicatePlate.Save();
                dupPlateVehicleID = duplicatePlate.VehicleID; // لو نجح بالغلط حتى ننظّفه في finally
                Assert.False(plateSaved, "SQL Server must reject duplicate PlateNumber via UNIQUE constraint.");
                Assert.Equal(-1, duplicatePlate.VehicleID);

                // محاولة إدخال نفس رقم الشاصيه مباشرة (مع لوحة مختلفة)
                clsVehicle duplicateChassis = TestDbHelper.CreateUniqueVehicleObject(ownerID, adminUserID, "Gasoline");
                duplicateChassis.ChassisNumber = original.ChassisNumber;
                bool chassisSaved = duplicateChassis.Save();
                dupChassisVehicleID = duplicateChassis.VehicleID; // لو نجح بالغلط حتى ننظّفه في finally
                Assert.False(chassisSaved, "SQL Server must reject duplicate ChassisNumber via UNIQUE constraint.");
                Assert.Equal(-1, duplicateChassis.VehicleID);

                // التأكد إن المركبة الأصلية لسا سليمة
                clsVehicle reloaded = clsVehicle.Find(vehicle1ID);
                Assert.NotNull(reloaded);
                Assert.Equal(original.PlateNumber, reloaded.PlateNumber);
                Assert.Equal(original.ChassisNumber, reloaded.ChassisNumber);
            }
            finally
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
        // الاختبار 10: الفحص الفني الدوري وكشف التلاعب بعداد المسافات (Odometer Rollback)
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
            int countryID = TestDbHelper.GetFirstCountryID();
            int adminUserID = TestDbHelper.GetFirstActiveUserID();

            int ownerID = -1;
            int vehicleID = -1;

            try
            {
                clsPerson owner = TestDbHelper.CreateUniquePersonObject(countryID);
                Assert.True(owner.Save());
                ownerID = owner.PersonID;

                clsVehicle vehicle = TestDbHelper.CreateUniqueVehicleObject(ownerID, adminUserID, "Gasoline");
                Assert.True(vehicle.Save());
                vehicleID = vehicle.VehicleID;

                // قبل أي فحص فني
                Assert.False(clsTechnicalInspection.HasValidTechnicalInspection(vehicleID));
                Assert.Equal(0, clsTechnicalInspection.GetLastRecordedMileage(vehicleID));
                Assert.False(clsTechnicalInspection.IsOdometerTampered(vehicleID));

                // الفحص الأول: عداد 50,000 كم (سليم وساري لمدة سنة)
                clsTechnicalInspection insp1 = new clsTechnicalInspection
                {
                    VehicleID = vehicleID,
                    InspectionDate = DateTime.Now.AddMonths(-6),
                    ExpiryDate = DateTime.Now.AddMonths(6),
                    InspectionResult = true,
                    TestCenterName = "Integration Test Center",
                    PaidFees = 25m,
                    Mileage = 50000,
                    Notes = "First inspection",
                    CreatedByUserID = adminUserID
                };
                Assert.True(insp1.AddNew());
                Assert.False(insp1.IsMileageTampered);
                Assert.True(clsTechnicalInspection.HasValidTechnicalInspection(vehicleID));
                Assert.Equal(50000, clsTechnicalInspection.GetLastRecordedMileage(vehicleID));

                // الفحص الثاني: عداد أعلى 65,000 كم (تقدّم طبيعي)
                clsTechnicalInspection insp2 = new clsTechnicalInspection
                {
                    VehicleID = vehicleID,
                    InspectionDate = DateTime.Now.AddDays(-10),
                    ExpiryDate = DateTime.Now.AddYears(1),
                    InspectionResult = true,
                    TestCenterName = "Integration Test Center",
                    PaidFees = 25m,
                    Mileage = 65000,
                    Notes = "Normal mileage increase",
                    CreatedByUserID = adminUserID
                };
                Assert.True(insp2.AddNew());
                Assert.False(insp2.IsMileageTampered);
                Assert.False(clsTechnicalInspection.IsOdometerTampered(vehicleID));
                Assert.Equal(65000, clsTechnicalInspection.GetLastRecordedMileage(vehicleID));

                // الفحص الثالث: عداد أقل 40,000 كم (تلاعب / تنزيل عداد!)
                clsTechnicalInspection insp3 = new clsTechnicalInspection
                {
                    VehicleID = vehicleID,
                    InspectionDate = DateTime.Now,
                    ExpiryDate = DateTime.Now.AddYears(1),
                    InspectionResult = true,
                    TestCenterName = "Integration Test Center",
                    PaidFees = 25m,
                    Mileage = 40000,
                    Notes = "Simulated odometer rollback",
                    CreatedByUserID = adminUserID
                };
                Assert.True(insp3.AddNew());
                Assert.True(insp3.IsMileageTampered);
                Assert.True(clsTechnicalInspection.IsOdometerTampered(vehicleID));

                DataTable inspections = clsTechnicalInspection.GetVehicleInspections(vehicleID);
                Assert.NotNull(inspections);
                Assert.Equal(3, inspections.Rows.Count);
            }
            finally
            {
                if (vehicleID > 0)
                    TestDbHelper.DeleteVehicleWithChildren(vehicleID);
                if (ownerID > 0)
                    TestDbHelper.DeleteRowById("People", "PersonID", ownerID);
            }
        }
    }
}