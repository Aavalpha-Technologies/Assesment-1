using Xunit;
using AvalphaTechnologies.CommissionCalculator.Models;
using AvalphaTechnologies.CommissionCalculator.Services;

namespace CommissionCalculator.Tests
{
    public class CommissionTests
    {
        [Fact]
        public void Calculate_10Local_10Foreign_100Amount_Returns550And95()
        {
            var service = new CommissionCalculatorService();
            var request = new CommissionCalculationRequest
            {
                LocalSalesCount = 10,
                ForeignSalesCount = 10,
                AverageSaleAmount = 100
            };

            var result = service.Calculate(request);

            Assert.Equal(550.00m, result.AvalphaTotal);
            Assert.Equal(95.50m, result.CompetitorTotal);
        }

        [Fact]
        public void Calculate_ZeroValues_ReturnsZero()
        {
            var service = new CommissionCalculatorService();
            var request = new CommissionCalculationRequest
            {
                LocalSalesCount = 0,
                ForeignSalesCount = 0,
                AverageSaleAmount = 0
            };

            var result = service.Calculate(request);

            Assert.Equal(0m, result.AvalphaTotal);
            Assert.Equal(0m, result.CompetitorTotal);
        }

        [Fact]
        public void Calculate_5Local_5Foreign_50Amount_Returns137AndCompetitor()
        {
            var service = new CommissionCalculatorService();
            var request = new CommissionCalculationRequest
            {
                LocalSalesCount = 5,
                ForeignSalesCount = 5,
                AverageSaleAmount = 50
            };

            var result = service.Calculate(request);

            Assert.Equal(137.50m, result.AvalphaTotal);
            Assert.Equal(23.88m, result.CompetitorTotal);
        }
    }
}