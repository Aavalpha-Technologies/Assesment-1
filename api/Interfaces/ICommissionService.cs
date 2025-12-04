using AvalphaTechnologies.CommissionCalculator.Models;

namespace AvalphaTechnologies.CommissionCalculator.Interfaces
{
    public interface ICommissionService
    {
        CommissionResult Calculate(CommissionInput input);
    }
}
