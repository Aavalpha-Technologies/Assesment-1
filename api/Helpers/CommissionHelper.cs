using AvalphaTechnologies.CommissionCalculator.Controllers;
using AvalphaTechnologies.CommissionCalculator.Helpers.Interfaces;
using AvalphaTechnologies.CommissionCalculator.DTOs.RequestDTOs;

namespace AvalphaTechnologies.CommissionCalculator.Helpers
{
    public class CommissionHelper : ICommissionHelper

    {
       public decimal CalculateAvalphaTechnologiesCommission(CommissionRequestDTO commissionRequestDTO)
        {
           return ((commissionRequestDTO.LocalSalesCount * commissionRequestDTO.AverageSaleAmount * 0.2m)     
                + commissionRequestDTO.ForeignSalesCount * commissionRequestDTO.AverageSaleAmount * 0.35m);
        }

       public decimal CalculateCompetitorCommission(CommissionRequestDTO commissionRequestDTO)
        {
            return ((commissionRequestDTO.LocalSalesCount * commissionRequestDTO.AverageSaleAmount * 0.02m)
                + (commissionRequestDTO.ForeignSalesCount * commissionRequestDTO.AverageSaleAmount * 0.0755m));
        }
    }
}
