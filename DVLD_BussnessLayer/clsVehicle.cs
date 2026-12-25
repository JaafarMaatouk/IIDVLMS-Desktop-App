using System;
using System.Data;
using DVLD_DataAccessLayer;

namespace DVLD_BussnessLayer
{
    public class clsVehicle
    {
        public enum enMode { AddNew = 0, Update = 1 }
        public enMode Mode = enMode.AddNew;

        // البيانات الأساسية الموجودة مسبقاً
        public int VehicleID { get; set; }
        public string PlateNumber { get; set; }
        public string ChassisNumber { get; set; }
        public string Make { get; set; }
        public string Model { get; set; }
        public int ManufactureYear { get; set; }
        public string Color { get; set; }
        public string FuelType { get; set; }
        public int RequiredLicenseClassID { get; set; }
        public int CurrentOwnerPersonID { get; set; }
        public DateTime RegistrationDate { get; set; }
        public bool IsActive { get; set; }
        public int CreatedByUserID { get; set; }

        // المواصفات الهيكلية والميكانيكية المضافة
        public string BodyType { get; set; }
        public int NumberOfDoors { get; set; }
        public int SeatingCapacity { get; set; }
        public int EngineCapacityCC { get; set; }
        public int CylindersCount { get; set; }
        public int HorsepowerHP { get; set; }
        public int TorqueNm { get; set; }
        public string TransmissionType { get; set; }
        public string DriveType { get; set; }
        public int FuelTankCapacityLiters { get; set; }
        public int CurbWeightKg { get; set; }

        // قيم المصنع الأصلية الثابتة للتحقق من حدود التعديل الواقعية (Factory Baseline)
        public int OriginalEngineCC { get; private set; }
        public int OriginalHorsepowerHP { get; private set; }
        public int OriginalTorqueNm { get; private set; }
        public int OriginalFuelTankLiters { get; private set; }
        public int OriginalCurbWeightKg { get; private set; }

        public clsPerson OwnerInfo { get; set; }
        public clsLicenseClass LicenseClassInfo { get; set; }

        public clsVehicle()
        {
            VehicleID = -1;
            PlateNumber = "";
            ChassisNumber = "";
            Make = "";
            Model = "";
            ManufactureYear = DateTime.Now.Year;
            Color = "";
            FuelType = "Gasoline";
            RequiredLicenseClassID = 3;
            CurrentOwnerPersonID = -1;
            RegistrationDate = DateTime.Now;
            IsActive = true;
            CreatedByUserID = -1;

            BodyType = "Sedan";
            NumberOfDoors = 4;
            SeatingCapacity = 5;
            EngineCapacityCC = 1600;
            CylindersCount = 4;
            HorsepowerHP = 120;
            TorqueNm = 160;
            TransmissionType = "Automatic";
            DriveType = "FWD";
            FuelTankCapacityLiters = 55;
            CurbWeightKg = 1350;

            Mode = enMode.AddNew;
        }

        private clsVehicle(int vehicleID, string plateNumber, string chassisNumber, string make, string model,
            int manufactureYear, string color, string fuelType, int requiredLicenseClassID,
            int currentOwnerPersonID, DateTime registrationDate, bool isActive, int createdByUserID,
            string bodyType, int numberOfDoors, int seatingCapacity,
            int engineCapacityCC, int cylindersCount, int horsepowerHP, int torqueNm,
            string transmissionType, string driveType, int fuelTankCapacityLiters, int curbWeightKg,
            int factoryEngineCC, int factoryHorsepowerHP, int factoryTorqueNm,
            int factoryFuelTankLiters, int factoryCurbWeightKg)
        {
            VehicleID = vehicleID;
            PlateNumber = plateNumber;
            ChassisNumber = chassisNumber;
            Make = make;
            Model = model;
            ManufactureYear = manufactureYear;
            Color = color;
            FuelType = fuelType;
            RequiredLicenseClassID = requiredLicenseClassID;
            CurrentOwnerPersonID = currentOwnerPersonID;
            RegistrationDate = registrationDate;
            IsActive = isActive;
            CreatedByUserID = createdByUserID;

            BodyType = bodyType;
            NumberOfDoors = numberOfDoors;
            SeatingCapacity = seatingCapacity;
            EngineCapacityCC = engineCapacityCC;
            CylindersCount = cylindersCount;
            HorsepowerHP = horsepowerHP;
            TorqueNm = torqueNm;
            TransmissionType = transmissionType;
            DriveType = driveType;
            FuelTankCapacityLiters = fuelTankCapacityLiters;
            CurbWeightKg = curbWeightKg;

            // حفظ قيم المصنع الثابتة القادمة من أعمدة Factory* للمقارنة عند كل تعديل
            OriginalEngineCC = factoryEngineCC;
            OriginalHorsepowerHP = factoryHorsepowerHP;
            OriginalTorqueNm = factoryTorqueNm;
            OriginalFuelTankLiters = factoryFuelTankLiters;
            OriginalCurbWeightKg = factoryCurbWeightKg;

            OwnerInfo = clsPerson.Find(CurrentOwnerPersonID);
            LicenseClassInfo = clsLicenseClass.Find(RequiredLicenseClassID);
            Mode = enMode.Update;
        }

        public static clsVehicle Find(int VehicleID)
        {
            string plate = "", chassis = "", make = "", model = "", color = "", fuel = "";
            string bodyType = "Sedan", transmission = "Automatic", driveType = "FWD";
            int year = 0, classID = -1, ownerID = -1, userID = -1;
            int doors = 4, seats = 5, cc = 1600, cylinders = 4, hp = 120, torque = 160, tank = 55, weight = 1350;
            int factoryCC = 0, factoryHP = 0, factoryTorque = 0, factoryTank = 0, factoryWeight = 0;
            DateTime regDate = DateTime.Now;
            bool isActive = false;

            if (clsVehicleData.GetVehicleInfoByID(VehicleID, ref plate, ref chassis, ref make, ref model,
                ref year, ref color, ref fuel, ref classID, ref ownerID, ref regDate, ref isActive, ref userID,
                ref bodyType, ref doors, ref seats, ref cc, ref cylinders, ref hp, ref torque,
                ref transmission, ref driveType, ref tank, ref weight,
                ref factoryCC, ref factoryHP, ref factoryTorque, ref factoryTank, ref factoryWeight))
            {
                return new clsVehicle(VehicleID, plate, chassis, make, model, year, color, fuel,
                    classID, ownerID, regDate, isActive, userID,
                    bodyType, doors, seats, cc, cylinders, hp, torque, transmission, driveType, tank, weight,
                    factoryCC, factoryHP, factoryTorque, factoryTank, factoryWeight);
            }
            return null;
        }

        public static clsVehicle FindByPlateNumber(string PlateNumber)
        {
            int vehicleID = -1, year = 0, classID = -1, ownerID = -1, userID = -1;
            string chassis = "", make = "", model = "", color = "", fuel = "";
            string bodyType = "Sedan", transmission = "Automatic", driveType = "FWD";
            int doors = 4, seats = 5, cc = 1600, cylinders = 4, hp = 120, torque = 160, tank = 55, weight = 1350;
            int factoryCC = 0, factoryHP = 0, factoryTorque = 0, factoryTank = 0, factoryWeight = 0;
            DateTime regDate = DateTime.Now;
            bool isActive = false;

            if (clsVehicleData.GetVehicleInfoByPlateNumber(PlateNumber, ref vehicleID, ref chassis, ref make, ref model,
                ref year, ref color, ref fuel, ref classID, ref ownerID, ref regDate, ref isActive, ref userID,
                ref bodyType, ref doors, ref seats, ref cc, ref cylinders, ref hp, ref torque,
                ref transmission, ref driveType, ref tank, ref weight,
                ref factoryCC, ref factoryHP, ref factoryTorque, ref factoryTank, ref factoryWeight))
            {
                return new clsVehicle(vehicleID, PlateNumber, chassis, make, model, year, color, fuel,
                    classID, ownerID, regDate, isActive, userID,
                    bodyType, doors, seats, cc, cylinders, hp, torque, transmission, driveType, tank, weight,
                    factoryCC, factoryHP, factoryTorque, factoryTank, factoryWeight);
            }
            return null;
        }

        public static clsVehicle FindByChassisNumber(string ChassisNumber)
        {
            int vehicleID = -1, year = 0, classID = -1, ownerID = -1, userID = -1;
            string plate = "", make = "", model = "", color = "", fuel = "";
            string bodyType = "Sedan", transmission = "Automatic", driveType = "FWD";
            int doors = 4, seats = 5, cc = 1600, cylinders = 4, hp = 120, torque = 160, tank = 55, weight = 1350;
            int factoryCC = 0, factoryHP = 0, factoryTorque = 0, factoryTank = 0, factoryWeight = 0;
            DateTime regDate = DateTime.Now;
            bool isActive = false;

            if (clsVehicleData.GetVehicleInfoByChassisNumber(ChassisNumber, ref vehicleID, ref plate, ref make, ref model,
                ref year, ref color, ref fuel, ref classID, ref ownerID, ref regDate, ref isActive, ref userID,
                ref bodyType, ref doors, ref seats, ref cc, ref cylinders, ref hp, ref torque,
                ref transmission, ref driveType, ref tank, ref weight,
                ref factoryCC, ref factoryHP, ref factoryTorque, ref factoryTank, ref factoryWeight))
            {
                return new clsVehicle(vehicleID, plate, ChassisNumber, make, model, year, color, fuel,
                    classID, ownerID, regDate, isActive, userID,
                    bodyType, doors, seats, cc, cylinders, hp, torque, transmission, driveType, tank, weight,
                    factoryCC, factoryHP, factoryTorque, factoryTank, factoryWeight);
            }
            return null;
        }

        /// <summary>
        /// دالة منطقية صافية (بدون SQL) للتحقق من أن التعديلات الميكانيكية تقع ضمن الحدود القانونية والهندسية
        /// </summary>
        public static bool CheckModificationLimits(
            string fuelType,
            int originalEngineCC, int newEngineCC,
            int originalHorsepowerHP, int newHorsepowerHP,
            int originalTorqueNm, int newTorqueNm,
            int originalFuelTankLiters, int newFuelTankLiters,
            int originalCurbWeightKg, int newCurbWeightKg,
            out string errorMessage)
        {
            errorMessage = "";                                    //  بدون حساسية لحالة الاخرف
            bool isElectric = string.Equals(fuelType, "Electric", StringComparison.OrdinalIgnoreCase);

            // 1. فحص حدود سعة المحرك (-20% إلى +25% من السعة الأصلية)
            if (!isElectric && originalEngineCC > 0)
            {
                int minAllowedCC = (int)Math.Floor(originalEngineCC * 0.80m);// decimal
                int maxAllowedCC = (int)Math.Ceiling(originalEngineCC * 1.25m);

                if (newEngineCC < minAllowedCC || newEngineCC > maxAllowedCC)
                {
                    errorMessage = $"Engine Capacity modification rejected!\n\n" +
                                   $"Original Registered Capacity: {originalEngineCC} CC\n" +
                                   $"Allowed Legal Range (-20% to +25%): {minAllowedCC} CC — {maxAllowedCC} CC\n" +
                                   $"Entered Value: {newEngineCC} CC";
                    return false;
                }
            }

            // 2. فحص حدود الاستطاعة الحصانية (-25% إلى +30%)
            if (originalHorsepowerHP > 0)
            {
                int minHP = (int)Math.Floor(originalHorsepowerHP * 0.75m);
                int maxHP = (int)Math.Ceiling(originalHorsepowerHP * 1.30m);

                if (newHorsepowerHP < minHP || newHorsepowerHP > maxHP)
                {
                    errorMessage = $"Horsepower modification exceeds safety homologation limits!\n\n" +
                                   $"Original Power: {originalHorsepowerHP} HP\n" +
                                   $"Allowed Legal Range (-25% to +30%): {minHP} HP — {maxHP} HP";
                    return false;
                }
            }

            // 3. فحص حدود عزم الدوران (-25% إلى +30%)
            if (originalTorqueNm > 0)
            {
                int minTorque = (int)Math.Floor(originalTorqueNm * 0.75m);
                int maxTorque = (int)Math.Ceiling(originalTorqueNm * 1.30m);

                if (newTorqueNm < minTorque || newTorqueNm > maxTorque)
                {
                    errorMessage = $"Torque modification exceeds transmission & chassis safety limits!\n\n" +
                                   $"Original Torque: {originalTorqueNm} Nm\n" +
                                   $"Allowed Legal Range (-25% to +30%): {minTorque} Nm — {maxTorque} Nm";
                    return false;
                }
            }

            // 4. فحص سعة خزان الوقود (±20%)
            if (!isElectric && originalFuelTankLiters > 0)
            {
                int minTank = (int)Math.Floor(originalFuelTankLiters * 0.80m);
                int maxTank = (int)Math.Ceiling(originalFuelTankLiters * 1.20m);

                if (newFuelTankLiters < minTank || newFuelTankLiters > maxTank)
                {
                    errorMessage = $"Fuel Tank Capacity modification rejected!\n\n" +
                                   $"Original Tank: {originalFuelTankLiters} L\n" +
                                   $"Allowed Legal Range (±20%): {minTank} L — {maxTank} L";
                    return false;
                }
            }

            // 5. فحص الوزن الفارغ للمركبة (±20%)
            if (originalCurbWeightKg > 0)
            {
                int minWeight = (int)Math.Floor(originalCurbWeightKg * 0.80m);
                int maxWeight = (int)Math.Ceiling(originalCurbWeightKg * 1.20m);

                if (newCurbWeightKg < minWeight || newCurbWeightKg > maxWeight)
                {
                    errorMessage = $"Curb Weight change exceeds structural tolerance (±20%)!\n\n" +
                                   $"Original Weight: {originalCurbWeightKg} Kg\n" +
                                   $"Allowed Range: {minWeight} Kg — {maxWeight} Kg";
                    return false;
                }
            }

            return true;
        }

        /// <summary>
        /// التحقق من أن التعديلات الميكانيكية تقع ضمن الحدود القانونية والهندسية المسموح بها
        /// </summary>
        public bool ValidateModificationLimits(out string errorMessage)
        {
            errorMessage = "";
            if (Mode != enMode.Update)
                return true;

            return CheckModificationLimits(
                FuelType,
                OriginalEngineCC, EngineCapacityCC,
                OriginalHorsepowerHP, HorsepowerHP,
                OriginalTorqueNm, TorqueNm,
                OriginalFuelTankLiters, FuelTankCapacityLiters,
                OriginalCurbWeightKg, CurbWeightKg,
                out errorMessage);
        }

        private bool _AddNewVehicle()
        {
            VehicleID = clsVehicleData.AddNewVehicle(PlateNumber, ChassisNumber, Make, Model, ManufactureYear,
                Color, FuelType, RequiredLicenseClassID, CurrentOwnerPersonID, RegistrationDate, IsActive, CreatedByUserID,
                BodyType, NumberOfDoors, SeatingCapacity, EngineCapacityCC, CylindersCount,
                HorsepowerHP, TorqueNm, TransmissionType, DriveType, FuelTankCapacityLiters, CurbWeightKg);

            if (VehicleID != -1)
            {
                // تثبيت قيم المصنع في الذاكرة مباشرة بعد الإضافة (مطابقة لأعمدة Factory* في SQL)
                OriginalEngineCC = EngineCapacityCC;
                OriginalHorsepowerHP = HorsepowerHP;
                OriginalTorqueNm = TorqueNm;
                OriginalFuelTankLiters = FuelTankCapacityLiters;
                OriginalCurbWeightKg = CurbWeightKg;

                //تسجيل المالك الاول للمركبة 
                clsVehicleOwnershipData.AddInitialOwnership(VehicleID, CurrentOwnerPersonID, RegistrationDate,
                    0, "Initial Vehicle Registration", CreatedByUserID);
                return true;
            }
            return false;
        }

        private bool _UpdateVehicle()
        {
            // حماية مزدوجة على مستوى طبقة البزنس لو تم استدعاء Save() مباشرة بدون فحص الواجهة
            if (!ValidateModificationLimits(out string _))
                return false;

            // لا نعيد تعيين Original* أبداً بعد التحديث حتى يبقى خط الأساس المصنعي ثابتاً
            return clsVehicleData.UpdateVehicle(VehicleID, PlateNumber, ChassisNumber, Make, Model, ManufactureYear,
                Color, FuelType, RequiredLicenseClassID, CurrentOwnerPersonID, IsActive,
                BodyType, NumberOfDoors, SeatingCapacity, EngineCapacityCC, CylindersCount,
                HorsepowerHP, TorqueNm, TransmissionType, DriveType, FuelTankCapacityLiters, CurbWeightKg);
        }

        public bool Save()
        {
            switch (Mode)
            {
                case enMode.AddNew:
                    if (_AddNewVehicle())
                    {
                        Mode = enMode.Update;
                        return true;
                    }
                    return false;
                case enMode.Update:
                    return _UpdateVehicle();
            }
            return false;
        }

        public static bool DeleteVehicle(int VehicleID) => clsVehicleData.DeleteVehicle(VehicleID);
        public static DataTable GetAllVehicles() => clsVehicleData.GetAllVehicles();
        public static bool IsPlateNumberExist(string PlateNumber, int ExcludeVehicleID = -1) => clsVehicleData.IsVehicleExistByPlateNumber(PlateNumber, ExcludeVehicleID);
        public static bool IsChassisNumberExist(string ChassisNumber, int ExcludeVehicleID = -1) => clsVehicleData.IsVehicleExistByChassisNumber(ChassisNumber, ExcludeVehicleID);
    }
}