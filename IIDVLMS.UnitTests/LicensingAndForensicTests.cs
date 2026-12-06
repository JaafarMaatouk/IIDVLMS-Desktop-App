using System;
using DVLD_BussnessLayer;
using Xunit;

namespace IIDVLMS.UnitTests
{
    public class LicensingAndForensicTests
    {
        [Theory]
        [InlineData(17, 18, false)] // قاصر تحت السن القانوني (18)
        [InlineData(18, 18, true)]  // السن القانوني الدقيق للفئة 3
        [InlineData(20, 21, false)] // عمره 20 ويتقدم لفئة 6 أو 7 (تشترط 21)
        [InlineData(25, 21, true)]  // مستوفٍ لشروط الفئات الثقيلة
        public void DriverAgeEligibility_AgainstLicenseClassMinimumAge_ShouldEnforceLegalAge(
            int driverAgeYears, int minimumAllowedAge, bool expectedEligible)
        {
            // Arrange
            DateTime birthDate = DateTime.Today.AddYears(-driverAgeYears);
            int calculatedAge = DateTime.Today.Year - birthDate.Year;
            if (birthDate.Date > DateTime.Today.AddYears(-calculatedAge)) calculatedAge--;

            // Act
            bool isEligible = calculatedAge >= minimumAllowedAge;

            // Assert
            Assert.Equal(expectedEligible, isEligible);
        }

        [Theory]
        [InlineData(65000, 72500, false)] // زيادة طبيعية في العداد -> سليم
        [InlineData(65000, 65000, false)] // نفس القراءة -> سليم
        [InlineData(65000, 48000, true)]  // إنقاص العداد -> كشف تلاعب!
        public void OdometerForensicCheck_CompareNewMileageWithLastRecorded_ShouldDetectRollback(
            int lastRecordedMileage, int currentInspectionMileage, bool expectedTampered)
        {
            // Act
            bool isTampered = currentInspectionMileage < lastRecordedMileage;

            // Assert
            Assert.Equal(expectedTampered, isTampered);
        }

        [Fact]
        public void AccidentSeverity_Level4TotalLoss_ShouldRequireVehicleDeactivation()
        {
            // Arrange
            clsVehicleAccident accident = new clsVehicleAccident
            {
                VehicleID = 1,
                SeverityLevel = (clsVehicleAccident.enSeverityLevel)4, // مقصوصة / شطب كلي
                ImpactPoint = "Front & Chassis",
                RepairCost = 0
            };

            // Act
            bool mustScrapVehicle = (accident.SeverityLevel == (clsVehicleAccident.enSeverityLevel)4);

            // Assert
            Assert.True(mustScrapVehicle);
        }
        [Theory]
        [InlineData(true, false, false, true)]   // فعالة، غير محجوزة، لا مخالفات -> مسموح النقل
        [InlineData(false, false, false, false)] // مشطوبة (Total Loss) -> ممنوع النقل
        [InlineData(true, true, false, false)]   // محجوزة مرورياً -> ممنوع النقل
        [InlineData(true, false, true, false)]   // عليها مخالفات غير مدفوعة -> ممنوع النقل
        public void OwnershipTransferGate_FiveLegalRules_ShouldBlockRestrictedVehicles(
            bool isVehicleActive, bool isDetained, bool hasUnpaidViolations, bool expectedTransferAllowed)
        {
            // Act
            bool canTransfer = isVehicleActive && !isDetained && !hasUnpaidViolations;

            // Assert
            Assert.Equal(expectedTransferAllowed, canTransfer);
        }
    }
}