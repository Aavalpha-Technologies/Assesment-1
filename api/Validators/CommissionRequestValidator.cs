using AvalphaTechnologies.CommissionCalculator.Models;

namespace AvalphaTechnologies.CommissionCalculator.Validators
{
    public static class CommissionRequestValidator
    {
        public static string Validate(CommissionCalculationRequest request)
        {
            if (request.LocalSalesCount < 0)
                return "LocalSalesCount must be >= 0";

            if (request.ForeignSalesCount < 0)
                return "ForeignSalesCount must be >= 0";

            if (request.AverageSaleAmount < 0)
                return "AverageSaleAmount must be >= 0";

            if (request.AverageSaleAmount > 1000000)
                return "AverageSaleAmount too large";

            return null;
        }
    }
}
