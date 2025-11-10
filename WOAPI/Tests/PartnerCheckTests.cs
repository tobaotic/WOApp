using Xunit;
using FluentAssertions;
using WOAPI.Helpers;
using WOAPI.Models;

namespace WOAPI.Tests
{
    public class PartnerCheckTests
    {
        private Partner CreateValidPartner()
        {
            return new Partner
            {
                FirstName = "John",
                LastName = "Doe",
                PartnerNumber = "12345678901234567890",
                CroatianPIN = "61817894937", // A valid OIB structure
                ExternalCode = "EXTCODE123",
                PartnerTypeId = 1,
                Gender = "M",
                Address = "Some Address",
                CreateByUser = "test",
                IsForeign = false,
                CreatedAtUtc = "2023-01-01"
            };
        }

        [Fact]
        public void IsPartnerValidBeforeSaveAsync_WithValidPartner_ShouldReturnEmptyString()
        {
            // Arrange
            var partner = CreateValidPartner();

            // Act
            var result = PartnerCheck.IsPartnerValidBeforeSaveAsync(partner);

            // Assert
            result.Should().BeEmpty();
        }

        [Fact]
        public void IsPartnerValidBeforeSaveAsync_WithNullPartner_ShouldReturnErrorMessage()
        {
            // Arrange
            Partner partner = null;

            // Act
            var result = PartnerCheck.IsPartnerValidBeforeSaveAsync(partner);

            // Assert
            result.Should().Be("Partner is empty.");
        }

        [Theory]
        [InlineData("A", "Invalid First name.")]
        [InlineData("ThisNameIsWayTooLongAndShouldFailValidationAsItExceedsTheMaximumAllowedLengthOfTwoHundredAndFiftyFiveCharactersWhichIsQuiteALotWhenYouThinkAboutItButRulesAreRulesAndWeMustAdhereToThemOtherwiseChaosWouldEnsuingAndWeCannotHaveThatInOurSystemOrCanWePerhapsThisIsADeeperPhilosophicalQuestion", "Invalid First name.")]
        [InlineData("John!", "Invalid character in First name.")]
        public void IsPartnerValidBeforeSaveAsync_WithInvalidFirstName_ShouldReturnErrorMessage(string firstName, string expectedError)
        {
            // Arrange
            var partner = CreateValidPartner();
            partner.FirstName = firstName;

            // Act
            var result = PartnerCheck.IsPartnerValidBeforeSaveAsync(partner);

            // Assert
            result.Should().Be(expectedError);
        }

        [Theory]
        [InlineData("D", "Invalid Last name.")]
        [InlineData("ThisNameIsWayTooLongAndShouldFailValidationAsItExceedsTheMaximumAllowedLengthOfTwoHundredAndFiftyFiveCharactersWhichIsQuiteALotWhenYouThinkAboutItButRulesAreRulesAndWeMustAdhereToThemOtherwiseChaosWouldEnsuingAndWeCannotHaveThatInOurSystemOrCanWePerhapsThisIsADeeperPhilosophicalQuestion", "Invalid Last name.")]
        [InlineData("Doe$", "Invalid character in Last name.")]
        public void IsPartnerValidBeforeSaveAsync_WithInvalidLastName_ShouldReturnErrorMessage(string lastName, string expectedError)
        {
            // Arrange
            var partner = CreateValidPartner();
            partner.LastName = lastName;

            // Act
            var result = PartnerCheck.IsPartnerValidBeforeSaveAsync(partner);

            // Assert
            result.Should().Be(expectedError);
        }


        [Theory]
        [InlineData("12345", "Partner Number is wrong.")]
        [InlineData("1234567890123456789A", "Partner Number is wrong.")]
        [InlineData("123456789012345678901", "Partner Number is wrong.")]
        public void IsPartnerValidBeforeSaveAsync_WithInvalidPartnerNumber_ShouldReturnErrorMessage(string partnerNumber, string expectedError)
        {
            // Arrange
            var partner = CreateValidPartner();
            partner.PartnerNumber = partnerNumber;

            // Act
            var result = PartnerCheck.IsPartnerValidBeforeSaveAsync(partner);

            // Assert
            result.Should().Be(expectedError);
        }

        [Fact]
        public void IsPartnerValidBeforeSaveAsync_WithInvalidExternalCode_ShouldReturnErrorMessage()
        {
            // Arrange
            var partner = CreateValidPartner();
            partner.ExternalCode = "EXT-CODE!";

            // Act
            var result = PartnerCheck.IsPartnerValidBeforeSaveAsync(partner);

            // Assert
            result.Should().Be("Invalid character in External Code.");
        }

        [Fact]
        public void IsPartnerValidBeforeSaveAsync_WithInvalidCroatianOIB_ShouldReturnErrorMessage()
        {
            // Arrange
            var partner = CreateValidPartner();
            partner.CroatianPIN = "12345"; // Invalid OIB

            // Act
            var result = PartnerCheck.IsPartnerValidBeforeSaveAsync(partner);

            // Assert
            result.Should().Be("OIB is wrong.");
        }

        [Theory]
        [InlineData(0)]
        [InlineData(3)]
        public void IsPartnerValidBeforeSaveAsync_WithInvalidPartnerTypeId_ShouldReturnErrorMessage(int typeId)
        {
            // Arrange
            var partner = CreateValidPartner();
            partner.PartnerTypeId = typeId;

            // Act
            var result = PartnerCheck.IsPartnerValidBeforeSaveAsync(partner);

            // Assert
            result.Should().Be("Partner Type is wrong.");
        }

        [Fact]
        public void IsPartnerValidBeforeSaveAsync_WithInvalidGender_ShouldReturnErrorMessage()
        {
            // Arrange
            var partner = CreateValidPartner();
            partner.Gender = "A";

            // Act
            var result = PartnerCheck.IsPartnerValidBeforeSaveAsync(partner);

            // Assert
            result.Should().Be("Gender is wrong.");
        }
    }
}
