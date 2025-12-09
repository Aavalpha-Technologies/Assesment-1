using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace avalpha.models.Requests
{
    public sealed class CommissionCalculationRequest
    {
        public int LocalSalesCount { get; init; }
        public int ForeignSalesCount { get; init; }
        public decimal AverageSaleAmount { get; init; }
    }
}
