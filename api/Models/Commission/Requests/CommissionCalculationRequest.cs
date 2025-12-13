using FluentValidation;


namespace AvalphaTechnologies.CommissionCalculator.Models;

public class CommissionCalculationRequest
{
    public int LocalSalesCount { get; set; }
    public int ForeignSalesCount { get; set; }
    public decimal AverageSaleAmount { get; set; }
}

public class CommissionCalculationResponseValidator : AbstractValidator<CommissionCalculationRequest>
{
    public  CommissionCalculationResponseValidator()
    {
        RuleFor(x => x.LocalSalesCount).GreaterThanOrEqualTo(0);
        RuleFor(x => x.ForeignSalesCount).GreaterThanOrEqualTo(0);
        RuleFor(x => x.AverageSaleAmount).GreaterThanOrEqualTo(0);
        RuleFor(x=>x.LocalSalesCount).LessThanOrEqualTo(Constants.MAX_LOCAL_SALES_COUNT);
        RuleFor(x=>x.ForeignSalesCount).LessThanOrEqualTo(Constants.MAX_FOREIGN_SALES_COUNT);
        
    }
}
