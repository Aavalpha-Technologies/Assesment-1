using AvalphaTechnologies.CommissionCalculator.Controllers;

namespace AvalphaTechnologies.CommissionCalculator.Services
{
    public interface ICommissionService
    {
        CommissionCalculationResponse CalculateCommission(CommissionCalculationRequest request);
    }

    public class CommissionService : ICommissionService
    {
        private const decimal AvalphaLocalRate = 0.2m;
        private const decimal AvalphaForeignRate = 0.35m;
        private const decimal CompetitorLocalRate = 0.02m;
        private const decimal CompetitorForeignRate = 0.0755m;

        public CommissionCalculationResponse CalculateCommission(CommissionCalculationRequest request)
        {
            if (request.LocalSalesCount < 0 || request.ForeignSalesCount < 0 || request.AverageSaleAmount <= 0)
                throw new ArgumentException("Sales count and average sale amount must be positive values.");

            var avalphaCommission =
                (request.LocalSalesCount * request.AverageSaleAmount * AvalphaLocalRate) +
                (request.ForeignSalesCount * request.AverageSaleAmount * AvalphaForeignRate);

            var competitorCommission =
                (request.LocalSalesCount * request.AverageSaleAmount * CompetitorLocalRate) +
                (request.ForeignSalesCount * request.AverageSaleAmount * CompetitorForeignRate);

            return new CommissionCalculationResponse
            {
                AvalphaTechnologiesCommissionAmount = Math.Round(avalphaCommission, 2),
                CompetitorCommissionAmount = Math.Round(competitorCommission, 2)
            };
        }
    }

}
