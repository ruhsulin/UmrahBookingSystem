using UmrahBookingSystem.Application.Common.Pricing;

namespace UmrahBookingSystem.Application.Tests.Common.Pricing
{
    public class DepositCalculatorTests
    {
        // Price per traveller, expected deposit: both sides of every bracket edge.
        public static TheoryData<decimal, decimal> BracketEdges => new()
        {
            { 500m, 100m },
            { 500.01m, 150m },
            { 1000m, 150m },
            { 1000.01m, 250m },
            { 1300m, 250m },
            { 1300.01m, 300m },
            { 1600m, 300m },
            { 1600.01m, 350m }, 
            { 1900m, 350m },
            { 1900.01m, 400m }
        };

        [Theory]
        [MemberData(nameof(BracketEdges))]
        public void ForTraveller_AtBracketEdge_ReturnsBracketDeposit(decimal price, decimal expectedDeposit)
        {
            var deposit = DepositCalculator.ForTraveller(price);

            Assert.Equal(expectedDeposit, deposit);
        }

        [Fact]
        public void ForTraveller_PriceBelowSmallestDeposit_ReturnsPrice()
        {
            var deposit = DepositCalculator.ForTraveller(50m);

            Assert.Equal(50m, deposit);
        }
    }
}