using AvalphaTechnologies.CommissionCalculator.Services;
using AvalphaTechnologies.CommissionCalculator.Models;
using Xunit;

namespace AvalphaTechnologies.CommissionCalculator.Tests.Services
{
    public class CommissionServiceTests
    {
        [Fact]
        public void Calculate_ShouldReturnCorrectCommissionValues()
        {
            var service = new CommissionService();
            var input = new CommissionInput
            {
                LocalSalesCount = 10,
                ForeignSalesCount = 10,
                AverageSaleAmount = 100
            };

            var result = service.Calculate(input);

            Assert.Equal(200, result.AvalphaLocal);
            Assert.Equal(350, result.AvalphaForeign);
            Assert.Equal(20, result.CompetitorLocal);
            Assert.Equal(75.5m, result.CompetitorForeign);
        }
    }
}
