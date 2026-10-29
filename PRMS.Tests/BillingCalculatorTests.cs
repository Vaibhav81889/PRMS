using PRMS;
using Xunit;

namespace PRMS.Tests
{
    public class BillingCalculatorTests
    {
        [Fact]
        public void CalculateSubtotal_AddsAllCharges()
        {
            decimal result = BillingCalculator.CalculateSubtotal(500, 300, 150, 0);
            Assert.Equal(950m, result);
        }

        [Fact]
        public void CalculateSubtotal_ReturnsZero_WhenAllZero()
        {
            decimal result = BillingCalculator.CalculateSubtotal(0, 0, 0, 0);
            Assert.Equal(0m, result);
        }

        [Fact]
        public void CalculateTotal_AppliesDiscountAndTax()
        {
            decimal result = BillingCalculator.CalculateTotal(950, 50, 20);
            Assert.Equal(920m, result);
        }

        [Fact]
        public void CalculateTotal_WithNoDiscountOrTax_ReturnsSubtotal()
        {
            decimal result = BillingCalculator.CalculateTotal(1000, 0, 0);
            Assert.Equal(1000m, result);
        }
    }
}