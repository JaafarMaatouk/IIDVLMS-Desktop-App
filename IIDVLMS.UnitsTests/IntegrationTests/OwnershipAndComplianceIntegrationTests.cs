using System;
using System.Collections.Generic;
using System.Linq;
using DVLD_BussnessLayer;
using Xunit;

namespace IIDVLMS.UnitsTests.IntegrationTests
{
    [Collection("DatabaseTests")]
    public class OwnershipAndComplianceIntegrationTests
    {
        public OwnershipAndComplianceIntegrationTests()
        {
            // يُنفّذ قبل كل اختبار للتأكد إننا متصلين بقاعدة الاختبار IIDVLMS_TestDB فقط
            TestDbGuard.EnsureUsingTestDatabase();
        }

        // دالة مساعدة لإضافة فحص فني ساري المفعول لمدة سنة للمركبة الاختبارية
        private static void AddValidInspection(int vehicleID, int adminUserID, int mileage = 30000)
        {
            clsTechnicalInspection inspection = new clsTechnicalInspection
            {
                VehicleID = vehicleID,
                InspectionDate = DateTime.Now,
                ExpiryDate = DateTime.Now.AddYears(1),
                InspectionResult = true,
                TestCenterName = "Integration Compliance Center",
                PaidFees = 30m,
                Mileage = mileage,
                Notes = "Valid inspection for ownership transfer test",
                CreatedByUserID = adminUserID
            };

            Assert.True(inspection.AddNew());
        }

        // =========================================================================
        // الاختبار 11: رفض نقل الملكية لمركبة غير موجودة أو لنفس المالك الحالي
        // -------------------------------------------------------------------------
        // شو بساوي هاد الاختبار وليش مهم؟
        // بيجمع ويقوّي الاختبارين القدامى ببيانات معزولة:
        // 1. بيفحص إن مركبة وهمية (-999) بترجّع قائمة أخطاء وما بينهار النظام.
        // 2. بينشئ مركبة ومالك A، وبيحاول ينقل ملكيتها لنفس المالك A ← لازم تنرفض
        //    بسبب «القيد الأول»، وبعدين بيعيد قراءة المركبة من SQL ليثبت إن المالك ما تغيّر.
        // =========================================================================
        [Fact]
        public void OwnershipTransfer_NonExistentOrSameOwner_ShouldBlockWithoutChangingDb()
        {
            // حالة 1: مركبة غير موجودة
            List<string> missingErrors = clsVehicleOwnership.ValidateOwnershipTransfer(-999, -999);
            Assert.NotEmpty(missingErrors);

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

                // حالة 2: المشتري هو نفس المالك الحالي
                bool transferred = clsVehicleOwnership.TransferOwnership(
                    vehicleID,
                    ownerID,
                    1000m,
                    "Blocked same-owner transfer",
                    adminUserID,
                    out string message);

                Assert.False(transferred);
                Assert.Contains("القيد الأول", message);

                clsVehicle reloaded = clsVehicle.Find(vehicleID);
                Assert.NotNull(reloaded);
                Assert.Equal(ownerID, reloaded.CurrentOwnerPersonID);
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
        // الاختبار 12: دورة نقل الملكية الناجحة + فحص القيدين الرابع والخامس + سجل المركبة
        // -------------------------------------------------------------------------
        // شو بساوي هاد الاختبار وليش مهم؟
        // بيربط 4 وحدات سوا (Vehicles, Inspections, Licenses, VehicleHistory):
        // 1. بالبداية المركبة بدون فحص والمشتري بدون رخصة ← بيتأكد إن القيود الرابع والخامس
        //    بيظهروا سوا ضمن ValidateOwnershipTransfer.
        // 2. بيضيف فحص فني ساري ← لسا النقل مرفوض بسبب القيد الخامس (المشتري بلا رخصة).
        // 3. بيصدر للمشتري رخصة فئة 3 ← clsVehicleHistory بيقول IsReadyForSale == true.
        // 4. بينفّذ TransferOwnership ← لازم تنجح، ويتغيّر المالك في SQL، ويزيد عدد الملاك لـ 2
        //    وعدد المبيعات لـ 1 في clsVehicleHistory.
        // =========================================================================
        [Fact]
        public void OwnershipTransfer_ValidTransferAfterChecks_ShouldUpdateOwnerAndVehicleHistory()
        {
            int countryID = TestDbHelper.GetFirstCountryID();
            int adminUserID = TestDbHelper.GetFirstActiveUserID();

            int ownerID = -1;
            int vehicleID = -1;
            QualifiedBuyerFixture buyer = null;

            try
            {
                clsPerson owner = TestDbHelper.CreateUniquePersonObject(countryID);
                Assert.True(owner.Save());
                ownerID = owner.PersonID;

                clsVehicle vehicle = TestDbHelper.CreateUniqueVehicleObject(ownerID, adminUserID, "Gasoline");
                Assert.True(vehicle.Save());
                vehicleID = vehicle.VehicleID;

                // مشتري بدون رخصة بالبداية
                buyer = TestDbHelper.CreateBuyer(countryID, adminUserID, vehicle.RequiredLicenseClassID, withValidLicense: false);

                // فحص أولي: لازم ينرفض للسببين معاً (لا يوجد فحص فني + المشتري بلا رخصة)
                List<string> initialErrors = clsVehicleOwnership.ValidateOwnershipTransfer(vehicleID, buyer.PersonID);
                Assert.True(initialErrors.Any(e => e.Contains("القيد الرابع")));
                Assert.True(initialErrors.Any(e => e.Contains("القيد الخامس")));

                // إضافة فحص فني ساري المفعول ← لازم يضل النقل محجوباً بسبب القيد الخامس فقط
                AddValidInspection(vehicleID, adminUserID);

                clsVehicleHistory historyBeforeSale = clsVehicleHistory.GetFullHistoryByPlateNumber(vehicle.PlateNumber);
                Assert.NotNull(historyBeforeSale);
                Assert.True(historyBeforeSale.HasValidInspection);
                Assert.True(historyBeforeSale.IsReadyForSale);
                Assert.Equal(1, historyBeforeSale.TotalOwnersCount);
                Assert.Equal(0, historyBeforeSale.TotalSalesCount);

                bool blockedNoLicense = clsVehicleOwnership.TransferOwnership(
                    vehicleID, buyer.PersonID, 15000m, "Blocked - no buyer license", adminUserID, out string noLicenseMsg);
                Assert.False(blockedNoLicense);
                Assert.Contains("القيد الخامس", noLicenseMsg);

                // إصدار رخصة فئة 3 للمشتري ← هلأ كل الشروط الخمسة متحققة
                TestDbHelper.IssueValidLicenseForFixture(buyer, adminUserID, vehicle.RequiredLicenseClassID);

                bool transferred = clsVehicleOwnership.TransferOwnership(
                    vehicleID, buyer.PersonID, 15000m, "Valid integration transfer", adminUserID, out string successMsg);
                Assert.True(transferred, successMsg);

                // إعادة القراءة من SQL للتحقق من تحديث المالك وسجل المركبة الكامل معاً
                clsVehicle reloadedVehicle = clsVehicle.Find(vehicleID);
                Assert.NotNull(reloadedVehicle);
                Assert.Equal(buyer.PersonID, reloadedVehicle.CurrentOwnerPersonID);

                clsVehicleHistory historyAfterSale = clsVehicleHistory.GetFullHistoryByVehicleID(vehicleID);
                Assert.NotNull(historyAfterSale);
                Assert.Equal(2, historyAfterSale.TotalOwnersCount);
                Assert.Equal(1, historyAfterSale.TotalSalesCount);
                Assert.Equal(2, historyAfterSale.OwnershipHistoryTable.Rows.Count);
            }
            finally
            {
                if (vehicleID > 0)
                    TestDbHelper.DeleteVehicleWithChildren(vehicleID);
                TestDbHelper.CleanupBuyerFixture(buyer);
                if (ownerID > 0)
                    TestDbHelper.DeleteRowById("People", "PersonID", ownerID);
            }
        }

        // =========================================================================
        // الاختبار 13: حجز المركبة يمنع نقل الملكية حتى فك الحجز (ومنع الحجز المزدوج)
        // -------------------------------------------------------------------------
        // شو بساوي هاد الاختبار وليش مهم؟
        // بيختبر انتقال الحالة (State Transition) بين clsDetainedVehicle و clsVehicleOwnership:
        // 1. بيجهّز مركبة صالحة ومشتري مؤهّل، وبيحجز المركبة ← بيتأكد إن حجزها مرة ثانية مرفوض.
        // 2. بيتأكد إن clsVehicleHistory بيظهرها محجوزة وغير جاهزة للبيع.
        // 3. بيحاول ينقل الملكية ← لازم تنرفض بسبب «القيد الثاني» ويبقى المالك نفسه.
        // 4. بيفك الحجز ← بيعيد محاولة النقل ← لازم تنجح ويتحدّث المالك في SQL.
        // =========================================================================
        [Fact]
        public void OwnershipTransfer_DetainedVehicle_ShouldBlockUntilReleasedAndPreventDoubleDetain()
        {
            int countryID = TestDbHelper.GetFirstCountryID();
            int adminUserID = TestDbHelper.GetFirstActiveUserID();

            int ownerID = -1;
            int vehicleID = -1;
            QualifiedBuyerFixture buyer = null;

            try
            {
                clsPerson owner = TestDbHelper.CreateUniquePersonObject(countryID);
                Assert.True(owner.Save());
                ownerID = owner.PersonID;

                clsVehicle vehicle = TestDbHelper.CreateUniqueVehicleObject(ownerID, adminUserID, "Gasoline");
                Assert.True(vehicle.Save());
                vehicleID = vehicle.VehicleID;

                AddValidInspection(vehicleID, adminUserID);
                buyer = TestDbHelper.CreateBuyer(countryID, adminUserID, vehicle.RequiredLicenseClassID, withValidLicense: true);

                // حجز المركبة
                clsDetainedVehicle detain = new clsDetainedVehicle
                {
                    VehicleID = vehicleID,
                    DetainDate = DateTime.Now,
                    DetainReason = "Integration Test Impound",
                    FineFees = 200m,
                    DetainedByUserID = adminUserID,
                    Notes = "Testing detain block"
                };
                Assert.True(detain.Detain());
                Assert.True(clsDetainedVehicle.IsVehicleDetained(vehicleID));
                Assert.Equal(detain.DetainID, clsDetainedVehicle.GetActiveDetainID(vehicleID));

                // التأكد إن النظام بيمنع حجز نفس المركبة مرتين بنفس الوقت
                clsDetainedVehicle secondDetain = new clsDetainedVehicle
                {
                    VehicleID = vehicleID,
                    DetainDate = DateTime.Now,
                    DetainReason = "Duplicate impound attempt",
                    FineFees = 100m,
                    DetainedByUserID = adminUserID
                };
                Assert.False(secondDetain.Detain());

                // التأكد من حالة السجل الكامل أثناء الحجز
                clsVehicleHistory detainedHistory = clsVehicleHistory.GetFullHistoryByVehicleID(vehicleID);
                Assert.NotNull(detainedHistory);
                Assert.True(detainedHistory.IsCurrentlyDetained);
                Assert.Equal(1, detainedHistory.TotalDetentionsCount);
                Assert.False(detainedHistory.IsReadyForSale);

                // محاولة نقل الملكية أثناء الحجز ← لازم تنرفض
                bool blockedTransfer = clsVehicleOwnership.TransferOwnership(
                    vehicleID, buyer.PersonID, 12000m, "Blocked while detained", adminUserID, out string blockedMsg);
                Assert.False(blockedTransfer);
                Assert.Contains("القيد الثاني", blockedMsg);

                clsVehicle stillOwnerA = clsVehicle.Find(vehicleID);
                Assert.NotNull(stillOwnerA);
                Assert.Equal(ownerID, stillOwnerA.CurrentOwnerPersonID);

                // فك الحجز وإعادة محاولة النقل ← لازم تنجح هلأ
                Assert.True(clsDetainedVehicle.ReleaseVehicleByVehicleID(vehicleID, adminUserID));
                Assert.False(clsDetainedVehicle.IsVehicleDetained(vehicleID));

                bool releasedTransfer = clsVehicleOwnership.TransferOwnership(
                    vehicleID, buyer.PersonID, 12000m, "Allowed after release", adminUserID, out string releasedMsg);
                Assert.True(releasedTransfer, releasedMsg);

                clsVehicle afterTransfer = clsVehicle.Find(vehicleID);
                Assert.NotNull(afterTransfer);
                Assert.Equal(buyer.PersonID, afterTransfer.CurrentOwnerPersonID);

                clsVehicleHistory finalHistory = clsVehicleHistory.GetFullHistoryByVehicleID(vehicleID);
                Assert.NotNull(finalHistory);
                Assert.False(finalHistory.IsCurrentlyDetained);
                Assert.Equal(1, finalHistory.TotalDetentionsCount);
            }
            finally
            {
                if (vehicleID > 0)
                    TestDbHelper.DeleteVehicleWithChildren(vehicleID);
                TestDbHelper.CleanupBuyerFixture(buyer);
                if (ownerID > 0)
                    TestDbHelper.DeleteRowById("People", "PersonID", ownerID);
            }
        }

        // =========================================================================
        // الاختبار 14: المخالفات غير المسددة تمنع نقل الملكية حتى التسديد وتُحسب بالسجل الكامل
        // -------------------------------------------------------------------------
        // شو بساوي هاد الاختبار وليش مهم؟
        // بيربط clsTrafficViolation مع clsVehicleHistory و clsVehicleOwnership:
        // 1. بيسجّل مخالفة غير مسددة بقيمة 250 ← بيتأكد إن السجل الكامل بيحسبها كـ Unpaid.
        // 2. بيحاول نقل الملكية ← لازم تنرفض بسبب «القيد الثالث».
        // 3. بيسدّد المخالفة ← بيتأكد إن المبلغ انتقل من UnpaidFines إلى PaidFines
        //    وإن المركبة صارت جاهزة للبيع (IsReadyForSale == true).
        // 4. بينفّذ نقل الملكية ← لازم ينجح ويتغيّر المالك في SQL.
        // =========================================================================
        [Fact]
        public void OwnershipTransfer_UnpaidViolation_ShouldBlockUntilPaidAndUpdateHistoryStats()
        {
            int countryID = TestDbHelper.GetFirstCountryID();
            int adminUserID = TestDbHelper.GetFirstActiveUserID();

            int ownerID = -1;
            int vehicleID = -1;
            QualifiedBuyerFixture buyer = null;

            try
            {
                clsPerson owner = TestDbHelper.CreateUniquePersonObject(countryID);
                Assert.True(owner.Save());
                ownerID = owner.PersonID;

                clsVehicle vehicle = TestDbHelper.CreateUniqueVehicleObject(ownerID, adminUserID, "Gasoline");
                Assert.True(vehicle.Save());
                vehicleID = vehicle.VehicleID;

                AddValidInspection(vehicleID, adminUserID);
                buyer = TestDbHelper.CreateBuyer(countryID, adminUserID, vehicle.RequiredLicenseClassID, withValidLicense: true);

                // تسجيل مخالفة غير مسددة بقيمة 250
                clsTrafficViolation violation = new clsTrafficViolation
                {
                    VehicleID = vehicleID,
                    DriverID = null,
                    ViolationDate = DateTime.Now,
                    ViolationType = "Speeding",
                    Location = "Integration Test Road",
                    FineAmount = 250m,
                    Notes = "Unpaid violation blocking transfer",
                    CreatedByUserID = adminUserID
                };
                Assert.True(violation.AddNew());
                Assert.True(violation.ViolationID > 0);
                Assert.True(clsTrafficViolation.HasUnpaidViolations(vehicleID));

                // التحقق من ملخص المخالفات بالسجل الكامل قبل التسديد
                clsVehicleHistory unpaidHistory = clsVehicleHistory.GetFullHistoryByVehicleID(vehicleID);
                Assert.NotNull(unpaidHistory);
                Assert.Equal(1, unpaidHistory.TotalViolationsCount);
                Assert.Equal(1, unpaidHistory.UnpaidViolationsCount);
                Assert.Equal(0, unpaidHistory.PaidViolationsCount);
                Assert.Equal(250m, unpaidHistory.TotalUnpaidFines);
                Assert.False(unpaidHistory.IsReadyForSale);

                // محاولة نقل الملكية مع مخالفة غير مسددة ← لازم تنرفض
                bool blocked = clsVehicleOwnership.TransferOwnership(
                    vehicleID, buyer.PersonID, 14000m, "Blocked unpaid violation", adminUserID, out string blockedMsg);
                Assert.False(blocked);
                Assert.Contains("القيد الثالث", blockedMsg);

                // تسديد المخالفة والتحقق من انتقال المبلغ للمسدّد بالسجل الكامل
                Assert.True(clsTrafficViolation.PayViolation(violation.ViolationID));
                Assert.False(clsTrafficViolation.HasUnpaidViolations(vehicleID));

                clsVehicleHistory paidHistory = clsVehicleHistory.GetFullHistoryByVehicleID(vehicleID);
                Assert.NotNull(paidHistory);
                Assert.Equal(0, paidHistory.UnpaidViolationsCount);
                Assert.Equal(1, paidHistory.PaidViolationsCount);
                Assert.Equal(0m, paidHistory.TotalUnpaidFines);
                Assert.Equal(250m, paidHistory.TotalPaidFines);
                Assert.True(paidHistory.IsReadyForSale);

                // إعادة محاولة النقل بعد التسديد ← لازم تنجح
                bool allowed = clsVehicleOwnership.TransferOwnership(
                    vehicleID, buyer.PersonID, 14000m, "Allowed after paying violation", adminUserID, out string allowedMsg);
                Assert.True(allowed, allowedMsg);

                clsVehicle afterTransfer = clsVehicle.Find(vehicleID);
                Assert.NotNull(afterTransfer);
                Assert.Equal(buyer.PersonID, afterTransfer.CurrentOwnerPersonID);
            }
            finally
            {
                if (vehicleID > 0)
                    TestDbHelper.DeleteVehicleWithChildren(vehicleID);
                TestDbHelper.CleanupBuyerFixture(buyer);
                if (ownerID > 0)
                    TestDbHelper.DeleteRowById("People", "PersonID", ownerID);
            }
        }

        // =========================================================================
        // الاختبار 15: حادث الشطب الكلي (TotalLoss) يعطّل المركبة ويمنع نقل ملكيتها
        // -------------------------------------------------------------------------
        // شو بساوي هاد الاختبار وليش مهم؟
        // بيربط 4 وحدات سوا (Accidents, Vehicles, VehicleHistory, OwnershipTransfer):
        // 1. بيسجّل حادث بسيط (Minor) ← لازم تضل المركبة فعّالة (IsActive == true) والعداد = 1.
        // 2. بيسجّل حادث شطب كلي (TotalLoss) ← لازم clsVehicleAccident.AddNew() تحوّل
        //    المركبة تلقائياً إلى غير فعالة (IsActive == false) في SQL ويصير العداد = 2.
        //    (وبنفس الوقت بيثبت توافق التعديل التلقائي مع أعمدة Factory* الجديدة!)
        // 3. بيحاول نقل ملكيتها لمشتري مؤهّل ← لازم ينرفض بسبب «القيد الثاني» وتبقى موقوفة.
        // =========================================================================
        [Fact]
        public void VehicleAccident_TotalLoss_ShouldDeactivateVehicleAndBlockTransfer()
        {
            int countryID = TestDbHelper.GetFirstCountryID();
            int adminUserID = TestDbHelper.GetFirstActiveUserID();

            int ownerID = -1;
            int vehicleID = -1;
            QualifiedBuyerFixture buyer = null;

            try
            {
                clsPerson owner = TestDbHelper.CreateUniquePersonObject(countryID);
                Assert.True(owner.Save());
                ownerID = owner.PersonID;

                clsVehicle vehicle = TestDbHelper.CreateUniqueVehicleObject(ownerID, adminUserID, "Gasoline");
                Assert.True(vehicle.Save());
                vehicleID = vehicle.VehicleID;

                AddValidInspection(vehicleID, adminUserID);
                buyer = TestDbHelper.CreateBuyer(countryID, adminUserID, vehicle.RequiredLicenseClassID, withValidLicense: true);

                // الحادث الأول: بسيط (Minor) ← المركبة بتضل فعّالة
                clsVehicleAccident minor = new clsVehicleAccident
                {
                    VehicleID = vehicleID,
                    DriverID = null,
                    AccidentDate = DateTime.Now.AddDays(-5),
                    Location = "Test Intersection",
                    ImpactPoint = "Rear",
                    SeverityLevel = clsVehicleAccident.enSeverityLevel.Minor,
                    RepairCost = 150m,
                    PoliceReportNo = "PR-" + TestDbHelper.CreateUniqueTag(8),
                    Description = "Minor bumper scratch",
                    CreatedByUserID = adminUserID
                };
                Assert.True(minor.AddNew());
                Assert.Equal(1, clsVehicleAccident.GetAccidentsCount(vehicleID));
                Assert.True(clsVehicle.Find(vehicleID).IsActive);

                // الحادث الثاني: شطب كلي (TotalLoss) ← لازم يعطّل المركبة تلقائياً في SQL
                clsVehicleAccident totalLoss = new clsVehicleAccident
                {
                    VehicleID = vehicleID,
                    DriverID = null,
                    AccidentDate = DateTime.Now,
                    Location = "Test Highway",
                    ImpactPoint = "Front",
                    SeverityLevel = clsVehicleAccident.enSeverityLevel.TotalLoss,
                    RepairCost = 0m,
                    PoliceReportNo = "PR-" + TestDbHelper.CreateUniqueTag(8),
                    Description = "Simulated total loss crash",
                    CreatedByUserID = adminUserID
                };
                Assert.True(totalLoss.AddNew());
                Assert.Equal(2, clsVehicleAccident.GetAccidentsCount(vehicleID));
                Assert.Equal(2, clsVehicleAccident.GetVehicleAccidents(vehicleID).Rows.Count);

                clsVehicle deactivatedVehicle = clsVehicle.Find(vehicleID);
                Assert.NotNull(deactivatedVehicle);
                Assert.False(deactivatedVehicle.IsActive);

                // التأكد إن السجل الكامل صار يعتبرها غير جاهزة للبيع
                clsVehicleHistory historyAfterCrash = clsVehicleHistory.GetFullHistoryByVehicleID(vehicleID);
                Assert.NotNull(historyAfterCrash);
                Assert.False(historyAfterCrash.IsReadyForSale);
                Assert.NotEmpty(historyAfterCrash.BlockingIssues);

                // محاولة نقل الملكية بعد الشطب الكلي ← لازم تنرفض وتبقى المركبة غير فعالة ومملوكة للمالك A
                bool blocked = clsVehicleOwnership.TransferOwnership(
                    vehicleID, buyer.PersonID, 5000m, "Blocked after total loss", adminUserID, out string blockedMsg);
                Assert.False(blocked);
                Assert.Contains("القيد الثاني", blockedMsg);

                clsVehicle finalCheck = clsVehicle.Find(vehicleID);
                Assert.NotNull(finalCheck);
                Assert.False(finalCheck.IsActive);
                Assert.Equal(ownerID, finalCheck.CurrentOwnerPersonID);
            }
            finally
            {
                if (vehicleID > 0)
                    TestDbHelper.DeleteVehicleWithChildren(vehicleID);
                TestDbHelper.CleanupBuyerFixture(buyer);
                if (ownerID > 0)
                    TestDbHelper.DeleteRowById("People", "PersonID", ownerID);
            }
        }
    }
}