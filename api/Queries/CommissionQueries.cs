using AvalphaTechnologies.CommissionCalculator.Models;
using AvalphaTechnologies.CommissionCalculator.Models.Commision.Responses;
using MediatR;

namespace AvalphaTechnologies.CommissionCalculator.Queries;


public class CalculateCommissionQuery : CommissionCalculationRequest, IRequest<CommissionCalculationResponse>;


internal class
    CalculateCommissionQueryHandler : IRequestHandler<CalculateCommissionQuery, CommissionCalculationResponse>
{
    public Task<CommissionCalculationResponse> Handle(
        CalculateCommissionQuery request,
        CancellationToken cancellationToken)
    {
        var avlaphaCommission = (request.LocalSalesCount * Constants.AVALPHA_LOCAL_RATE * request.AverageSaleAmount)
                                + (request.ForeignSalesCount * Constants.AVALPHA_FOREIGN_RATE *
                                   request.AverageSaleAmount);
        var competitorCommision =
            (request.LocalSalesCount * Constants.COMPETITOR_LOCAL_RATE * request.AverageSaleAmount)
            + (request.ForeignSalesCount * Constants.COMPETITOR_FOREIGN_RATE * request.AverageSaleAmount);

        return Task.FromResult(new CommissionCalculationResponse()
        {
            AvalphaTechnologiesCommissionAmount = avlaphaCommission,
            CompetitorCommissionAmount = competitorCommision
        });
    }
    
}
