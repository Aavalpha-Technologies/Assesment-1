namespace AvalphaTechnologies.Services
{
    public class CommissionCalculator : ICommissionCalculator
    {
        public CommissionCalculationResponse Calculate(CommissionCalculationRequest request)
        {
            var localCommission = request.LocalSalesCount * request.AverageSaleAmount * 0.20m;
            var foreignCommission = request.ForeignSalesCount * request.AverageSaleAmount * 0.35m;
            var avalphaTotal = localCommission + foreignCommission;

            var competitorLocal = request.LocalSalesCount * request.AverageSaleAmount * 0.02m;
            var competitorForeign = request.ForeignSalesCount * request.AverageSaleAmount * 0.0755m;
            var competitorTotal = competitorLocal + competitorForeign;

            return new CommissionCalculationResponse
            {
                AvalphaTechnologiesCommissionAmount = Math.Round(avalphaTotal, 2),
                CompetitorCommissionAmount = Math.Round(competitorTotal, 2)
            };
        }
    }
}