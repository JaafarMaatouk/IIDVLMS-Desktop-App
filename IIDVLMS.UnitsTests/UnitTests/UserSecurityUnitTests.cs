using DVLD_BussnessLayer;
using Xunit;

namespace IIDVLMS.UnitsTests.UnitTests
{
    public class UserSecurityUnitTests
    {
        [Theory]
        [InlineData("abc", "ba7816bf8f01cfea414140de5dae2223b00361a396177a9cb410ff61f20015ad")]
        [InlineData("hello", "2cf24dba5fb0a30e26e83b2ac5b9e29e1b161e5c1fa7425e73043362938b9824")]
        [InlineData("1234", "03ac674216f3e15c761ee1a5e255f067953623c8b388b4459e13f978d7c846f4")]
        public void ComputeHash_KnownPlainText_ShouldReturnExactSha256LowerHex(string input, string expectedHash)
        {
            // Act
            string actualHash = clsUser.ComputeHash(input);

            // Assert
            Assert.Equal(expectedHash, actualHash);
            Assert.Equal(64, actualHash.Length);
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        public void ComputeHash_NullOrEmpty_ShouldReturnEmptyString(string input)
        {
            // Act
            string actualHash = clsUser.ComputeHash(input);

            // Assert
            Assert.Equal("", actualHash);
        }

        [Fact]
        public void ComputeHash_CaseDifference_ShouldProduceDifferentHashes()
        {
            // Act
            string lower = clsUser.ComputeHash("admin");
            string upper = clsUser.ComputeHash("Admin");

            // Assert
            Assert.NotEqual(lower, upper);
        }

        [Fact]
        public void ComputeHash_ArabicInput_ShouldReturnValid64CharHexHash()
        {
            // Act
            string hash1 = clsUser.ComputeHash("كلمة_سر_تجريبية");
            string hash2 = clsUser.ComputeHash("كلمة_سر_تجريبية");

            // Assert
            Assert.Equal(64, hash1.Length);
            Assert.Equal(hash1, hash2);
        }
    }
}