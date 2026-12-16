using Xunit;
using assignment2.Data;

namespace assignment2.Tests
{
    public class MortgageCaseTests
    {

        [Fact]
        public void Amount_ValidValue_ShouldSetSuccessfully()
        {
            var mortgage = new MortgageCase();

            mortgage.Amount = 5000;

            Assert.Equal(5000, mortgage.Amount);
        }

        [Fact]
        public void Status_Default_ShouldBePending()
        {
            var mortgage = new MortgageCase();
            Assert.Equal("Pending", mortgage.Status);
        }

        [Fact]
        public void CustomerId_ShouldSetCorrectly()
        {
            var mortgage = new MortgageCase { CustomerId = 5 };
            Assert.Equal(5, mortgage.CustomerId);
        }

    }
}