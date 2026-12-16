namespace UmrahBookingSystem.Application.Common.Pricing
{
    // Deposit brackets per traveller.
    // For a guardian, pass the guardian's price + the infant's price.
    public static class DepositCalculator
    {
        private const decimal LastFixedBracketLimit = 1600m;
        private const decimal LastFixedBracketDeposit = 300m;
        private const decimal StepSize = 300m;
        private const decimal StepDeposit = 50m;

        public static decimal ForTraveller(decimal price)
        {
            decimal deposit = price switch
            {
                <= 500m => 100m,
                <= 1000m => 150m,
                <= 1300m => 250m,
                <= LastFixedBracketLimit => LastFixedBracketDeposit,
                _ => LastFixedBracketDeposit
                     + StepDeposit * Math.Ceiling((price - LastFixedBracketLimit) / StepSize)
            };

            // A deposit is never more than the price itself.
            return Math.Min(deposit, price);
        }
    }
}