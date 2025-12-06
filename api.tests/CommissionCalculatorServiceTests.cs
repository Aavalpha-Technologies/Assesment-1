using Xunit;
using AvalphaTechnologies.CommissionCalculator.Services;

namespace AvalphaTechnologies.CommissionCalculator.Tests
{
    public class CommissionCalculatorServiceTests
    {
        private readonly ICommissionCalculatorService _service;

        public CommissionCalculatorServiceTests()
        {
            _service = new CommissionCalculatorService();
        }

        #region Valid Calculation Tests

        [Fact]
        public void CalculateCommissions_WithValidInputs_ReturnsCorrectAmounts()
        {
            int localSalesCount = 10;
            int foreignSalesCount = 10;
            decimal averageSaleAmount = 100m;

            var (avalpha, competitor) = _service.CalculateCommissions(
                localSalesCount,
                foreignSalesCount,
                averageSaleAmount);
            Assert.Equal(550m, avalpha);
            Assert.Equal(95.50m, competitor);
        }

        [Fact]
        public void CalculateCommissions_WithZeroSales_ReturnsZero()
        {
            int localSalesCount = 0;
            int foreignSalesCount = 0;
            decimal averageSaleAmount = 100m;

            var (avalpha, competitor) = _service.CalculateCommissions(
                localSalesCount,
                foreignSalesCount,
                averageSaleAmount);

            Assert.Equal(0m, avalpha);
            Assert.Equal(0m, competitor);
        }

        [Fact]
        public void CalculateCommissions_WithOnlyLocalSales_CalculatesCorrectly()
        {
            int localSalesCount = 10;
            int foreignSalesCount = 0;
            decimal averageSaleAmount = 100m;

            var (avalpha, competitor) = _service.CalculateCommissions(
                localSalesCount,
                foreignSalesCount,
                averageSaleAmount);


            Assert.Equal(200m, avalpha);
            Assert.Equal(20m, competitor);
        }

        [Fact]
        public void CalculateCommissions_WithOnlyForeignSales_CalculatesCorrectly()
        {
            int localSalesCount = 0;
            int foreignSalesCount = 10;
            decimal averageSaleAmount = 100m;

            var (avalpha, competitor) = _service.CalculateCommissions(
                localSalesCount,
                foreignSalesCount,
                averageSaleAmount);

            Assert.Equal(350m, avalpha);
            Assert.Equal(75.50m, competitor);
        }

        [Fact]
        public void CalculateCommissions_WithDecimalAverageSaleAmount_CalculatesCorrectly()
        {
            int localSalesCount = 5;
            int foreignSalesCount = 5;
            decimal averageSaleAmount = 99.99m;

            var (avalpha, competitor) = _service.CalculateCommissions(
                localSalesCount,
                foreignSalesCount,
                averageSaleAmount);

            Assert.Equal(274.97m, avalpha);
            Assert.Equal(47.75m, competitor);
        }

        [Fact]
        public void CalculateCommissions_WithLargeSalesCount_CalculatesCorrectly()
        {
            int localSalesCount = 1000;
            int foreignSalesCount = 500;
            decimal averageSaleAmount = 1000m;

            var (avalpha, competitor) = _service.CalculateCommissions(
                localSalesCount,
                foreignSalesCount,
                averageSaleAmount);
            Assert.Equal(375000m, avalpha);
            Assert.Equal(57750m, competitor);
        }

        #endregion

        #region Edge Case Tests

        [Theory]
        [InlineData(1, 0, 1)]
        [InlineData(0, 1, 1)]
        [InlineData(100, 100, 0.01)]
        public void CalculateCommissions_WithVariousInputs_CalculatesSuccessfully(
            int localSalesCount,
            int foreignSalesCount,
            decimal averageSaleAmount)
        {
            var (avalpha, competitor) = _service.CalculateCommissions(
                localSalesCount,
                foreignSalesCount,
                averageSaleAmount);

            Assert.True(avalpha >= 0);
            Assert.True(competitor >= 0);

            Assert.True(avalpha > competitor || (avalpha == 0 && competitor == 0));
        }

        [Fact]
        public void CalculateCommissions_ResultsAreRoundedToTwoDecimals()
        {
            int localSalesCount = 3;
            int foreignSalesCount = 3;
            decimal averageSaleAmount = 33.33m;

            var (avalpha, competitor) = _service.CalculateCommissions(
                localSalesCount,
                foreignSalesCount,
                averageSaleAmount);

            var avalphaParts = avalpha.ToString().Split('.');
            var competitorParts = competitor.ToString().Split('.');

            if (avalphaParts.Length > 1)
                Assert.True(avalphaParts[1].Length <= 2);
            if (competitorParts.Length > 1)
                Assert.True(competitorParts[1].Length <= 2);
        }

        [Fact]
        public void CalculateCommissions_AvalphaShouldAlwaysBeGreaterThanOrEqualToCompetitor()
        {
            var testCases = new[]
            {
                (10, 10, 100m),
                (5, 0, 200m),
                (0, 5, 150m),
                (100, 50, 50m)
            };

            foreach (var (local, foreign, avgAmount) in testCases)
            {
                var (avalpha, competitor) = _service.CalculateCommissions(local, foreign, avgAmount);

                Assert.True(avalpha >= competitor,
                    $"Avalpha ({avalpha}) should be >= Competitor ({competitor}) " +
                    $"for inputs: local={local}, foreign={foreign}, avgAmount={avgAmount}");
            }
        }

        #endregion
    }
}
