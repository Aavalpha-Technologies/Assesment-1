using avalpha.models.POCO;
using avalpha.models.Requests;
using avalpha.services.Interfaces;
using avalpha.services.Services;
using Microsoft.Extensions.Options;

namespace UnitTestingCommissionProject
{
    public class CommissionServiceTests
    {
        private readonly ICommissionService _commissionService;

        public CommissionServiceTests()
        {
            var settings = new CommissionRateSettings
            {
                AvalphaLocal = 0.20m,
                AvalphaForeign = 0.35m,
                CompetitorLocal = 0.02m,
                CompetitorForeign = 0.0755m
            };

            var options = Options.Create(settings);
            _commissionService = new CommissionService(options);
        }

        [Fact]
        public void Calculate_ReturnsCorrectValues()
        {
            var request = new CommissionCalculationRequest
            {
                LocalSalesCount = 10,
                ForeignSalesCount = 10,
                AverageSaleAmount = 100
            };

            var result = _commissionService.Calculate(request);

            Assert.Equal(200, result.AvalphaCommission.Local);
            Assert.Equal(350, result.AvalphaCommission.Foreign);
            Assert.Equal(550, result.AvalphaCommission.Total);

            Assert.Equal(20, result.CompetitorCommission.Local);
            Assert.Equal(75.5m, result.CompetitorCommission.Foreign);
        }
    }
}
