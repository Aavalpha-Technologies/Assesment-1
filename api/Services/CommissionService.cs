using AvalphaTechnologies.CommissionCalculator.Interfaces;
using AvalphaTechnologies.CommissionCalculator.Models;

namespace AvalphaTechnologies.CommissionCalculator.Services
{
    public class CommissionService : ICommissionService
    {
        private const decimal AvalphaLocalRate = 0.20m;
        private const decimal AvalphaForeignRate = 0.35m;
        private const decimal CompetitorLocalRate = 0.02m;
        private const decimal CompetitorForeignRate = 0.0755m;

        public CommissionResult Calculate(CommissionInput input)
        {
            Validate(input);

            var avalphaLocal = input.LocalSalesCount * input.AverageSaleAmount * AvalphaLocalRate;
            var avalphaForeign = input.ForeignSalesCount * input.AverageSaleAmount * AvalphaForeignRate;
            var competitorLocal = input.LocalSalesCount * input.AverageSaleAmount * CompetitorLocalRate;
            var competitorForeign = input.ForeignSalesCount * input.AverageSaleAmount * CompetitorForeignRate;

            return new CommissionResult
            {
                AvalphaLocal = avalphaLocal,
                AvalphaForeign = avalphaForeign,
                AvalphaTotal = avalphaLocal + avalphaForeign,

                CompetitorLocal = competitorLocal,
                CompetitorForeign = competitorForeign,
                CompetitorTotal = competitorLocal + competitorForeign
            };
        }

        private void Validate(CommissionInput input)
        {
            if (input.LocalSalesCount < 0 || input.ForeignSalesCount < 0 || input.AverageSaleAmount < 0)
                throw new ArgumentException("Sales counts and average amount must be non-negative.");

            if (input.LocalSalesCount > 1_000_000 || input.ForeignSalesCount > 1_000_000 || input.AverageSaleAmount > 1_000_000)
                throw new ArgumentException("Input value exceeds the maximum allowed limit (1,000,000).");
        }
    }
}
