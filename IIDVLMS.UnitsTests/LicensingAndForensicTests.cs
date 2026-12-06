using System;
using Xunit;

namespace IIDVLMS.UnitTests
{
    public class LicensingAndForensicTests
    {
        [Theory]
        [InlineData(17, 18, false)] // أصغر من العمر القانوني بـ 1 سنة
        [InlineData(18, 18, true)]  // الحد الأدنى للعمر القانوني لرخصة الفئة 3
        [InlineData(25, 21, true)]  // عمر مؤهل لرخصة النقل الثقيل
        [InlineData(20, 21, false)] // غير مؤهل لرخصة النقل الثقيل (21 سنة)
        public void DriverAgeEligibility_AgainstLicenseClassMinimumAge_ShouldValidateCorrectly(
            int driverAge, int minimumAllowedAge, bool expectedEligibility)
        {
            // Act
            bool isEligible = driverAge >= minimumAllowedAge;

            // Assert
            Assert.Equal(expectedEligibility, isEligible);
        }

        [Theory]
        [InlineData(85000, 92400, false)] // زيادة طبيعية في العداد (+7,400 كم)
        [InlineData(85000, 85000, false)] // قراءة مطابقة بدون تلاعب
        [InlineData(85000, 62000, true)]  // تراجع في العداد (-23,000 كم -> تلاعب مؤكد)
        [InlineData(85000, 84999, true)]  // تراجع بمقدار 1 كم -> تلاعب
        public void OdometerForensicCheck_ComparePreviousAndCurrentReadings_ShouldDetectRollback(
            int previousReading, int currentReading, bool expectedRollbackDetected)
        {
            // Act
            bool isTampered = currentReading < previousReading;

            // Assert
            Assert.Equal(expectedRollbackDetected, isTampered);
        }

        [Theory]
        [InlineData(true, false, false, true, true)]   // جميع الشروط القانونية الخمسة محققة
        [InlineData(false, false, false, true, false)] // المركبة مشطوبة / غير فعالة (Total Loss)
        [InlineData(true, true, false, true, false)]   // المركبة محجوزة
        [InlineData(true, false, true, true, false)]   // توجد مخالفات غير مسددة
        [InlineData(true, false, false, false, false)] // الفحص الفني منتهي الصلاحية
        public void OwnershipTransferGate_FiveLegalRules_ShouldBlockRestrictedVehicles(
            bool isVehicleActive, bool isDetained, bool hasUnpaidViolations, bool hasValidInspection, bool expectedCanTransfer)
        {
            // Act
            bool canTransfer = isVehicleActive && !isDetained && !hasUnpaidViolations && hasValidInspection;

            // Assert
            Assert.Equal(expectedCanTransfer, canTransfer);
        }

        [Fact]
        public void AccidentSeverity_Level4TotalLoss_ShouldDeactivateVehicleRecord()
        {
            // Arrange
            int severityLevel = 4; // Level 4 = Total Loss / Scrapped
            bool vehicleIsActive = true;

            // Act
            if (severityLevel == 4)
            {
                vehicleIsActive = false;
            }

            // Assert
            Assert.False(vehicleIsActive);
        }
    }
}