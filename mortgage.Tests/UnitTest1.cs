using Xunit;
using assignment2.Data;
using assignment2.Services;

namespace assignment2.Tests
{
    public class MortgageCaseTests
    {
        [Fact]
        public void Amount_ValidValue_ShouldSetSuccessfully()
        {
            var mortgage = new MortgageCase();
            mortgage.Amount = 5000m;
            Assert.Equal(5000m, mortgage.Amount);
        }

        [Fact]
        public void Status_Default_ShouldBePending()
        {
            var mortgage = new MortgageCase();
            Assert.Equal("Pending", mortgage.Status);
        }

        [Fact]
        public void Customer_Email_ShouldBeStored()
        {
            var customer = new Customer { Email = "test@example.com", Name = "Test" };
            Assert.Equal("test@example.com", customer.Email);
        }

        [Fact]
        public void Validator_ZeroAmount_Should_BeInvalid()
        {
            Assert.False(MortgageValidator.IsValidAmount(0m));
        }

        [Fact]
        public void Validator_NegativeAmount_Should_BeInvalid()
        {
            Assert.False(MortgageValidator.IsValidAmount(-100m));
        }

        [Fact]
        public void Validator_OneAmount_Should_BeValid()
        {
            Assert.True(MortgageValidator.IsValidAmount(1m));
        }

        [Fact]
        public void Validator_LargeAmount_Should_BeValid()
        {
            Assert.True(MortgageValidator.IsValidAmount(10_000_000m));
        }

        [Fact]
        public void Validator_PendingToApproved_ShouldBeAllowed()
        {
            Assert.True(MortgageValidator.IsValidTransition("Pending", "Approved"));
        }

        [Fact]
        public void Validator_ClosedToApproved_Should_BeRejected()
        {
            Assert.False(MortgageValidator.IsValidTransition("Closed", "Approved"));
        }

        [Fact]
        public void Customer_Name_ShouldBeStored()
        {
            var customer = new Customer { Name = "Alice" };
            Assert.Equal("Alice", customer.Name);
        }

        [Fact]
        public void MortgageCase_CustomerId_ShouldBeSet()
        {
            var mortgage = new MortgageCase { CustomerId = 5 };
            Assert.Equal(5, mortgage.CustomerId);
        }
    }
}