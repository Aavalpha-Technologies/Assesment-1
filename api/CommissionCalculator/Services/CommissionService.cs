using CommissionCalculator.Models;

namespace CommissionCalculator.Services;

public interface ICommissionService
{
    CommissionResponse CalculateCommission(CommissionRequest request);
}

public class CommissionService : ICommissionService
{
    private readonly ILogger<CommissionService> _logger;

    public CommissionService(ILogger<CommissionService> logger)
    {
        _logger = logger;
    }

    public CommissionResponse CalculateCommission(CommissionRequest request)
    {
        ValidateRequest(request);

        var avalphaCommission = CalculateCommissionForProvider(
            request,
            CommissionConstants.Avalpha.LocalRate,
            CommissionConstants.Avalpha.ForeignRate);

        var competitorCommission = CalculateCommissionForProvider(
            request,
            CommissionConstants.Competitor.LocalRate,
            CommissionConstants.Competitor.ForeignRate);

        var savings = avalphaCommission.Total - competitorCommission.Total;
        var savingsPercentage = avalphaCommission.Total > 0
            ? (savings / avalphaCommission.Total) * 100
            : 0;

        return new CommissionResponse
        {
            AvalphaCommission = avalphaCommission,
            CompetitorCommission = competitorCommission,
            Savings = savings,
            SavingsPercentage = savingsPercentage
        };
    }

    private CommissionBreakdown CalculateCommissionForProvider(
        CommissionRequest request,
        decimal localRate,
        decimal foreignRate)
    {
        var localCommission = CalculateCommission(
            request.LocalSalesCount,
            request.AverageSaleAmount,
            localRate);

        var foreignCommission = CalculateCommission(
            request.ForeignSalesCount,
            request.AverageSaleAmount,
            foreignRate);

        return new CommissionBreakdown
        {
            Local = localCommission,
            Foreign = foreignCommission,
            Total = localCommission + foreignCommission
        };
    }

    private decimal CalculateCommission(int salesCount, decimal averageAmount, decimal rate)
    {
        return Math.Round(salesCount * averageAmount * rate, 2, MidpointRounding.AwayFromZero);
    }

    private void ValidateRequest(CommissionRequest request)
    {
        if (request == null)
        {
            throw new ArgumentNullException(nameof(request), "Request cannot be null");
        }

        if (request.LocalSalesCount < 0)
        {
            throw new ArgumentException("Local sales count cannot be negative", nameof(request.LocalSalesCount));
        }

        if (request.ForeignSalesCount < 0)
        {
            throw new ArgumentException("Foreign sales count cannot be negative", nameof(request.ForeignSalesCount));
        }

        if (request.AverageSaleAmount <= 0)
        {
            throw new ArgumentException("Average sale amount must be greater than zero", nameof(request.AverageSaleAmount));
        }

        if (request.LocalSalesCount == 0 && request.ForeignSalesCount == 0)
        {
            throw new ArgumentException("At least one sales count must be greater than zero");
        }
    }
}