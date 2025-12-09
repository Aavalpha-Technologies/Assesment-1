using avalpha.models.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace avalpha.models.Responses
{
    public sealed class CommissionCalculationResponse
    {
        public int LocalSalesCount { get; init; }
        public int ForeignSalesCount { get; init; }
        public decimal AverageSaleAmount { get; init; }

        public CommissionBreakdown AvalphaCommission { get; init; }
        public CommissionBreakdown CompetitorCommission { get; init; }
    }
}
