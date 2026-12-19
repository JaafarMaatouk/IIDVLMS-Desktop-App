using DVLD_BussnessLayer;
using Xunit;

namespace IIDVLMS.UnitsTests.UnitTests
{
    public class VehicleModificationUnitTests
    {
        [Theory]
        [InlineData(1600, true)]  // الحد الأدنى -20%
        [InlineData(2500, true)]  // الحد الأعلى +25%
        [InlineData(1599, false)] // أقل من الحد المسموح بـ 1 CC
        [InlineData(2501, false)] // أعلى من الحد المسموح بـ 1 CC
        public void CheckModificationLimits_EngineCapacityBoundaries_ShouldEnforceRange(int newCC, bool expectedValid)
        {
            // Act 
            bool isValid = clsVehicle.CheckModificationLimits(
                "Gasoline",
                2000, newCC,
                200, 200,
                200, 200,
                50, 50,
                1500, 1500,
                out string error);

            // Assert
            Assert.Equal(expectedValid, isValid);
            if (expectedValid)
                Assert.True(string.IsNullOrEmpty(error));
            else
                Assert.False(string.IsNullOrEmpty(error));
        }

        [Theory]
        [InlineData(150, true)]  // -25%
        [InlineData(260, true)]  // +30%
        [InlineData(149, false)]
        [InlineData(261, false)]
        public void CheckModificationLimits_HorsepowerBoundaries_ShouldEnforceRange(int newHP, bool expectedValid)
        {
            // Act
            bool isValid = clsVehicle.CheckModificationLimits(
                "Gasoline",
                2000, 2000,
                200, newHP,
                200, 200,
                50, 50,
                1500, 1500,
                out string error);

            // Assert
            Assert.Equal(expectedValid, isValid);
        }
        // قوة عزم الدوران
        [Theory]
        [InlineData(150, true)]  // -25%
        [InlineData(260, true)]  // +30%
        [InlineData(149, false)]
        [InlineData(261, false)]
        public void CheckModificationLimits_TorqueBoundaries_ShouldEnforceRange(int newTorque, bool expectedValid)
        {
            // Act
            bool isValid = clsVehicle.CheckModificationLimits(
                "Gasoline",
                2000, 2000,
                200, 200,
                200, newTorque,
                50, 50,
                1500, 1500,
                out string error);

            // Assert
            Assert.Equal(expectedValid, isValid);
        }
        // سعة الوقود
        [Theory]
        [InlineData(40, true)]  // -20%
        [InlineData(60, true)]  // +20%
        [InlineData(39, false)]
        [InlineData(61, false)]
        public void CheckModificationLimits_FuelTankBoundaries_ShouldEnforceRange(int newTank, bool expectedValid)
        {
            // Act
            bool isValid = clsVehicle.CheckModificationLimits(
                "Gasoline",
                2000, 2000,
                200, 200,
                200, 200,
                50, newTank,
                1500, 1500,
                out string error);

            // Assert
            Assert.Equal(expectedValid, isValid);
        }

        [Theory]
        [InlineData(1200, true)]  // -20%
        [InlineData(1800, true)]  // +20%
        [InlineData(1199, false)]
        [InlineData(1801, false)]
        public void CheckModificationLimits_CurbWeightBoundaries_ShouldEnforceRange(int newWeight, bool expectedValid)
        {
            // Act
            bool isValid = clsVehicle.CheckModificationLimits(
                "Gasoline",
                2000, 2000,
                200, 200,
                200, 200,
                50, 50,
                1500, newWeight,
                out string error);

            // Assert
            Assert.Equal(expectedValid, isValid);
        }

        [Fact]
        public void CheckModificationLimits_ElectricVehicle_ShouldIgnoreEngineCCAndFuelTank()
        {
            // Act
            bool isValid = clsVehicle.CheckModificationLimits(
                "Electric",
                1600, 0,
                200, 220,
                300, 320,
                50, 0,
                1800, 1850,
                out string error);//errorMessage

            // Assert
            Assert.True(isValid);
            Assert.True(string.IsNullOrEmpty(error));
        }
    }
}