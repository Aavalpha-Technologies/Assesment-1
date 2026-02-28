using AvalphaTechnologies.CommissionCalculator.DTOs.RequestDTOs;
namespace AvalphaTechnologies.CommissionCalculator.Helpers.Interfaces
{
    public interface ICommissionHelper
    {
         decimal CalculateAvalphaTechnologiesCommission(CommissionRequestDTO commissionRequest);
         decimal CalculateCompetitorCommission(CommissionRequestDTO commissionRequest);
    }
}
