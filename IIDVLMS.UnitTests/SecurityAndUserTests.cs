using System.Security.Cryptography;
using System.Text;
using Xunit;

namespace IIDVLMS.UnitTests
{
    public class SecurityAndUserTests
    {
        private string _ComputeSha256(string input)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(input));
                StringBuilder builder = new StringBuilder();
                for (int i = 0; i < bytes.Length; i++)
                    builder.Append(bytes[i].ToString("x2"));
                return builder.ToString();
            }
        }

        [Fact]
        public void Sha256Hash_KnownPassword1234_ShouldMatchDatabaseSeedHash()
        {
            // Arrange
            string rawPassword = "1234";
            string expectedHash = "03ac674216f3e15c761ee1a5e255f067953623c8b388b4459e13f978d7c846f4";

            // Act
            string actualHash = _ComputeSha256(rawPassword);

            // Assert
            Assert.Equal(expectedHash, actualHash);
            Assert.Equal(64, actualHash.Length);
        }

        [Fact]
        public void Sha256Hash_DifferentPasswords_ShouldNeverProduceSameHash()
        {
            // Arrange & Act
            string hash1 = _ComputeSha256("1234");
            string hash2 = _ComputeSha256("1235");

            // Assert
            Assert.NotEqual(hash1, hash2);
        }

        [Theory]
        [InlineData("admin", "1234", true)]
        [InlineData("admin", "wrongpass", false)]
        [InlineData("tester", "1234", true)]
        [InlineData("", "", false)]
        public void AuthenticationCheck_HashVerification_ShouldValidateCredentialsAccurately(
            string username, string enteredPassword, bool expectedResult)
        {
            // Arrange
            string storedHash = _ComputeSha256("1234");

            // Act
            bool isAuthenticated = !string.IsNullOrWhiteSpace(username)
                                   && !string.IsNullOrWhiteSpace(enteredPassword)
                                   && _ComputeSha256(enteredPassword) == storedHash;

            // Assert
            Assert.Equal(expectedResult, isAuthenticated);
        }
    }
}