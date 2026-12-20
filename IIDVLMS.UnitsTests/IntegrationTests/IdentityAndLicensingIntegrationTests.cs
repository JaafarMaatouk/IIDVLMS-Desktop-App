using System;
using System.Data;
using DVLD_BussnessLayer;
using Xunit;

namespace IIDVLMS.UnitsTests.IntegrationTests
{
    [Collection("DatabaseTests")]
    public class IdentityAndLicensingIntegrationTests
    {
        public IdentityAndLicensingIntegrationTests()
        {
            // يُنفّذ قبل كل اختبار من الاختبارات الخمسة للتأكد إنا متصلين بـ IIDVLMS_TestDB فقط
            TestDbGuard.EnsureUsingTestDatabase();
        }

        // دالة مساعدة خاصة تنشئ كائن شخص ببيانات فريدة (بدون حفظ) لتجنب تكرار الكود
        private static clsPerson CreateUniquePersonObject(int countryID)
        {
            string tag = TestDbHelper.CreateUniqueTag(8);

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

        // =========================================================================
        // الاختبار 1: دورة حياة الشخص الكاملة (إضافة - بحث - تعديل - حذف)
        // -------------------------------------------------------------------------
        // شو بساوي هاد الاختبار وليش مهم؟
        // بيتأكد إن عمليات clsPerson شغّالة بالكامل ضد SQL Server:
        // 1. بيضيف شخص جديد برقم وطني فريد وبيتحقق إنه انحفظ بالقاعدة.
        // 2. بيبحث عنه بالرقم (PersonID) وبالرقم الوطني (NationalNo) وبيطابق النتيجتين.
        // 3. بيعدّل الاسم والعنوان ورقم الهاتف وبيحفظ، بعدين بيعيد قراءته من SQL
        //    ليثبت إن التعديل انخزّن فعلياً مو بس بالذاكرة.
        // 4. بيحذف الشخص وبيتأكد إن البحث عنه بعد الحذف بيرجّع null.
        // =========================================================================
        [Fact]
        public void Person_FullCrudLifecycle_ShouldPersistUpdateAndDeleteCleanly()
        {
            int countryID = TestDbHelper.GetFirstCountryID();
            clsPerson person = CreateUniquePersonObject(countryID);
            string nationalNo = person.NationalNo;
            int personID = -1;

            try
            {
                // التأكد إن الرقم الوطني غير موجود قبل الإضافة
                Assert.False(clsPerson.isPersonExist(nationalNo));

                // الإضافة (AddNew -> Update)
                Assert.True(person.Save());
                Assert.True(person.PersonID > 0);
                Assert.Equal(clsPerson.enMode.Update, person.Mode);
                personID = person.PersonID;

                // التحقق من وجود الشخص والبحث عنه بالرقم وبالرقم الوطني
                Assert.True(clsPerson.isPersonExist(personID));
                Assert.True(clsPerson.isPersonExist(nationalNo));

                clsPerson byId = clsPerson.Find(personID);
                clsPerson byNationalNo = clsPerson.Find(nationalNo);
                Assert.NotNull(byId);
                Assert.NotNull(byNationalNo);
                Assert.Equal(byId.PersonID, byNationalNo.PersonID);
                Assert.Equal(nationalNo, byId.NationalNo);
                Assert.NotNull(byId.CountryInfo);

                // تعديل بعض البيانات والحفظ
                byId.FirstName = "UpdatedTest";
                byId.Phone = "0911111111";
                byId.Address = "Updated Address";
                Assert.True(byId.Save());

                // إعادة القراءة من SQL للتأكد إن التعديل انحفظ فعلاً
                clsPerson reloaded = clsPerson.Find(personID);
                Assert.NotNull(reloaded);
                Assert.Equal("UpdatedTest", reloaded.FirstName);
                Assert.Equal("0911111111", reloaded.Phone);
                Assert.Equal("Updated Address", reloaded.Address);

                // الحذف والتأكد إن السجل اختفى من القاعدة
                Assert.True(clsPerson.DeletePerson(personID));
                Assert.Null(clsPerson.Find(personID));
                Assert.False(clsPerson.isPersonExist(personID));
                personID = -1; // انحذف بنجاح فما عاد يحتاج حذف في finally
            }
            finally
            {
                // تنظيف مضمون لو فشل الاختبار قبل سطر الحذف
                if (personID > 0)
                    TestDbHelper.DeleteRowById("People", "PersonID", personID);
            }
        }

        // =========================================================================
        // الاختبار 2: المستخدمون وتشفير SHA-256 ومنع التشفير المزدوج عند التعديل
        // -------------------------------------------------------------------------
        // شو بساوي هاد الاختبار وليش مهم؟
        // بيصيد واحدة من أشهر ثغرات الأمان بالأنظمة (Double Hashing):
        // 1. بينشئ شخص ومستخدم بكلمة مرور واضحة وبيتحقق إنها انخزّنت كبصمة طولها 64 محرف.
        // 2. بيجرّب تسجيل الدخول بكلمة المرور الصحيحة (لازم ينجح) وبكلمة خاطئة (لازم يفشل).
        // 3. بيعدّل حالة المستخدم بدون ما يغيّر كلمة المرور وبيحفظ، وبعدين بيرجع
        //    يسجّل دخول بنفس الكلمة الأصلية ليثبت إن البصمة ما اتشفّرت مرتين!
        // 4. بالنهاية بيحذف المستخدم ثم الشخص في finally لترجع القاعدة نظيفة.
        // =========================================================================
        [Fact]
        public void User_CreateLoginAndUpdateWithoutPasswordChange_ShouldNotDoubleHash()
        {
            int countryID = TestDbHelper.GetFirstCountryID();
            int roleID = TestDbHelper.GetFirstRoleID();
            clsPerson person = CreateUniquePersonObject(countryID);

            string userName = "tst_usr_" + TestDbHelper.CreateUniqueTag(8);
            const string plainPassword = "StrongTestPass#2026";
            int personID = -1;
            int userID = -1;

            try
            {
                Assert.True(person.Save());
                personID = person.PersonID;

                // إنشاء مستخدم جديد وربطه بالشخص التجريبي
                clsUser user = new clsUser
                {
                    PersonID = personID,
                    RoleID = roleID,
                    UserName = userName,
                    Password = plainPassword,
                    IsActive = true
                };

                Assert.True(user.Save());
                Assert.True(user.UserID > 0);
                userID = user.UserID;

                // التأكد إن كلمة السر انحفظت مشفّرة بـ SHA-256 (طول 64 محرف سداسي عشري)
                string initialHash = clsUser.ComputeHash(plainPassword);
                Assert.Equal(64, user.Password.Length);
                Assert.Equal(initialHash, user.Password);

                // تسجيل دخول ناجح + فحص دوال الوجود + فشل دخول خاطئ
                Assert.True(clsUser.isUserExist(userName));
                Assert.True(clsUser.isUserExistForPersonID(personID));
                Assert.NotNull(clsUser.FindByUsernameAndPassword(userName, plainPassword));
                Assert.Null(clsUser.FindByUsernameAndPassword(userName, "WrongPass#123"));
                Assert.Null(clsUser.FindByUsernameAndPassword("NON_EXISTENT_TEST_USER", "WrongPass#123"));

                // تحميل المستخدم وتعديل IsActive بدون لمس حقل Password ثم الحفظ
                clsUser loaded = clsUser.FindByUserID(userID);
                Assert.NotNull(loaded);
                loaded.IsActive = false;
                Assert.True(loaded.Save());

                // إعادة التحقق: لازم التعديل ينحفظ + كلمة السر الأصلية تضل شغّالة (بدون تشفير مزدوج)
                clsUser afterUpdate = clsUser.FindByUserID(userID);
                Assert.NotNull(afterUpdate);
                Assert.False(afterUpdate.IsActive);
                Assert.Equal(initialHash, afterUpdate.Password);

                clsUser loginAfterUpdate = clsUser.FindByUsernameAndPassword(userName, plainPassword);
                Assert.NotNull(loginAfterUpdate);
                Assert.Equal(userID, loginAfterUpdate.UserID);
            }
            finally
            {
                // الحذف بالترتيب الصحيح: المستخدم أولاً ثم الشخص (بسبب Foreign Key)
                if (userID > 0)
                    TestDbHelper.DeleteRowById("Users", "UserID", userID);
                if (personID > 0)
                    TestDbHelper.DeleteRowById("People", "PersonID", personID);
            }
        }

        // =========================================================================
        // الاختبار 3: طلبات الرخصة المحلية وفئات الرخص (كشف الطلب النشط + الإلغاء)
        // -------------------------------------------------------------------------
        // شو بساوي هاد الاختبار وليش مهم؟
        // بيختبر الوراثة بين clsLocalDrivingLicenseApplication و clsApplication مع فئات الرخص:
        // 1. بيتأكد إن البحث عن الفئة رقم 3 (بالرقم وبالاسم) متطابق، وإن رقم وهمي (-999) يرجّع null.
        // 2. بينشئ طلب رخصة جديدة لفئة 3 وبيطابق البحث عنه بـ LocalID وبـ ApplicationID.
        // 3. بيتأكد إن النظام بيكتشف وجود طلب نشط لنفس الشخص والفئة 3 (بينما فئة 1 لسا متاحة).
        // 4. بيلغي الطلب وبيعيد قراءته من SQL ليثبت إن حالته صارت Cancelled وإن الطلب النشط اختفى.
        // =========================================================================
        [Fact]
        public void LocalApplication_DetectActiveAndCancel_ShouldTrackStatusAcrossTables()
        {
            int countryID = TestDbHelper.GetFirstCountryID();
            int adminUserID = TestDbHelper.GetFirstActiveUserID();

            clsLicenseClass class3ById = clsLicenseClass.Find(3);
            Assert.NotNull(class3ById);
            Assert.Equal(3, class3ById.LicenseClassID);

            clsLicenseClass class3ByName = clsLicenseClass.Find(class3ById.ClassName);
            Assert.NotNull(class3ByName);
            Assert.Equal(class3ById.LicenseClassID, class3ByName.LicenseClassID);
            Assert.Null(clsLicenseClass.Find(-999));

            clsPerson person = CreateUniquePersonObject(countryID);
            int personID = -1;
            int localAppID = -1;
            int baseAppID = -1;

            try
            {
                Assert.True(person.Save());
                personID = person.PersonID;

                // قبل إنشاء الطلب: ما في أي طلب نشط لهذا الشخص
                Assert.Equal(-1, clsApplication.GetActiveApplicationIDForLicenseClass(
                    personID, clsApplication.enApplicationType.NewDrivingLicense, 3));

                clsLocalDrivingLicenseApplication localApp = new clsLocalDrivingLicenseApplication
                {
                    ApplicantPersonID = personID,
                    ApplicationDate = DateTime.Now,
                    ApplicationTypeID = (int)clsApplication.enApplicationType.NewDrivingLicense,
                    ApplicationStatus = clsApplication.enApplicationStatus.New,
                    LastStatusDate = DateTime.Now,
                    PaidFees = clsApplicationType.Find((int)clsApplication.enApplicationType.NewDrivingLicense).Fees,
                    CreatedByUserID = adminUserID,
                    LicenseClassID = 3
                };

                Assert.True(localApp.Save());
                localAppID = localApp.LocalDrivingLicenseApplicationID;
                baseAppID = localApp.ApplicationID;
                Assert.True(localAppID > 0 && baseAppID > 0);

                // مطابقة البحث عن الطلب بالطريقتين
                clsLocalDrivingLicenseApplication byLocalId = clsLocalDrivingLicenseApplication.FindByLocalDrivingAppLicenseID(localAppID);
                clsLocalDrivingLicenseApplication byAppId = clsLocalDrivingLicenseApplication.FindByApplicationID(baseAppID);
                Assert.NotNull(byLocalId);
                Assert.NotNull(byAppId);
                Assert.Equal(byLocalId.LocalDrivingLicenseApplicationID, byAppId.LocalDrivingLicenseApplicationID);
                Assert.Equal("New", byLocalId.StatusText);

                // التحقق من اكتشاف الطلب النشط للفئة 3 وعدم التأثير على فئة ثانية (مثل فئة 1)
                Assert.True(clsApplication.DoesPersonHaveActiveApplication(
                    personID, (int)clsApplication.enApplicationType.NewDrivingLicense));
                Assert.Equal(baseAppID, clsApplication.GetActiveApplicationIDForLicenseClass(
                    personID, clsApplication.enApplicationType.NewDrivingLicense, 3));
                Assert.Equal(-1, clsApplication.GetActiveApplicationIDForLicenseClass(
                    personID, clsApplication.enApplicationType.NewDrivingLicense, 1));

                // إلغاء الطلب والتأكد من تحديث حالته في قاعدة البيانات
                Assert.True(byLocalId.Cancel());

                clsApplication reloadedBase = clsApplication.FindBaseApplication(baseAppID);
                Assert.NotNull(reloadedBase);
                Assert.Equal(clsApplication.enApplicationStatus.Cancelled, reloadedBase.ApplicationStatus);
                Assert.Equal("Cancelled", reloadedBase.StatusText);
                Assert.Equal(-1, clsApplication.GetActiveApplicationIDForLicenseClass(
                    personID, clsApplication.enApplicationType.NewDrivingLicense, 3));
            }
            finally
            {
                // الحذف بالترتيب العكسي للعلاقات: الطلب الفرعي -> الطلب الأساسي -> الشخص
                if (localAppID > 0)
                    TestDbHelper.DeleteRowById("LocalDrivingLicenseApplications", "LocalDrivingLicenseApplicationID", localAppID);
                if (baseAppID > 0)
                    TestDbHelper.DeleteRowById("Applications", "ApplicationID", baseAppID);
                if (personID > 0)
                    TestDbHelper.DeleteRowById("People", "PersonID", personID);
            }
        }

        // =========================================================================
        // الاختبار 4: دورة إصدار الرخصة المحلية وحجزها ثم فك الحجز
        // -------------------------------------------------------------------------
        // شو بساوي هاد الاختبار وليش مهم؟
        // بيربط 6 كلاسات حقيقية مع بعض (Person, LocalApp, Application, Driver, License, DetainedLicense):
        // 1. بينشئ شخص وطلب رخصة جديدة وبيصدر رخصة محلية فعّالة (فبينشئ Driver تلقائياً
        //    وبيحوّل حالة الطلب إلى Completed).
        // 2. بيحجز الرخصة بغرامة 150 وبيعيد تحميلها من SQL ليتأكد إن IsDetained == true.
        // 3. بيفك الحجز عبر ReleaseDetainedLicense (واللي بينشئ طلب فك حجز مكتمل تلقائياً).
        // 4. بيعيد قراءة الرخصة وسجل الحجز وطلب فك الحجز من SQL للتأكد إن الكل تحدّث صح.
        // =========================================================================
        [Fact]
        public void License_IssueDetainAndReleaseLifecycle_ShouldUpdateAllRelatedTables()
        {
            int countryID = TestDbHelper.GetFirstCountryID();
            int adminUserID = TestDbHelper.GetFirstActiveUserID();

            clsPerson person = CreateUniquePersonObject(countryID);
            int personID = -1;
            int localAppID = -1;
            int baseAppID = -1;
            int driverID = -1;
            int licenseID = -1;
            int detainID = -1;
            int releaseAppID = -1;

            try
            {
                Assert.True(person.Save());
                personID = person.PersonID;

                clsLocalDrivingLicenseApplication localApp = new clsLocalDrivingLicenseApplication
                {
                    ApplicantPersonID = personID,
                    ApplicationDate = DateTime.Now,
                    ApplicationTypeID = (int)clsApplication.enApplicationType.NewDrivingLicense,
                    ApplicationStatus = clsApplication.enApplicationStatus.New,
                    LastStatusDate = DateTime.Now,
                    PaidFees = clsApplicationType.Find((int)clsApplication.enApplicationType.NewDrivingLicense).Fees,
                    CreatedByUserID = adminUserID,
                    LicenseClassID = 3
                };

                Assert.True(localApp.Save());
                localAppID = localApp.LocalDrivingLicenseApplicationID;
                baseAppID = localApp.ApplicationID;

                // إعادة تحميل الطلب حتى تتعبّى LicenseClassInfo قبل استدعاء إصدار الرخصة
                clsLocalDrivingLicenseApplication loadedApp = clsLocalDrivingLicenseApplication.FindByLocalDrivingAppLicenseID(localAppID);
                Assert.NotNull(loadedApp);
                Assert.NotNull(loadedApp.LicenseClassInfo);

                // إصدار الرخصة المحلية لأول مرة (ينشئ Driver + License + يكمّل الطلب)
                licenseID = loadedApp.IssueLicenseForTheFirtTime("Integration test local license", adminUserID);
                Assert.True(licenseID > 0);

                clsApplication completedApp = clsApplication.FindBaseApplication(baseAppID);
                Assert.NotNull(completedApp);
                Assert.Equal(clsApplication.enApplicationStatus.Completed, completedApp.ApplicationStatus);

                clsLicense license = clsLicense.Find(licenseID);
                Assert.NotNull(license);
                driverID = license.DriverID;
                Assert.True(driverID > 0);
                Assert.True(license.IsActive);
                Assert.False(license.IsDetained);
                Assert.False(license.IsLicenseExpired());
                Assert.Equal(licenseID, clsLicense.GetActiveLicenseIDByPersonID(personID, 3));

                // حجز الرخصة والتحقق من SQL
                detainID = license.Detain(150f, adminUserID);
                Assert.True(detainID > 0);
                Assert.True(clsDetainedLicense.IsLicenseDetained(licenseID));

                clsLicense detainedLicense = clsLicense.Find(licenseID);
                Assert.NotNull(detainedLicense);
                Assert.True(detainedLicense.IsDetained);
                Assert.NotNull(detainedLicense.DetainedInfo);
                Assert.Equal(detainID, detainedLicense.DetainedInfo.DetainID);
                Assert.False(detainedLicense.DetainedInfo.IsReleased);

                // فك الحجز والتحقق من تحديث سجل الحجز وإنشاء طلب فك الحجز
                Assert.True(detainedLicense.ReleaseDetainedLicense(adminUserID, ref releaseAppID));
                Assert.True(releaseAppID > 0);

                clsLicense releasedLicense = clsLicense.Find(licenseID);
                Assert.NotNull(releasedLicense);
                Assert.False(releasedLicense.IsDetained);

                clsDetainedLicense detainRecord = clsDetainedLicense.Find(detainID);
                Assert.NotNull(detainRecord);
                Assert.True(detainRecord.IsReleased);
                Assert.Equal(releaseAppID, detainRecord.ReleaseApplicationID);

                clsApplication releaseApp = clsApplication.FindBaseApplication(releaseAppID);
                Assert.NotNull(releaseApp);
                Assert.Equal(clsApplication.enApplicationStatus.Completed, releaseApp.ApplicationStatus);
                Assert.Equal((int)clsApplication.enApplicationType.ReleaseDetainedDrivingLicsense, releaseApp.ApplicationTypeID);
            }
            finally
            {
                // حذف بالترتيب العكسي للعلاقات حتى ما يرفض SQL Server بسبب Foreign Keys
                if (detainID > 0)
                    TestDbHelper.DeleteRowById("DetainedLicenses", "DetainID", detainID);
                if (licenseID > 0)
                    TestDbHelper.DeleteRowById("Licenses", "LicenseID", licenseID);
                if (releaseAppID > 0)
                    TestDbHelper.DeleteRowById("Applications", "ApplicationID", releaseAppID);
                if (driverID > 0)
                    TestDbHelper.DeleteRowById("Drivers", "DriverID", driverID);
                if (localAppID > 0)
                    TestDbHelper.DeleteRowById("LocalDrivingLicenseApplications", "LocalDrivingLicenseApplicationID", localAppID);
                if (baseAppID > 0)
                    TestDbHelper.DeleteRowById("Applications", "ApplicationID", baseAppID);
                if (personID > 0)
                    TestDbHelper.DeleteRowById("People", "PersonID", personID);
            }
        }

        // =========================================================================
        // الاختبار 5: إصدار الرخصة الدولية والتحقق من ربطها بالسائق والرخصة المحلية
        // -------------------------------------------------------------------------
        // شو بساوي هاد الاختبار وليش مهم؟
        // بيختبر clsInternationalLicense مع clsLicense و clsApplication:
        // 1. بيصدر رخصة محلية فعّالة (فئة 3) لشخص تجريبي وبيتأكد إنه ما عنده رخصة دولية نشطة.
        // 2. بيصدر رخصة دولية مربوطة بهالرخصة المحلية (واللي بتضيف طلب من نوع 6 + صف دولية).
        // 3. بيعيد تحميلها من SQL وبيتحقق من مطابقة السائق والرخصة المحلية وتفعيلها.
        // 4. بيتأكد إن GetActiveInternationalLicenseIDByDriverID بترجّع رقمها (لمنع إصدار مكرر)
        //    وإن سجل رخص السائق الدولية بيحتويها، وإن البحث عن -999 يرجّع null.
        // =========================================================================
        [Fact]
        public void InternationalLicense_IssueAndLookupActive_ShouldPersistAndTrackDriver()
        {
            int countryID = TestDbHelper.GetFirstCountryID();
            int adminUserID = TestDbHelper.GetFirstActiveUserID();

            clsPerson person = CreateUniquePersonObject(countryID);
            int personID = -1;
            int localAppID = -1;
            int localBaseAppID = -1;
            int driverID = -1;
            int localLicenseID = -1;
            int intlLicenseID = -1;
            int intlBaseAppID = -1;

            try
            {
                Assert.True(person.Save());
                personID = person.PersonID;

                clsLocalDrivingLicenseApplication localApp = new clsLocalDrivingLicenseApplication
                {
                    ApplicantPersonID = personID,
                    ApplicationDate = DateTime.Now,
                    ApplicationTypeID = (int)clsApplication.enApplicationType.NewDrivingLicense,
                    ApplicationStatus = clsApplication.enApplicationStatus.New,
                    LastStatusDate = DateTime.Now,
                    PaidFees = clsApplicationType.Find((int)clsApplication.enApplicationType.NewDrivingLicense).Fees,
                    CreatedByUserID = adminUserID,
                    LicenseClassID = 3
                };

                Assert.True(localApp.Save());
                localAppID = localApp.LocalDrivingLicenseApplicationID;
                localBaseAppID = localApp.ApplicationID;

                clsLocalDrivingLicenseApplication loadedApp = clsLocalDrivingLicenseApplication.FindByLocalDrivingAppLicenseID(localAppID);
                Assert.NotNull(loadedApp);

                localLicenseID = loadedApp.IssueLicenseForTheFirtTime("Integration test prerequisite license", adminUserID);
                Assert.True(localLicenseID > 0);

                clsLicense localLicense = clsLicense.Find(localLicenseID);
                Assert.NotNull(localLicense);
                driverID = localLicense.DriverID;

                // قبل الإصدار: ما في رخصة دولية نشطة لهذا السائق
                Assert.Equal(-1, clsInternationalLicense.GetActiveInternationalLicenseIDByDriverID(driverID));

                clsInternationalLicense intl = new clsInternationalLicense
                {
                    ApplicantPersonID = personID,
                    ApplicationDate = DateTime.Now,
                    ApplicationStatus = clsApplication.enApplicationStatus.Completed,
                    LastStatusDate = DateTime.Now,
                    PaidFees = clsApplicationType.Find((int)clsApplication.enApplicationType.NewInternationalLicense).Fees,
                    CreatedByUserID = adminUserID,
                    DriverID = driverID,
                    IssuedUsingLocalLicenseID = localLicenseID,
                    IssueDate = DateTime.Now,
                    ExpirationDate = DateTime.Now.AddYears(1),
                    IsActive = true
                };

                bool saved = intl.Save();
                intlBaseAppID = intl.ApplicationID;
                intlLicenseID = intl.InternationalLicenseID;
                Assert.True(saved);
                Assert.True(intlLicenseID > 0 && intlBaseAppID > 0);

                // إعادة القراءة من SQL والتحقق من كل الروابط
                clsInternationalLicense loadedIntl = clsInternationalLicense.Find(intlLicenseID);
                Assert.NotNull(loadedIntl);
                Assert.Equal(driverID, loadedIntl.DriverID);
                Assert.Equal(localLicenseID, loadedIntl.IssuedUsingLocalLicenseID);
                Assert.Equal((int)clsApplication.enApplicationType.NewInternationalLicense, loadedIntl.ApplicationTypeID);
                Assert.True(loadedIntl.IsActive);

                // التحقق من اكتشاف الرخصة الدولية النشطة لمنع تكرارها + جدول رخص السائق الدولية + حالة -999
                Assert.Equal(intlLicenseID, clsInternationalLicense.GetActiveInternationalLicenseIDByDriverID(driverID));
                DataTable driverIntlTable = clsInternationalLicense.GetDriverInternationalLicenses(driverID);
                Assert.NotNull(driverIntlTable);
                Assert.Equal(1, driverIntlTable.Rows.Count);
                Assert.Null(clsInternationalLicense.Find(-999));
            }
            finally
            {
                // حذف بالترتيب العكسي للعلاقات حتى تبقى IIDVLMS_TestDB نظيفة 100%
                if (intlLicenseID > 0)
                    TestDbHelper.DeleteRowById("InternationalLicenses", "InternationalLicenseID", intlLicenseID);
                if (intlBaseAppID > 0)
                    TestDbHelper.DeleteRowById("Applications", "ApplicationID", intlBaseAppID);
                if (localLicenseID > 0)
                    TestDbHelper.DeleteRowById("Licenses", "LicenseID", localLicenseID);
                if (driverID > 0)
                    TestDbHelper.DeleteRowById("Drivers", "DriverID", driverID);
                if (localAppID > 0)
                    TestDbHelper.DeleteRowById("LocalDrivingLicenseApplications", "LocalDrivingLicenseApplicationID", localAppID);
                if (localBaseAppID > 0)
                    TestDbHelper.DeleteRowById("Applications", "ApplicationID", localBaseAppID);
                if (personID > 0)
                    TestDbHelper.DeleteRowById("People", "PersonID", personID);
            }
        }
    }
}