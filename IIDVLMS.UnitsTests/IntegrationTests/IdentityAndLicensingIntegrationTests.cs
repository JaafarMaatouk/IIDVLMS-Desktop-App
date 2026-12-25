using System;
using System.Data; // مطلوب للتعامل مع DataTable عند فحص جدول الرخص الدولية للسائق
using DVLD_BussnessLayer; // استيراد طبقة البزنس لاختبار كلاسات الأشخاص والمستخدمين والطلبات والرخص المحلية والدولية
using Xunit; // مكتبة الاختبار الآلي xUnit (توفر سمات [Collection] و[Fact] ودوال التحقق Assert)

namespace IIDVLMS.UnitsTests.IntegrationTests // مسار اختبارات التكامل التي تتصل بقاعدة بيانات SQL Server حقيقية
{
    [Collection("DatabaseTests")] // يجمع اختبارات القاعدة معاً لمنع تشغيلها بالتوازي وتجنب تضارب البيانات أو تنظيفها فوق بعض
    public class IdentityAndLicensingIntegrationTests // اختبارات تكامل لوحدات الهوية والمستخدمين والطلبات والرخص المحلية والدولية
    {
        public IdentityAndLicensingIntegrationTests() // مُنشئ يستدعيه xUnit تلقائياً قبل كل اختبار على حدة لضمان العزل
        {
            // يُنفّذ قبل كل اختبار من الاختبارات الخمسة للتأكد إنا متصلين بـ IIDVLMS_TestDB فقط (حماية قاعدة الإنتاج من أي تعديل أو حذف)
            TestDbGuard.EnsureUsingTestDatabase();
        }

        // دالة مساعدة خاصة تنشئ كائن شخص ببيانات فريدة (بدون حفظ) لتجنب تكرار الكود
        // static لأنها لا تعتمد على أي حالة داخلية للكلاس
        private static clsPerson CreateUniquePersonObject(int countryID)
        {
            string tag = TestDbHelper.CreateUniqueTag(8); // توليد وسم عشوائي فريد بطول 8 محارف لمنع تعارض الرقم الوطني بين التشغيلات

            return new clsPerson // Object Initializer لتعبئة بيانات الشخص الاختباري دفعة واحدة
            {
                FirstName = "Test",
                SecondName = "Auto",
                ThirdName = "Integration",
                LastName = tag,
                NationalNo = "T" + tag, // بادئة T للتمييز الواضح للسجلات التجريبية وضمان فرادة الرقم الوطني
                DateOfBirth = new DateTime(1998, 5, 10), // تاريخ ميلاد يجعل عمر الشخص فوق 18 عاماً ومؤهلاً لإصدار الرخص
                Gendor = 0, // قيمة الجنس حسب تمثيل العمود بقاعدة البيانات (0 = ذكر، 1 = أنثى)
                Address = "Test Street",
                Phone = "0900000000",
                Email = $"test.{tag.ToLowerInvariant()}@iidvlms.local", // ToLowerInvariant تحوّل لحروف صغيرة بغض النظر عن إعدادات لغة النظام
                NationalityCountryID = countryID, // ربط بدولة موجودة فعلاً لتلبية قيد المفتاح الأجنبي (Foreign Key)
                ImagePath = "" // بدون صورة لأن الاختبار يركز على قواعد البيانات لا على نسخ الملفات
            };
        }

        // =========================================================================
        // الاختبار 1: دورة حياة الشخص الكاملة (إضافة - بحث - تعديل - حذف)
        // -------------------------------------------------------------------------
        // شو بساوي هاد الاختبار وليش مهم؟
        // بيتأكد إن عمليات clsPerson شغّالة بالكامل ضد SQL Server:
        // 1. بيضيف شخص جديد برقم وطني فريد وبيتحقق إنه انحفظ بالقاعدة.
        // 2. بيبحث عنه بالرقم (PersonID) وبالرقم الوطني (NationalNo) وبيطابق النتيجة.
        // 3. بيعدّل الاسم والعنوان ورقم الهاتف وبيحفظ، بعدين بيعيد قراءته من SQL
        //    ليثبت إن التعديل انخزّن فعلياً مو بس بالذاكرة.
        // 4. بيحذف الشخص وبيتأكد إن البحث عنه بعد الحذف بيرجّع null.
        // =========================================================================
        [Fact] // يخبر xUnit أن هذه الدالة تمثل حالة اختبار مستقلة بدون معاملات
        public void Person_FullCrudLifecycle_ShouldPersistUpdateAndDeleteCleanly()
        {
            int countryID = TestDbHelper.GetFirstCountryID(); // جلب أول دولة متاحة من جدول Countries
            clsPerson person = CreateUniquePersonObject(countryID); // إنشاء الكائن بالذاكرة قبل حفظه
            string nationalNo = person.NationalNo; // حفظ الرقم الوطني بمتغير لتكرار استخدامه بعمليات البحث والتحقق
            int personID = -1; // تُهيّأ بـ -1 ليعرف قسم finally لاحقاً إن كان السجل قد أُنشئ فعلاً فيلزم حذفه

            try // يضمن تنفيذ finally لتنظيف البيانات حتى لو فشل أي Assert بنص الاختبار
            {
                // التأكد إن الرقم الوطني غير موجود قبل الإضافة
                Assert.False(clsPerson.isPersonExist(nationalNo));

                // الإضافة (AddNew -> Update)
                Assert.True(person.Save()); // تنفيذ INSERT بقاعدة البيانات
                Assert.True(person.PersonID > 0); // قاعدة البيانات يجب أن تولّد معرّف IDENTITY أكبر من صفر
                Assert.Equal(clsPerson.enMode.Update, person.Mode); // يتحول الوضع تلقائياً إلى Update منعاً لتكرار الإضافة عند الحفظ التالي
                personID = person.PersonID; // حفظ المعرّف المولّد لتتبع التنظيف لاحقاً

                // التحقق من وجود الشخص والبحث عنه بالرقم وبالرقم الوطني (اختبار Overloading)
                Assert.True(clsPerson.isPersonExist(personID));
                Assert.True(clsPerson.isPersonExist(nationalNo));

                clsPerson byId = clsPerson.Find(personID); // البحث الأول: بالمعرّف الأساسي PersonID
                clsPerson byNationalNo = clsPerson.Find(nationalNo); // البحث الثاني: بالرقم الوطني NationalNo
                Assert.NotNull(byId); // التأكد أن الطريقتين أعادتا كائناً فعلياً وليس null
                Assert.NotNull(byNationalNo);
                Assert.Equal(byId.PersonID, byNationalNo.PersonID); // إثبات أن الطريقتين جلبتا نفس السجل تماماً
                Assert.Equal(nationalNo, byId.NationalNo);
                Assert.NotNull(byId.CountryInfo); // التأكد من نجاح تحميل كائن الدولة المرتبط (Composition)

                // تعديل بعض البيانات والحفظ (ينفّذ UPDATE لأن Mode == Update)
                byId.FirstName = "UpdatedTest";
                byId.Phone = "0911111111";
                byId.Address = "Updated Address";
                Assert.True(byId.Save());

                // إعادة القراءة من SQL للتأكد إن التعديل انحفظ فعلاً مو بس تغيّر داخل الكائن بالذاكرة
                clsPerson reloaded = clsPerson.Find(personID);
                Assert.NotNull(reloaded);
                Assert.Equal("UpdatedTest", reloaded.FirstName);
                Assert.Equal("0911111111", reloaded.Phone);
                Assert.Equal("Updated Address", reloaded.Address);

                // الحذف والتأكد إن السجل اختفى من القاعدة
                Assert.True(clsPerson.DeletePerson(personID));
                Assert.Null(clsPerson.Find(personID)); // البحث بعد الحذف لازم يرجّع null
                Assert.False(clsPerson.isPersonExist(personID)); // دالة التحقق لازم ترجّع false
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
            int roleID = TestDbHelper.GetFirstRoleID(); // جلب أول دور وظيفي متاح لتلبية قيد المفتاح الأجنبي مع جدول Roles
            clsPerson person = CreateUniquePersonObject(countryID);

            string userName = "tst_usr_" + TestDbHelper.CreateUniqueTag(8); // اسم مستخدم فريد لمنع تعارض قيد عدم التكرار
            const string plainPassword = "StrongTestPass#2026"; // const لأن كلمة المرور ثابتة معروفة وقت الترجمة ولا تتغير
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
                    Password = plainPassword, // تمرير كلمة المرور كنص عادي ليتم تشفيرها داخل طبقة البزنس عند الإضافة
                    IsActive = true
                };

                Assert.True(user.Save());
                Assert.True(user.UserID > 0);
                userID = user.UserID;

                // التأكد إن كلمة السر انحفظت مشفّرة بـ SHA-256 (32 بايت = 64 محرف سداسي عشري Hex)
                string initialHash = clsUser.ComputeHash(plainPassword); // حساب البصمة المتوقعة لمقارنتها بالمخزّنة
                Assert.Equal(64, user.Password.Length); // التأكد أن النص المخزّن ليس كلمة المرور الواضحة بل بصمة بطول SHA-256
                Assert.Equal(initialHash, user.Password); // مطابقة البصمة المخزّنة مع الناتج المتوقع

                // تسجيل دخول ناجح + فحص دوال الوجود + فشل دخول خاطئ
                Assert.True(clsUser.isUserExist(userName));
                Assert.True(clsUser.isUserExistForPersonID(personID));
                Assert.NotNull(clsUser.FindByUsernameAndPassword(userName, plainPassword)); // بيانات صحيحة ← نجاح الدخول
                Assert.Null(clsUser.FindByUsernameAndPassword(userName, "WrongPass#123")); // كلمة سر خاطئة ← فشل الدخول
                Assert.Null(clsUser.FindByUsernameAndPassword("NON_EXISTENT_TEST_USER", "WrongPass#123")); // مستخدم غير موجود ← فشل الدخول

                // تحميل المستخدم وتعديل IsActive بدون لمس حقل Password ثم الحفظ
                clsUser loaded = clsUser.FindByUserID(userID);
                Assert.NotNull(loaded);
                loaded.IsActive = false; // تعديل حقل آخر غير كلمة المرور لمحاكاة سيناريو التشفير المزدوج
                Assert.True(loaded.Save());

                // إعادة التحقق من SQL: لازم التعديل ينحفظ + كلمة السر الأصلية تضل شغّالة (بدون تشفير مزدوج)
                clsUser afterUpdate = clsUser.FindByUserID(userID);
                Assert.NotNull(afterUpdate);
                Assert.False(afterUpdate.IsActive); // تأكيد حفظ حالة التعطيل الجديدة
                Assert.Equal(initialHash, afterUpdate.Password); // البصمة بقيت مطابقة تماماً ولم يُعد تشفيرها

                clsUser loginAfterUpdate = clsUser.FindByUsernameAndPassword(userName, plainPassword); // اختبار فعلي لتسجيل الدخول بعد التعديل
                Assert.NotNull(loginAfterUpdate);
                Assert.Equal(userID, loginAfterUpdate.UserID);
            }
            finally
            {
                // الحذف بالترتيب العكسي الصحيح: المستخدم أولاً ثم الشخص (بسبب Foreign Key بين Users و People)
                if (userID > 0)
                    TestDbHelper.DeleteRowById("Users", "UserID", userID);
                if (personID > 0)
                    TestDbHelper.DeleteRowById("People", "PersonID", personID);
            }
        }



    }
}