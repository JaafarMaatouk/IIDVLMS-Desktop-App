using System;
using System.Data;
using DVLD_DataAccessLayer;

namespace DVLD_BussnessLayer
{
    public class clsVehicleAccident
    {
        public enum enSeverityLevel : byte
        {
            Minor = 1,
            Moderate = 2,
            Severe = 3,
            TotalLoss = 4
        }

        public int AccidentID { get; set; }
        public int VehicleID { get; set; }
        public int? DriverID { get; set; }
        public DateTime AccidentDate { get; set; }
        public string Location { get; set; }
        public string ImpactPoint { get; set; }
        public enSeverityLevel SeverityLevel { get; set; }
        public decimal RepairCost { get; set; }
        public string PoliceReportNo { get; set; }
        public string Description { get; set; }
        public int CreatedByUserID { get; set; }

        public clsVehicleAccident()
        {
            AccidentID = -1;
            VehicleID = -1;
            DriverID = null;
            AccidentDate = DateTime.Now;
            Location = "";
            ImpactPoint = "Front";
            SeverityLevel = enSeverityLevel.Minor;
            RepairCost = 0;
            PoliceReportNo = "";
            Description = "";
            CreatedByUserID = -1;
        }

        public bool AddNew()
        {
            AccidentID = clsVehicleAccidentData.AddNewAccident(
                VehicleID, DriverID, AccidentDate, Location, ImpactPoint,
                (byte)SeverityLevel, RepairCost, PoliceReportNo, Description, CreatedByUserID);

            if (AccidentID != -1)
            {
                // القاعدة القانونية: إذا كان الحادث شطب كلي / مقصوصة (TotalLoss = 4)، تصبح المركبة غير فعالة تلقائياً
                if (SeverityLevel == enSeverityLevel.TotalLoss)
                {
                    clsVehicle vehicle = clsVehicle.Find(VehicleID);
                    if (vehicle != null && vehicle.IsActive)
                    {
                        vehicle.IsActive = false;
                        vehicle.Save();
                    }
                }
                return true;
            }

            return false;
        }
        public static int FindDriverByNationalNo(string NationalNo, ref string DriverFullName)
    => clsVehicleAccidentData.GetDriverIDByNationalNo(NationalNo, ref DriverFullName);
        public static DataTable GetVehicleAccidents(int VehicleID) => clsVehicleAccidentData.GetAccidentsByVehicleID(VehicleID);
        public static DataTable GetAllAccidents() => clsVehicleAccidentData.GetAllAccidents();
        public static int GetAccidentsCount(int VehicleID) => clsVehicleAccidentData.GetAccidentsCountByVehicleID(VehicleID);
    }
}