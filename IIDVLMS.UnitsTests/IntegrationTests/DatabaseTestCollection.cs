using System;
using System.Data.SqlClient;
using DVLD_BussnessLayer;
using DVLD_DataAccessLayer;
using Xunit;

namespace IIDVLMS.UnitsTests.IntegrationTests
{
    // يمنع تشغيل اختبارات الداتابيز بالتوازي مع بعض أو مع غيرها
    // حتى ما يصير تعارض أثناء القراءة أو الكتابة أو التنظيف على SQL Server
    [CollectionDefinition("DatabaseTests", DisableParallelization = true)]
    public class DatabaseTestCollection
    {
    }

    // حارس الأمان: بيتأكد إن سلسلة الاتصال رايحة فعلياً لقاعدة الاختبار IIDVLMS_TestDB فقط
    // ولو كانت رايحة للقاعدة الأصلية IIDVLMS_DB بيوقف الاختبار فوراً قبل أي استعلام SQL
    internal static class TestDbGuard
    {
        private const string ExpectedTestDatabaseName = "IIDVLMS_TestDB";

        public static void EnsureUsingTestDatabase()
        {
            string cs = clsDataAccessSettings.ConnectionString;
            Assert.False(string.IsNullOrWhiteSpace(cs), "Connection string is empty or missing.");

            SqlConnectionStringBuilder builder = new SqlConnectionStringBuilder(cs);
            Assert.Equal(ExpectedTestDatabaseName, builder.InitialCatalog, ignoreCase: true);
        }
    }

    // كائن صغير يجمع كل المعرّفات المؤقتة لمشتري تجريبي حتى ينحذفوا كلهم بنظافة داخل finally
    internal sealed class QualifiedBuyerFixture
    {
        public int PersonID { get; set; } = -1;
        public int LocalAppID { get; set; } = -1;
        public int BaseAppID { get; set; } = -1;
        public int DriverID { get; set; } = -1;
        public int LicenseID { get; set; } = -1;
    }

    // أدوات مساعدة داخلية لمشروع الاختبارات فقط:
    // 1. توليد نصوص فريدة بـ Guid حتى ما تتضارب بيانات الاختبار مع البيانات الموجودة
    // 2. جلب أول ID صالح من جداول الثوابت (الدول، الأدوار، المستخدم الفعّال) بدل أرقام ثابتة
    // 3. دوال مساعدة لإنشاء أشخاص ومركبات ومشترين مؤهّلين
    // 4. حذف السجلات التجريبية فقط داخل finally (مع قائمة بيضاء آمنة وحارس TestDbGuard)
    internal static class TestDbHelper
    {
        // ⚠️ طابق أسماء الجداول الـ 5 هدول مع نتيجة استعلام SSMS قبل تشغيل Run All
        private static readonly string[] VehicleChildTables =
        {
            "VehicleAccidents",
            "TrafficViolations",
            "TechnicalInspections",
            "DetainedVehicles",
            "VehicleOwnershipHistory"
        };

        public static string CreateUniqueTag(int maxLength = 8)
        {
            string raw = Guid.NewGuid().ToString("N").ToUpperInvariant();
            return raw.Length > maxLength ? raw.Substring(0, maxLength) : raw;
        }

        public static int GetFirstCountryID()
        {
            // ملاحظة: اسم جدول الدول/المحافظات في القاعدة هو dbo.Governorates بدل Countries
            return ExecuteScalarInt("SELECT TOP 1 * FROM dbo.Governorates ORDER BY 1;");
        }
        public static int GetFirstRoleID()
        {
            return ExecuteScalarInt("SELECT TOP 1 RoleID FROM Roles ORDER BY RoleID;");
        }

        public static int GetFirstActiveUserID()
        {
            return ExecuteScalarInt("SELECT TOP 1 UserID FROM Users WHERE IsActive = 1 ORDER BY UserID;");
        }

        public static clsPerson CreateUniquePersonObject(int countryID)
        {
            string tag = CreateUniqueTag(8);

            return new clsPerson
            {
                FirstName = "Test",
                SecondName = "Auto",
                ThirdName = "Integration",
                LastName = tag,
                NationalNo = "T" + tag,
                DateOfBirth = new DateTime(1998, 5, 10),
                Gendor = 0,
                Address = "Test Street",
                Phone = "0900000000",
                Email = $"test.{tag.ToLowerInvariant()}@iidvlms.local",
                NationalityCountryID = countryID,
                ImagePath = ""
            };
        }

        public static clsVehicle CreateUniqueVehicleObject(int ownerPersonID, int createdByUserID, string fuelType = "Gasoline")
        {
            string plateTag = CreateUniqueTag(8);
            string vinTag = CreateUniqueTag(10);
            bool isElectric = string.Equals(fuelType, "Electric", StringComparison.OrdinalIgnoreCase);

            return new clsVehicle
            {
                PlateNumber = "TST-" + plateTag,
                ChassisNumber = "VIN-" + vinTag,
                Make = isElectric ? "Tesla" : "Toyota",
                Model = isElectric ? "Model3" : "Corolla",
                ManufactureYear = 2024,
                Color = "White",
                FuelType = fuelType,
                RequiredLicenseClassID = 3,
                CurrentOwnerPersonID = ownerPersonID,
                RegistrationDate = DateTime.Now,
                IsActive = true,
                CreatedByUserID = createdByUserID,
                BodyType = "Sedan",
                NumberOfDoors = 4,
                SeatingCapacity = 5,
                EngineCapacityCC = isElectric ? 0 : 1600,
                CylindersCount = isElectric ? 0 : 4,
                HorsepowerHP = isElectric ? 200 : 120,
                TorqueNm = isElectric ? 300 : 160,
                TransmissionType = "Automatic",
                DriveType = "FWD",
                FuelTankCapacityLiters = isElectric ? 0 : 55,
                CurbWeightKg = isElectric ? 1800 : 1350
            };
        }

        // ينشئ مشتري جديد، وإذا withValidLicense == true بيصدر له رخصة فعّالة من الفئة المطلوبة
        public static QualifiedBuyerFixture CreateBuyer(int countryID, int adminUserID, int licenseClassID, bool withValidLicense)
        {
            QualifiedBuyerFixture fixture = new QualifiedBuyerFixture();

            clsPerson buyer = CreateUniquePersonObject(countryID);
            Assert.True(buyer.Save());
            fixture.PersonID = buyer.PersonID;

            if (withValidLicense)
            {
                IssueValidLicenseForFixture(fixture, adminUserID, licenseClassID);
            }

            return fixture;
        }

        public static void IssueValidLicenseForFixture(QualifiedBuyerFixture fixture, int adminUserID, int licenseClassID)
        {
            clsLocalDrivingLicenseApplication localApp = new clsLocalDrivingLicenseApplication
            {
                ApplicantPersonID = fixture.PersonID,
                ApplicationDate = DateTime.Now,
                ApplicationTypeID = (int)clsApplication.enApplicationType.NewDrivingLicense,
                ApplicationStatus = clsApplication.enApplicationStatus.New,
                LastStatusDate = DateTime.Now,
                PaidFees = clsApplicationType.Find((int)clsApplication.enApplicationType.NewDrivingLicense).Fees,
                CreatedByUserID = adminUserID,
                LicenseClassID = licenseClassID
            };

            Assert.True(localApp.Save());
            fixture.LocalAppID = localApp.LocalDrivingLicenseApplicationID;
            fixture.BaseAppID = localApp.ApplicationID;

            // إعادة التحميل حتى تتعبّى LicenseClassInfo قبل استدعاء إصدار الرخصة
            clsLocalDrivingLicenseApplication loadedApp = clsLocalDrivingLicenseApplication.FindByLocalDrivingAppLicenseID(fixture.LocalAppID);
            Assert.NotNull(loadedApp);

            fixture.LicenseID = loadedApp.IssueLicenseForTheFirtTime("Integration test buyer license", adminUserID);
            Assert.True(fixture.LicenseID > 0);

            clsLicense license = clsLicense.Find(fixture.LicenseID);
            Assert.NotNull(license);
            fixture.DriverID = license.DriverID;
        }

        public static void CleanupBuyerFixture(QualifiedBuyerFixture fixture)
        {
            if (fixture == null)
                return;

            // الحذف بالترتيب العكسي للعلاقات (الأبناء أولاً ثم الآباء)
            if (fixture.LicenseID > 0)
                DeleteRowById("Licenses", "LicenseID", fixture.LicenseID);
            if (fixture.DriverID > 0)
                DeleteRowById("Drivers", "DriverID", fixture.DriverID);
            if (fixture.LocalAppID > 0)
                DeleteRowById("LocalDrivingLicenseApplications", "LocalDrivingLicenseApplicationID", fixture.LocalAppID);
            if (fixture.BaseAppID > 0)
                DeleteRowById("Applications", "ApplicationID", fixture.BaseAppID);
            if (fixture.PersonID > 0)
                DeleteRowById("People", "PersonID", fixture.PersonID);
        }

        public static void DeleteVehicleWithChildren(int vehicleID)
        {
            if (vehicleID <= 0)
                return;

            TestDbGuard.EnsureUsingTestDatabase();

            using (SqlConnection conn = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                conn.Open();

                // أولاً نحذف كل السجلات المرتبطة بالمركبة حتى ما يرفض SQL Server بسبب Foreign Keys
                foreach (string tableName in VehicleChildTables)
                {
                    using (SqlCommand cmd = new SqlCommand($"DELETE FROM dbo.{tableName} WHERE VehicleID = @VehicleID;", conn))
                    {
                        cmd.Parameters.AddWithValue("@VehicleID", vehicleID);
                        cmd.ExecuteNonQuery();
                    }
                }

                // ثم نحذف المركبة نفسها
                using (SqlCommand cmd = new SqlCommand("DELETE FROM dbo.Vehicles WHERE VehicleID = @VehicleID;", conn))
                {
                    cmd.Parameters.AddWithValue("@VehicleID", vehicleID);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public static void DeleteRowById(string tableName, string pkColumnName, int id)
        {
            if (id <= 0)
                return;

            TestDbGuard.EnsureUsingTestDatabase();

            string deleteSql = BuildSafeDeleteQuery(tableName, pkColumnName);

            using (SqlConnection conn = new SqlConnection(clsDataAccessSettings.ConnectionString))
            using (SqlCommand cmd = new SqlCommand(deleteSql, conn))
            {
                cmd.Parameters.AddWithValue("@ID", id);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        private static string BuildSafeDeleteQuery(string tableName, string pkColumnName)
        {
            // قائمة بيضاء بالجداول المسموح تنظيفها فقط لمنع حذف أي جدول بالغلط
            switch (tableName + "." + pkColumnName)
            {
                case "InternationalLicenses.InternationalLicenseID":
                case "DetainedLicenses.DetainID":
                case "Licenses.LicenseID":
                case "Drivers.DriverID":
                case "LocalDrivingLicenseApplications.LocalDrivingLicenseApplicationID":
                case "Applications.ApplicationID":
                case "Users.UserID":
                case "People.PersonID":
                    return $"DELETE FROM {tableName} WHERE {pkColumnName} = @ID;";
                default:
                    throw new ArgumentException($"Unsupported cleanup target: {tableName}.{pkColumnName}");
            }
        }

        private static int ExecuteScalarInt(string query)
        {
            TestDbGuard.EnsureUsingTestDatabase();

            using (SqlConnection conn = new SqlConnection(clsDataAccessSettings.ConnectionString))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                conn.Open();
                object result = cmd.ExecuteScalar();
                Assert.NotNull(result);
                return Convert.ToInt32(result);
            }
        }
    }
}