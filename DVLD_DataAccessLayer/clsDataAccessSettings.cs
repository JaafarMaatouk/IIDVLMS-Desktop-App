using System.Configuration;

namespace DVLD_DataAccessLayer
{
    public static class clsDataAccessSettings
    {
        public static string ConnectionString
        {
            get
            {
                var configSetting = ConfigurationManager.ConnectionStrings["IIDVLMS_DB"];
                if (configSetting != null && !string.IsNullOrWhiteSpace(configSetting.ConnectionString))
                {
                    return configSetting.ConnectionString;
                }

                throw new ConfigurationErrorsException("Connection string 'IIDVLMS_DB' was not found in App.config.");
            }
        }
    }
}