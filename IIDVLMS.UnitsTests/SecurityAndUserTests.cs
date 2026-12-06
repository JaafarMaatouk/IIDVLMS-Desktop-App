using System;
using System.Security.Cryptography;
using System.Text;
using Xunit;

namespace IIDVLMS.UnitTests
{
    public class SecurityAndUserTests
    {
        private string ComputeSha256Hash(string rawData)
        {
            using (SHA256 sha256Hash = SHA256.Create())
            {
                byte[] bytes = sha256Hash.ComputeHash(Encoding.UTF8.GetBytes(rawData));
                StringBuilder builder = new StringBuilder();
                for (int i = 0; i < bytes.Length; i++)
                {
                    builder.Append(bytes[i].ToString("x2"));
                }
                return builder.ToString();
            }
        }

        [Fact]
        public void Sha256Hash_KnownPassword_ShouldProduce64CharHexDeterministicHash()
        {
            // Arrange
            string password = "Admin@2026";

            // Act
            string hash1 = ComputeSha256Hash(password);
            string hash2 = ComputeSha256Hash(password);

            // Assert
            Assert.Equal(64, hash1.Length);
            Assert.Equal(hash1, hash2);
        }

        [Fact]
        public void Sha256Hash_DifferentPasswords_ShouldProduceDifferentHashes()
        {
            // Arrange & Act
            string hashA = ComputeSha256Hash("Password123");
            string hashB = ComputeSha256Hash("Password124");

            // Assert
            Assert.NotEqual(hashA, hashB);
        }

        [Theory]
        [InlineData("Admin@2026", true, true)]   // كلمة مرور صحيحة وحساب مفعل
        [InlineData("WrongPass!", true, false)] // كلمة مرور خاطئة
        [InlineData("Admin@2026", false, false)] // كلمة مرور صحيحة لكن الحساب معطل
        [InlineData("", true, false)]            // كلمة مرور فارغة
        public void AuthenticationCheck_HashVerificationAndActiveStatus_ShouldEnforceAccessControl(
            string inputPassword, bool isUserActive, bool expectedLoginSuccess)
        {
            // Arrange
            string storedPasswordHash = ComputeSha256Hash("Admin@2026");

            // Act
            string inputHash = ComputeSha256Hash(inputPassword);
            bool isAuthenticated = isUserActive && string.Equals(storedPasswordHash, inputHash, StringComparison.OrdinalIgnoreCase);

            // Assert
            Assert.Equal(expectedLoginSuccess, isAuthenticated);
        }
    }
}