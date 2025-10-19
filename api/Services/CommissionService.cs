using AvalphaTechnologies.CommissionCalculator.Models;

namespace AvalphaTechnologies.CommissionCalculator.Services
{
    public class CommissionCalculatorService
    {
        private const decimal AvalphaLocalRate = 0.20m;
        private const decimal AvalphaForeignRate = 0.35m;
        private const decimal CompetitorLocalRate = 0.02m;
        private const decimal CompetitorForeignRate = 0.0755m;

        public CommissionCalculationResponse Calculate(CommissionCalculationRequest request)
        {
            var avalphaLocal = AvalphaLocalRate * request.LocalSalesCount * request.AverageSaleAmount;
            var avalphaForeign = AvalphaForeignRate * request.ForeignSalesCount * request.AverageSaleAmount;
            var avalphaTotal = avalphaLocal + avalphaForeign;

            var competitorLocal = CompetitorLocalRate * request.LocalSalesCount * request.AverageSaleAmount;
            var competitorForeign = CompetitorForeignRate * request.ForeignSalesCount * request.AverageSaleAmount;
            var competitorTotal = competitorLocal + competitorForeign;

            return new CommissionCalculationResponse
            {
                AvalphaLocal = decimal.Round(avalphaLocal, 2),
                AvalphaForeign = decimal.Round(avalphaForeign, 2),
                AvalphaTotal = decimal.Round(avalphaTotal, 2),
                CompetitorLocal = decimal.Round(competitorLocal, 2),
                CompetitorForeign = decimal.Round(competitorForeign, 2),
                CompetitorTotal = decimal.Round(competitorTotal, 2)
            };
        }
    }
}
