namespace AvalphaTechnologies.CommissionCalculator.Services
{
    public interface ICommissionCalculatorService
    {
        (decimal AvalphaTechnologies, decimal Competitor) CalculateCommissions(
            int localSalesCount,
            int foreignSalesCount,
            decimal averageSaleAmount);
    }
    public class CommissionCalculatorService : ICommissionCalculatorService
    {
        private const decimal AvalphaTechnologiesLocalRate = 0.20m;
        private const decimal AvalphaTechnologiesForeignRate = 0.35m;
        private const decimal CompetitorLocalRate = 0.02m;
        private const decimal CompetitorForeignRate = 0.0755m;

        public (decimal AvalphaTechnologies, decimal Competitor) CalculateCommissions(
            int localSalesCount,
            int foreignSalesCount,
            decimal averageSaleAmount)
        {
            // Calculate Avalpha Technologies commission
            decimal avalphaTechnologiesCommission =
                (localSalesCount * averageSaleAmount * AvalphaTechnologiesLocalRate) +
                (foreignSalesCount * averageSaleAmount * AvalphaTechnologiesForeignRate);

            // Calculate Competitor commission
            decimal competitorCommission =
                (localSalesCount * averageSaleAmount * CompetitorLocalRate) +
                (foreignSalesCount * averageSaleAmount * CompetitorForeignRate);

            return (
                Math.Round(avalphaTechnologiesCommission, 2),
                Math.Round(competitorCommission, 2)
            );
        }
    }
}
