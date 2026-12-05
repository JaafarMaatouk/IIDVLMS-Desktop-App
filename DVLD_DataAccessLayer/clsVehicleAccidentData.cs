using System;
using System.Data;
using System.Data.SqlClient;

namespace DVLD_DataAccessLayer
{
    public class clsVehicleAccidentData
    {
        public static int AddNewAccident(int VehicleID, int? DriverID, DateTime AccidentDate,
            string Location, string ImpactPoint, byte SeverityLevel, decimal RepairCost,
            string PoliceReportNo, string Description, int CreatedByUserID)
        {
            int AccidentID = -1;

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = @"INSERT INTO VehicleAccidents 
                            (VehicleID, DriverID, AccidentDate, Location, ImpactPoint, SeverityLevel, RepairCost, PoliceReportNo, Description, CreatedByUserID)
                            VALUES 
                            (@VehicleID, @DriverID, @AccidentDate, @Location, @ImpactPoint, @SeverityLevel, @RepairCost, @PoliceReportNo, @Description, @CreatedByUserID);
                            SELECT SCOPE_IDENTITY();";

            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@VehicleID", VehicleID);

            if (DriverID.HasValue && DriverID.Value > 0)
                command.Parameters.AddWithValue("@DriverID", DriverID.Value);
            else
                command.Parameters.AddWithValue("@DriverID", DBNull.Value);

            command.Parameters.AddWithValue("@AccidentDate", AccidentDate);
            command.Parameters.AddWithValue("@Location", Location);
            command.Parameters.AddWithValue("@ImpactPoint", ImpactPoint);
            command.Parameters.AddWithValue("@SeverityLevel", SeverityLevel);
            command.Parameters.AddWithValue("@RepairCost", RepairCost);

            if (!string.IsNullOrWhiteSpace(PoliceReportNo))
                command.Parameters.AddWithValue("@PoliceReportNo", PoliceReportNo);
            else
                command.Parameters.AddWithValue("@PoliceReportNo", DBNull.Value);

            command.Parameters.AddWithValue("@Description", Description);
            command.Parameters.AddWithValue("@CreatedByUserID", CreatedByUserID);

            try
            {
                connection.Open();
                object result = command.ExecuteScalar();
                if (result != null && int.TryParse(result.ToString(), out int insertedID))
                {
                    AccidentID = insertedID;
                }
            }
            catch (Exception)
            {
                AccidentID = -1;
            }
            finally
            {
                connection.Close();
            }

            return AccidentID;
        }

        public static DataTable GetAccidentsByVehicleID(int VehicleID)
        {
            DataTable dt = new DataTable();
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = @"SELECT 
                                VA.AccidentID,
                                VA.AccidentDate,
                                VA.Location,
                                VA.ImpactPoint,
                                VA.SeverityLevel,
                                CASE VA.SeverityLevel
                                    WHEN 1 THEN '1 - Minor'
                                    WHEN 2 THEN '2 - Moderate'
                                    WHEN 3 THEN '3 - Severe'
                                    WHEN 4 THEN '4 - Total Loss (Scrapped)'
                                    ELSE 'Unknown'
                                END AS Severity,
                                VA.RepairCost,
                                ISNULL(P.FirstName + ' ' + P.LastName, 'Not Specified') AS DriverName,
                                ISNULL(P.NationalNo, '-') AS DriverNationalNo,
                                ISNULL(VA.PoliceReportNo, '-') AS PoliceReportNo,
                                VA.Description,
                                U.UserName AS RecordedBy
                            FROM VehicleAccidents VA
                            LEFT JOIN Drivers D ON VA.DriverID = D.DriverID
                            LEFT JOIN People P ON D.PersonID = P.PersonID
                            INNER JOIN Users U ON VA.CreatedByUserID = U.UserID
                            WHERE VA.VehicleID = @VehicleID
                            ORDER BY VA.AccidentDate DESC;";

            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@VehicleID", VehicleID);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                if (reader.HasRows)
                {
                    dt.Load(reader);
                }
                reader.Close();
            }
            catch (Exception)
            {
            }
            finally
            {
                connection.Close();
            }

            return dt;
        }

        public static DataTable GetAllAccidents()
        {
            DataTable dt = new DataTable();
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = @"SELECT 
                                VA.AccidentID,
                                V.PlateNumber,
                                V.Make + ' ' + V.Model AS Vehicle,
                                VA.AccidentDate,
                                VA.Location,
                                VA.ImpactPoint,
                                CASE VA.SeverityLevel
                                    WHEN 1 THEN '1 - Minor'
                                    WHEN 2 THEN '2 - Moderate'
                                    WHEN 3 THEN '3 - Severe'
                                    WHEN 4 THEN '4 - Total Loss (Scrapped)'
                                    ELSE 'Unknown'
                                END AS Severity,
                                VA.RepairCost,
                                ISNULL(P.FirstName + ' ' + P.LastName, 'Not Specified') AS DriverName,
                                ISNULL(VA.PoliceReportNo, '-') AS PoliceReportNo,
                                VA.Description
                            FROM VehicleAccidents VA
                            INNER JOIN Vehicles V ON VA.VehicleID = V.VehicleID
                            LEFT JOIN Drivers D ON VA.DriverID = D.DriverID
                            LEFT JOIN People P ON D.PersonID = P.PersonID
                            ORDER BY VA.AccidentDate DESC;";

            SqlCommand command = new SqlCommand(query, connection);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                if (reader.HasRows)
                {
                    dt.Load(reader);
                }
                reader.Close();
            }
            catch (Exception)
            {
            }
            finally
            {
                connection.Close();
            }

            return dt;
        }
        public static int GetDriverIDByNationalNo(string NationalNo, ref string DriverFullName)
        {
            int driverID = -1;
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
            string query = @"SELECT D.DriverID,
                            P.FirstName + ' ' + P.SecondName + ' ' + ISNULL(P.ThirdName + ' ', '') + P.LastName AS FullName
                     FROM Drivers D
                     INNER JOIN People P ON D.PersonID = P.PersonID
                     WHERE P.NationalNo = @NationalNo;";

            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@NationalNo", NationalNo);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                if (reader.Read())
                {
                    driverID = Convert.ToInt32(reader["DriverID"]);
                    DriverFullName = reader["FullName"].ToString();
                }
                reader.Close();
            }
            catch { }
            finally { connection.Close(); }

            return driverID;
        }
        public static int GetAccidentsCountByVehicleID(int VehicleID)
        {
            int count = 0;
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
            string query = "SELECT COUNT(*) FROM VehicleAccidents WHERE VehicleID = @VehicleID;";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@VehicleID", VehicleID);

            try
            {
                connection.Open();
                object result = command.ExecuteScalar();
                if (result != null && int.TryParse(result.ToString(), out int total))
                {
                    count = total;
                }
            }
            catch (Exception)
            {
            }
            finally
            {
                connection.Close();
            }

            return count;
        }
    }
}