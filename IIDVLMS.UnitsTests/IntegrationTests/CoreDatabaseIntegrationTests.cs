using System;
using System.Collections.Generic;
using System.Data;
using DVLD_BussnessLayer;
using Xunit;

namespace IIDVLMS.UnitsTests.IntegrationTests
{
    [Collection("DatabaseTests")]
    public class CoreDatabaseIntegrationTests
    {
        public CoreDatabaseIntegrationTests()
        {
            TestDbGuard.EnsureUsingTestDatabase();
        }

        [Fact]
        public void LicenseClasses_GetAllAndFindByIDAndName_ShouldMatch()
        {
            // Act
            DataTable dt = clsLicenseClass.GetAllLicenseClasses();
            clsLicenseClass byId = clsLicenseClass.Find(3);

            // Assert
            Assert.NotNull(dt);
            Assert.True(dt.Rows.Count > 0);
            Assert.NotNull(byId);
            Assert.Equal(3, byId.LicenseClassID);

            clsLicenseClass byName = clsLicenseClass.Find(byId.ClassName);
            Assert.NotNull(byName);
            Assert.Equal(byId.LicenseClassID, byName.LicenseClassID);
            Assert.Null(clsLicenseClass.Find(-999));
        }

        [Fact]
        public void Users_RealDbQueriesAndInvalidLogin_ShouldBehaveCorrectly()
        {
            // Act
            DataTable dt = clsUser.GetAllUsers();
            clsUser invalidLogin = clsUser.FindByUsernameAndPassword("NON_EXISTENT_TEST_USER", "WrongPass#123");
            bool exists = clsUser.isUserExist("NON_EXISTENT_TEST_USER");

            // Assert
            Assert.NotNull(dt);
            Assert.True(dt.Rows.Count > 0);
            Assert.Null(invalidLogin);
            Assert.False(exists);
        }

        [Fact]
        public void Vehicles_FindByIdPlateChassisAndDuplicateCheck_ShouldBeConsistent()
        {
            // Arrange
            DataTable dt = clsVehicle.GetAllVehicles();
            Assert.NotNull(dt);
            Assert.True(dt.Rows.Count > 0, "IIDVLMS_TestDB must contain at least one vehicle.");

            int vehicleID = Convert.ToInt32(dt.Rows[0]["VehicleID"]);

            // Act
            clsVehicle byId = clsVehicle.Find(vehicleID);
            Assert.NotNull(byId);

            clsVehicle byPlate = clsVehicle.FindByPlateNumber(byId.PlateNumber);
            clsVehicle byChassis = clsVehicle.FindByChassisNumber(byId.ChassisNumber);

            // Assert
            Assert.NotNull(byPlate);
            Assert.NotNull(byChassis);
            Assert.Equal(byId.VehicleID, byPlate.VehicleID);
            Assert.Equal(byId.VehicleID, byChassis.VehicleID);
            Assert.True(clsVehicle.IsPlateNumberExist(byId.PlateNumber));
            Assert.False(clsVehicle.IsPlateNumberExist(byId.PlateNumber, byId.VehicleID));
            Assert.True(clsVehicle.IsChassisNumberExist(byId.ChassisNumber));
            Assert.False(clsVehicle.IsChassisNumberExist(byId.ChassisNumber, byId.VehicleID));
        }

        [Fact]
        public void Vehicle_LoadedFromDb_ValidateModificationLimits_ShouldRejectOutOfRangeEngine()
        {
            // Arrange
            DataTable dt = clsVehicle.GetAllVehicles();
            clsVehicle nonElectric = null;
            foreach (DataRow row in dt.Rows)
            {
                clsVehicle v = clsVehicle.Find(Convert.ToInt32(row["VehicleID"]));
                if (v != null && !string.Equals(v.FuelType, "Electric", StringComparison.OrdinalIgnoreCase) && v.OriginalEngineCC > 0)
                {
                    nonElectric = v;
                    break;
                }
            }
            Assert.NotNull(nonElectric);

            // Act (تعديل في الذاكرة فقط بدون Save)
            nonElectric.EngineCapacityCC = nonElectric.OriginalEngineCC * 2;
            bool isValid = nonElectric.ValidateModificationLimits(out string error);

            // Assert
            Assert.False(isValid);
            Assert.False(string.IsNullOrWhiteSpace(error));
        }

        [Fact]
        public void OwnershipTransfer_NonExistentVehicle_ShouldReturnError()
        {
            // Act
            List<string> errors = clsVehicleOwnership.ValidateOwnershipTransfer(-999, -999);

            // Assert
            Assert.NotEmpty(errors);
        }

        [Fact]
        public void OwnershipTransfer_WhenBuyerIsCurrentOwner_ShouldBlockAndKeepOwnerUnchanged()
        {
            // Arrange
            DataTable dt = clsVehicle.GetAllVehicles();
            Assert.True(dt.Rows.Count > 0);

            int vehicleID = Convert.ToInt32(dt.Rows[0]["VehicleID"]);
            clsVehicle vehicleBefore = clsVehicle.Find(vehicleID);
            Assert.NotNull(vehicleBefore);

            // Act
            bool transferred = clsVehicleOwnership.TransferOwnership(
                vehicleID,
                vehicleBefore.CurrentOwnerPersonID,
                1000m,
                "Integration Test - Same Owner Blocked",
                1,
                out string message);

            clsVehicle vehicleAfter = clsVehicle.Find(vehicleID);

            // Assert
            Assert.False(transferred);
            Assert.Contains("القيد الأول", message);
            Assert.NotNull(vehicleAfter);
            Assert.Equal(vehicleBefore.CurrentOwnerPersonID, vehicleAfter.CurrentOwnerPersonID);
        }

        [Fact]
        public void VehicleAccidents_AndLicenses_NonExistentLookups_ShouldReturnCleanDefaults()
        {
            // Act & Assert
            Assert.NotNull(clsVehicleAccident.GetAllAccidents());
            Assert.Equal(0, clsVehicleAccident.GetAccidentsCount(-999));
            Assert.Null(clsLicense.Find(-999));
            Assert.Equal(-1, clsLicense.GetActiveLicenseIDByPersonID(-999, 3));
            Assert.False(clsLicense.IsLicenseExistByPersonID(-999, 3));
        }
    }
}