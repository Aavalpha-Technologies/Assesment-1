using avalpha.models.DTOs;
using avalpha.models.Requests;
using avalpha.models.Responses;
using avalpha.services.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace avalpha.services.Services
{
    public sealed class CommissionService : ICommissionService
    {
        private const decimal AvalphaLocalRate = 0.20m;
        private const decimal AvalphaForeignRate = 0.35m;

        private const decimal CompetitorLocalRate = 0.02m;
        private const decimal CompetitorForeignRate = 0.0755m;

        public CommissionCalculationResponse Calculate(CommissionCalculationRequest request)
        {
            var avalphaBreakdown = CalculateBreakdown(
                request.LocalSalesCount,
                request.ForeignSalesCount,
                request.AverageSaleAmount,
                AvalphaLocalRate,
                AvalphaForeignRate
            );

            var competitorBreakdown = CalculateBreakdown(
                request.LocalSalesCount,
                request.ForeignSalesCount,
                request.AverageSaleAmount,
                CompetitorLocalRate,
                CompetitorForeignRate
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
