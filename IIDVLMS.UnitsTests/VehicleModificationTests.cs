using System;
using Xunit;
using DVLD_BussnessLayer;

namespace IIDVLMS.UnitTests
{
    public class VehicleModificationTests
    {
        [Fact]
        public void NewVehicle_DefaultInitialization_ShouldHaveValidDefaults()
        {
            // Arrange & Act
            clsVehicle vehicle = new clsVehicle();

            // Assert
            Assert.Equal(-1, vehicle.VehicleID);
            Assert.Equal(string.Empty, vehicle.PlateNumber);
            Assert.True(vehicle.IsActive);
        }

        [Theory]
        [InlineData(1280)] // الحد الأدنى المسموح (-20% من 1600)
        [InlineData(1600)] // السعة الأصلية بدون تعديل
        [InlineData(1800)] // زيادة ضمن الحد المسموح (+12.5%)
        [InlineData(2000)] // الحد الأقصى المسموح (+25% من 1600)
        public void ValidateEngineCapacityModification_WithinLegalLimits_ShouldReturnTrue(int newEngineCC)
        {
            // Arrange
            int originalEngineCC = 1600;
            double minAllowed = originalEngineCC * 0.80; // -20%
            double maxAllowed = originalEngineCC * 1.25; // +25%

            // Act
            bool isLegal = (newEngineCC >= minAllowed && newEngineCC <= maxAllowed);

            // Assert
            Assert.True(isLegal);
        }

        [Theory]
        [InlineData(1279)] // أقل من الحد الأدنى المسموح بـ 1cc
        [InlineData(2001)] // أعلى من الحد الأقصى المسموح بـ 1cc
        [InlineData(3500)] // تعديل جوهري غير قانوني
        public void ValidateEngineCapacityModification_OutsideLegalLimits_ShouldReturnFalse(int newEngineCC)
        {
            // Arrange
            int originalEngineCC = 1600;
            double minAllowed = originalEngineCC * 0.80;
            double maxAllowed = originalEngineCC * 1.25;

            // Act
            bool isLegal = (newEngineCC >= minAllowed && newEngineCC <= maxAllowed);

            // Assert
            Assert.False(isLegal);
        }

        [Fact]
        public void ValidateHorsepowerAndTorque_WithinLegalRange_ShouldReturnTrue()
        {
            // Arrange (الحد المسموح: -25% إلى +30%)
            int originalHP = 120;
            int modifiedHP = 156; // +30% بالضبط

            int originalTorque = 200;
            int modifiedTorque = 150; // -25% بالضبط

            // Act
            bool isHpValid = (modifiedHP >= originalHP * 0.75 && modifiedHP <= originalHP * 1.30);
            bool isTorqueValid = (modifiedTorque >= originalTorque * 0.75 && modifiedTorque <= originalTorque * 1.30);

            // Assert
            Assert.True(isHpValid);
            Assert.True(isTorqueValid);
        }

        [Fact]
        public void ValidateHorsepower_ExceedingPlus30Percent_ShouldReturnFalse()
        {
            // Arrange
            int originalHP = 120;
            int illegalHP = 157; // يتجاوز +30%

            // Act
            bool isHpValid = (illegalHP >= originalHP * 0.75 && illegalHP <= originalHP * 1.30);

            // Assert
            Assert.False(isHpValid);
        }

        [Fact]
        public void ValidateFuelConsumptionAndWeight_WithinPlusMinus20Percent_ShouldReturnTrue()
        {
            // Arrange (الحد المسموح: ±20%)
            decimal originalFuel = 7.5m;
            decimal modifiedFuel = 9.0m; // +20%

            int originalWeight = 1300;
            int modifiedWeight = 1040; // -20%

            // Act
            bool isFuelValid = (modifiedFuel >= originalFuel * 0.80m && modifiedFuel <= originalFuel * 1.20m);
            bool isWeightValid = (modifiedWeight >= originalWeight * 0.80 && modifiedWeight <= originalWeight * 1.20);

            // Assert
            Assert.True(isFuelValid);
            Assert.True(isWeightValid);
        }

        [Fact]
        public void ValidateCurbWeight_Exceeding20PercentDrop_ShouldReturnFalse()
        {
            // Arrange
            int originalWeight = 1300;
            int illegalWeight = 1039; // نقص يتجاوز 20%

            // Act
            bool isWeightValid = (illegalWeight >= originalWeight * 0.80 && illegalWeight <= originalWeight * 1.20);

            // Assert
            Assert.False(isWeightValid);
        }

        [Fact]
        public void EngineSwapTracking_DifferentEngineNumber_ShouldBeDetected()
        {
            // Arrange
            string registeredEngineNumber = "G4FG-982341";
            string inspectedEngineNumber = "G4FG-110022";

            // Act
            bool isEngineSwapped = !string.Equals(registeredEngineNumber, inspectedEngineNumber, StringComparison.OrdinalIgnoreCase);

            // Assert
            Assert.True(isEngineSwapped);
        }
    }
}