using AvalphaTechnologies.CommissionCalculator.Models;

namespace AvalphaTechnologies.CommissionCalculator.Services
{
    public class CommissionService : ICommissionService
    {
        public CommissionCalculationResponse CalculateCommission(CommissionCalculationRequest request)
        {
            if(request.LocalSalesCount < 0 || request.ForeignSalesCount < 0 || request.AverageSaleAmount < 0)
                throw new ArgumentException("All inputs must be non-negative numbers.");

            //Calculation of avalpha commision
            decimal avalphaLocal = request.LocalSalesCount * request.AverageSaleAmount * 0.20m;
            decimal avalphaForeign = request.ForeignSalesCount * request.AverageSaleAmount * 0.35m;
            decimal avalphaTotal = avalphaLocal + avalphaForeign;

            //Calculation of Competitor's commision
            decimal competitorLocal = request.LocalSalesCount * request.AverageSaleAmount * 0.02m;
            decimal competitorForeign = request.ForeignSalesCount * request.AverageSaleAmount * 0.0755m;
            decimal competitorTotal = competitorLocal + competitorForeign;

            return new CommissionCalculationResponse
            {
                AvalphaTechnologiesCommissionAmount = avalphaTotal,
                CompetitorCommissionAmount = competitorTotal
            };
        }
    }
}