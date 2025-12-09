using avalpha.models.DTOs;
using avalpha.models.POCO;
using avalpha.models.Requests;
using avalpha.models.Responses;
using avalpha.services.Interfaces;
using Microsoft.Extensions.Options;

namespace avalpha.services.Services
{
    public sealed class CommissionService : ICommissionService
    {
        //private const decimal AvalphaLocalRate = 0.20m;
        //private const decimal AvalphaForeignRate = 0.35m;

        //private const decimal CompetitorLocalRate = 0.02m;
        //private const decimal CompetitorForeignRate = 0.0755m;


        private readonly CommissionRateSettings _rates;

        public CommissionService(IOptions<CommissionRateSettings> options)
        {
            _rates = options.Value;
        }

        public CommissionCalculationResponse Calculate(CommissionCalculationRequest request)
        {
            var avalphaBreakdown = CalculateBreakdown(
                request.LocalSalesCount,
                request.ForeignSalesCount,
                request.AverageSaleAmount,
               _rates.AvalphaLocal,
                _rates.AvalphaForeign
            );

            var competitorBreakdown = CalculateBreakdown(
                request.LocalSalesCount,
                request.ForeignSalesCount,
                request.AverageSaleAmount,
                 _rates.CompetitorLocal,
                _rates.CompetitorForeign
            );

            return new CommissionCalculationResponse
            {
                LocalSalesCount = request.LocalSalesCount,
                ForeignSalesCount = request.ForeignSalesCount,
                AverageSaleAmount = request.AverageSaleAmount,
                AvalphaCommission = avalphaBreakdown,
                CompetitorCommission = competitorBreakdown
            };
        }

        private static CommissionBreakdown CalculateBreakdown(
            int localCount,
            int foreignCount,
            decimal averageAmount,
            decimal localRate,
            decimal foreignRate)
        {
            return new CommissionBreakdown
            {
                Local = localRate * localCount * averageAmount,
                Foreign = foreignRate * foreignCount * averageAmount
            };
        }
    }
}
