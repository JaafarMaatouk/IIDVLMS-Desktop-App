using System;
using DVLD_BussnessLayer;
using Xunit;

namespace IIDVLMS.UnitsTests.UnitTests
{
    public class LicenseLogicUnitTests
    {
        [Theory]
        [InlineData(clsLicense.enIssueReason.FirstTime, "First Time")]
        [InlineData(clsLicense.enIssueReason.Renew, "Renew")]
        [InlineData(clsLicense.enIssueReason.DamagedReplacement, "Replacement for Damaged")]
        [InlineData(clsLicense.enIssueReason.LostReplacement, "Replacement for Lost")]
        public void GetIssueReasonText_ValidEnum_ShouldReturnExpectedLabel(
            clsLicense.enIssueReason reason, string expectedText)
        {
            // Act
            string actualText = clsLicense.GetIssueReasonText(reason);

            // Assert
            Assert.Equal(expectedText, actualText);
        }

        [Fact]
        public void IssueReasonText_Property_ShouldMatchStaticHelper()
        {
            // Arrange
            clsLicense license = new clsLicense
            {
                IssueReason = clsLicense.enIssueReason.DamagedReplacement
            };

            // Act & Assert
            Assert.Equal("Replacement for Damaged", license.IssueReasonText);
        }

        [Fact]
        public void IsLicenseExpired_PastDate_ShouldReturnTrue()
        {
            // Arrange
            clsLicense license = new clsLicense
            {
                ExpirationDate = DateTime.Now.AddDays(-1)
            };

            // Act & Assert
            Assert.True(license.IsLicenseExpired());
        }

        [Fact]
        public void IsLicenseExpired_FutureDate_ShouldReturnFalse()
        {
            // Arrange
            clsLicense license = new clsLicense
            {
                ExpirationDate = DateTime.Now.AddDays(1)
            };

            // Act & Assert
            Assert.False(license.IsLicenseExpired());
        }
    }
}