using System;
using DVLD_DataAccessLayer;
using Xunit;

namespace IIDVLMS.UnitsTests.IntegrationTests
{
    [CollectionDefinition("DatabaseTests", DisableParallelization = true)]
    public class DatabaseTestCollection
    {
    }

    internal static class TestDbGuard
    {
        public static void EnsureUsingTestDatabase()
        {
            string cs = clsDataAccessSettings.ConnectionString;
            Assert.Contains("IIDVLMS_TestDB", cs, StringComparison.OrdinalIgnoreCase);
        }
    }
}