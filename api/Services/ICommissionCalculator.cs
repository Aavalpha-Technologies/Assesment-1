namespace AvalphaTechnologies.Services
{
    public interface ICommissionCalculator
    {
        CommissionCalculationResponse Calculate(CommissionCalculationRequest request);
    }
}