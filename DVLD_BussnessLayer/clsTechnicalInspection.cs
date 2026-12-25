using System;
using System.Data;
using DVLD_DataAccessLayer;

namespace DVLD_BussnessLayer
{
    public class clsTechnicalInspection
    {
        public int InspectionID { get; set; }
        public int VehicleID { get; set; }
        public DateTime InspectionDate { get; set; }
        public DateTime ExpiryDate { get; set; }
        public bool InspectionResult { get; set; }
        public string TestCenterName { get; set; }
        public decimal PaidFees { get; set; }
        public int Mileage { get; set; }
        public bool IsMileageTampered { get; set; }
        public string Notes { get; set; }
        public int CreatedByUserID { get; set; }

        public clsTechnicalInspection()
        {
            InspectionID = -1;
            VehicleID = -1;
            InspectionDate = DateTime.Now;
            ExpiryDate = DateTime.Now.AddYears(1);
            InspectionResult = true;
            TestCenterName = "";
            PaidFees = 0;
            Mileage = 0;
            IsMileageTampered = false;
            Notes = "";
            CreatedByUserID = -1;
        }

        public bool AddNew()
        {
            int previousMaxMileage = clsTechnicalInspectionData.GetLastRecordedMileage(VehicleID);

            // كشف التلاعب بالعداد تلقائياً إذا كانت القراءة الجديدة أقل من أعلى قراءة سابقة
            if (previousMaxMileage > 0 && Mileage < previousMaxMileage)
                IsMileageTampered = true;
            else
                IsMileageTampered = false;

            InspectionID = clsTechnicalInspectionData.AddNewInspection(
                VehicleID, InspectionDate, ExpiryDate, InspectionResult, TestCenterName,
                PaidFees, Mileage, IsMileageTampered, Notes, CreatedByUserID);

            return (InspectionID != -1);
        }

        public static int GetLastRecordedMileage(int VehicleID) => clsTechnicalInspectionData.GetLastRecordedMileage(VehicleID);

        //دالة بتفحص اذا المركبة مسجل عليها تلاعب بالعداد او لاء
        public static bool IsOdometerTampered(int VehicleID) => clsTechnicalInspectionData.IsVehicleOdometerTampered(VehicleID);
        public static bool HasValidTechnicalInspection(int VehicleID) => clsTechnicalInspectionData.HasValidTechnicalInspection(VehicleID);
        public static DataTable GetVehicleInspections(int VehicleID) => clsTechnicalInspectionData.GetInspectionsByVehicleID(VehicleID);
    }
}