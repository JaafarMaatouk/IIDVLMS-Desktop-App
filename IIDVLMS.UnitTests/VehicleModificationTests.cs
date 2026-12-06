using System;
using DVLD_BussnessLayer;
using Xunit;

namespace IIDVLMS.UnitTests
{
    public class VehicleModificationTests
    {
        // دالة مساعدة لإنشاء مركبة مسجلة في وضع التعديل (Update Mode) بمحرك 1600 CC
        private clsVehicle _CreateRegisteredSampleVehicle()
        {
            var ctor = typeof(clsVehicle).GetConstructor(
                System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance,
                null,
                new Type[]
                {
                    typeof(int), typeof(string), typeof(string), typeof(string), typeof(string),
                    typeof(int), typeof(string), typeof(string), typeof(int), typeof(int),
                    typeof(DateTime), typeof(bool), typeof(int),
                    typeof(string), typeof(int), typeof(int),
                    typeof(int), typeof(int), typeof(int), typeof(int),
                    typeof(string), typeof(string), typeof(int), typeof(int)
                },
                null);

            return (clsVehicle)ctor.Invoke(new object[]
            {
                1, "123456-DMS", "VIN1234567890", "Kia", "Cerato",
                2020, "Silver", "Gasoline", 3, 1,
                DateTime.Now, true, 1,
                "Sedan", 4, 5,
                1600, 4, 120, 160,
                "Automatic", "FWD", 55, 1350
            });
        }

        [Fact]
        public void NewVehicle_DefaultInitialization_ShouldHaveValidFactoryDefaults()
        {
            // Arrange & Act
            clsVehicle vehicle = new clsVehicle();

            // Assert
            Assert.Equal(clsVehicle.enMode.AddNew, vehicle.Mode);
            Assert.True(vehicle.IsActive);
            Assert.Equal(1600, vehicle.EngineCapacityCC);
            Assert.Equal("Sedan", vehicle.BodyType);
            Assert.Equal("Gasoline", vehicle.FuelType);
        }

        [Theory]
        [InlineData(1280)] // الحد الأدنى المسموح (-20%)
        [InlineData(1600)] // السعة الأصلية
        [InlineData(1800)] // ترقية قانونية (+12.5%)
        [InlineData(2000)] // الحد الأقصى المسموح (+25%)
        public void UpdateVehicle_EngineSwapWithinLegalLimits_ShouldReturnTrue(int newEngineCC)
        {
            // Arrange
            clsVehicle vehicle = _CreateRegisteredSampleVehicle();
            vehicle.EngineCapacityCC = newEngineCC;

            // Act
            bool isValid = vehicle.ValidateModificationLimits(out string error);

            // Assert
            Assert.True(isValid);
            Assert.Equal(string.Empty, error);
        }

        [Theory]
        [InlineData(1279)] // أقل من الحد الأدنى المسموح (-20%)
        [InlineData(2001)] // أعلى من الحد الأقصى المسموح (+25%)
        [InlineData(3500)] // محرك رياضي مخالف للمواصفات
        public void UpdateVehicle_EngineSwapExceedingLegalLimits_ShouldBlockModification(int illegalEngineCC)
        {
            // Arrange
            clsVehicle vehicle = _CreateRegisteredSampleVehicle();
            vehicle.EngineCapacityCC = illegalEngineCC;

            // Act
            bool isValid = vehicle.ValidateModificationLimits(out string error);

            // Assert
            Assert.False(isValid);
            Assert.Contains("Engine Capacity modification rejected", error);
        }

        [Fact]
        public void UpdateVehicle_HorsepowerExceeding30Percent_ShouldBeRejected()
        {
            // Arrange: الأصل 120 HP، الحد الأقصى 156 HP
            clsVehicle vehicle = _CreateRegisteredSampleVehicle();
            vehicle.HorsepowerHP = 180;

            // Act
            bool isValid = vehicle.ValidateModificationLimits(out string error);

            // Assert
            Assert.False(isValid);
            Assert.Contains("Horsepower modification exceeds", error);
        }

        [Fact]
        public void UpdateVehicle_TorqueExceeding30Percent_ShouldBeRejected()
        {
            // Arrange: الأصل 160 Nm، الحد الأقصى 208 Nm
            clsVehicle vehicle = _CreateRegisteredSampleVehicle();
            vehicle.TorqueNm = 230;

            // Act
            bool isValid = vehicle.ValidateModificationLimits(out string error);

            // Assert
            Assert.False(isValid);
            Assert.Contains("Torque modification exceeds", error);
        }

        [Fact]
        public void UpdateVehicle_FuelTankExceeding20Percent_ShouldBeRejected()
        {
            // Arrange: الأصل 55 لتر، الحد الأقصى 66 لتر
            clsVehicle vehicle = _CreateRegisteredSampleVehicle();
            vehicle.FuelTankCapacityLiters = 85;

            // Act
            bool isValid = vehicle.ValidateModificationLimits(out string error);

            // Assert
            Assert.False(isValid);
            Assert.Contains("Fuel Tank Capacity modification rejected", error);
        }

        [Fact]
        public void UpdateVehicle_CurbWeightExceeding20Percent_ShouldBeRejected()
        {
            // Arrange: الأصل 1350 كغ، الحد الأقصى 1620 كغ
            clsVehicle vehicle = _CreateRegisteredSampleVehicle();
            vehicle.CurbWeightKg = 1900;

            // Act
            bool isValid = vehicle.ValidateModificationLimits(out string error);

            // Assert
            Assert.False(isValid);
            Assert.Contains("Curb Weight change exceeds", error);
        }

        [Fact]
        public void UpdateVehicle_ElectricConversion_ShouldBypassCombustionEngineAndTankLimits()
        {
            // Arrange
            clsVehicle vehicle = _CreateRegisteredSampleVehicle();
            vehicle.FuelType = "Electric";
            vehicle.EngineCapacityCC = 0;
            vehicle.FuelTankCapacityLiters = 0;

            // Act
            bool isValid = vehicle.ValidateModificationLimits(out string error);

            // Assert
            Assert.True(isValid);
            Assert.Empty(error);
        }
    }
}