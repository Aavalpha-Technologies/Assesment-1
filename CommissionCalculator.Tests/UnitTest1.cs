using AvalphaTechnologies.CommissionCalculator.DTOs.RequestDTOs;
using AvalphaTechnologies.CommissionCalculator.Helpers;
using AvalphaTechnologies.CommissionCalculator.Helpers.Interfaces;

namespace CommissionCalculator.Tests
{
    public class CommissionCalculatorTests
    {
        private readonly CommissionHelper helper;
        public CommissionCalculatorTests()
        {
            helper = new CommissionHelper();
        }
        [Fact]
        public void CommissionCalculatorGeneratesCorrectResult()
        {
            var request = new CommissionRequestDTO
            {
                LocalSalesCount = 10,
                ForeignSalesCount = 10,
                AverageSaleAmount = 100
            };

            var result1 = helper.CalculateCompetitorCommission(request);
            var result2 = helper.CalculateAvalphaTechnologiesCommission(request);

            Assert.Equal(550, result2);
            Assert.Equal(95.5m, result1);
        }
    }
}