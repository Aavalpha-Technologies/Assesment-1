using avalpha.models.Requests;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace avalpha.validators
{
    public static class CommissionRequestValidator
    {
        private const decimal MaxAmount = 1_000_000m;

        public static string? Validate(CommissionCalculationRequest request)
        {
            if (request.LocalSalesCount < 0)
                return "LocalSalesCount must be >= 0";

            if (request.ForeignSalesCount < 0)
                return "ForeignSalesCount must be >= 0";

            if (request.AverageSaleAmount < 0)
                return "AverageSaleAmount must be >= 0";

            if (request.AverageSaleAmount > MaxAmount)
                return "AverageSaleAmount exceeds allowed limit";

            return null;
        }
    }
}
