using AvalphaTechnologies.CommissionCalculator.Models;

namespace AvalphaTechnologies.CommissionCalculator.Services
{
    public class CommissionService : ICommissionService
    {
        private const decimal AvalphaLocalRate = 0.20m;
        private const decimal AvalphaForeignRate = 0.35m;

        private const decimal CompetitorLocalRate = 0.02m;
        private const decimal CompetitorForeignRate = 0.0755m;

        public CommissionCalculationResponse Calculate(CommissionCalculationRequest request)
        {
            var avalpha = new CommissionBreakdown
            {
                Local = AvalphaLocalRate * request.LocalSalesCount * request.AverageSaleAmount,
                Foreign = AvalphaForeignRate * request.ForeignSalesCount * request.AverageSaleAmount
            };

            var competitor = new CommissionBreakdown
            {
                Local = CompetitorLocalRate * request.LocalSalesCount * request.AverageSaleAmount,
                Foreign = CompetitorForeignRate * request.ForeignSalesCount * request.AverageSaleAmount
            };

            return new CommissionCalculationResponse
            {
                LocalSalesCount = request.LocalSalesCount,
                ForeignSalesCount = request.ForeignSalesCount,
                AverageSaleAmount = request.AverageSaleAmount,
                AvalphaCommission = avalpha,
                CompetitorCommission = competitor
            };
        }
    }
}
