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
        RuleFor(x => x.LocalSalesCount).GreaterThanOrEqualTo(0).WithMessage("LocalSalesCount must be greater than or equal 0");
        RuleFor(x => x.ForeignSalesCount).GreaterThanOrEqualTo(0).WithMessage("ForeignSalesCount must be greater than or equal 0");
        RuleFor(x => x.AverageSaleAmount).GreaterThanOrEqualTo(0).WithMessage("AverageSaleAmount must be greater than or equal 0");
        RuleFor(x=>x.LocalSalesCount).LessThanOrEqualTo(Constants.MAX_LOCAL_SALES_COUNT).WithMessage("LocalSalesCount must be less than or equal " + Constants.MAX_LOCAL_SALES_COUNT);
        RuleFor(x=>x.ForeignSalesCount).LessThanOrEqualTo(Constants.MAX_FOREIGN_SALES_COUNT).WithMessage("ForeignSalesCount must be less than or equal " + Constants.MAX_FOREIGN_SALES_COUNT);
        
    }
}
