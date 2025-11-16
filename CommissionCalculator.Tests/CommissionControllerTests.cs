using AvalphaTechnologies.CommissionCalculator.Controllers;
using Microsoft.AspNetCore.Mvc;
using Xunit;

namespace CommissionCalculator.Tests
{
    public class CommissionControllerTests
    {
        private readonly CommissionCalculator _controller;

        public CommissionControllerTests()
        {
            _controller = new CommissionController();
        }

        // -------------------------
        // SUCCESS CASE
        // -------------------------
        [Fact]
        public void Calculate_ValidInput_ReturnsCorrectCommission()
        {
            // Arrange
            var request = new CommissionCalculationRequest
            {
                LocalSalesCount = 10,
                ForeignSalesCount = 5,
                AverageSaleAmount = 100
            };

            // Act
            var result = _controller.Calculate(request) as OkObjectResult;
            var response = result?.Value as CommissionCalculationResponse;

            // Assert
            Assert.NotNull(result);
            Assert.Equal(200, result.StatusCode);

            Assert.Equal(10 * 100 * 0.20m, response.AvalphaLocal);
            Assert.Equal(5 * 100 * 0.35m, response.AvalphaForeign);
            Assert.Equal(response.AvalphaLocal + response.AvalphaForeign, response.AvalphaTechnologiesCommissionAmount);

            Assert.Equal(10 * 100 * 0.02m, response.CompetitorLocal);
            Assert.Equal(5 * 100 * 0.0755m, response.CompetitorForeign);
            Assert.Equal(response.CompetitorLocal + response.CompetitorForeign, response.CompetitorCommissionAmount);
        }

        // -------------------------
        // VALIDATION TESTS
        // -------------------------

        [Fact]
        public void Calculate_NullRequest_ReturnsBadRequest()
        {
            var result = _controller.Calculate(null) as BadRequestObjectResult;

            Assert.NotNull(result);
            Assert.Equal(400, result.StatusCode);
            Assert.Equal("Request body cannot be null.", result.Value);
        }

        [Fact]
        public void Calculate_NegativeLocalSales_ReturnsBadRequest()
        {
            var request = new CommissionCalculationRequest
            {
                LocalSalesCount = -1,
                ForeignSalesCount = 0,
                AverageSaleAmount = 100
            };

            var result = _controller.Calculate(request) as BadRequestObjectResult;

            Assert.NotNull(result);
            Assert.Equal("LocalSalesCount and ForeignSalesCount must be >= 0.", result.Value);
        }

        [Fact]
        public void Calculate_ExceedsMaxSalesCount_ReturnsBadRequest()
        {
            var request = new CommissionCalculationRequest
            {
                LocalSalesCount = 2_000_000, // exceeds 1,000,000
                ForeignSalesCount = 0,
                AverageSaleAmount = 100
            };

            var result = _controller.Calculate(request) as BadRequestObjectResult;

            Assert.NotNull(result);
            Assert.Contains("Sales counts must be <=", result.Value.ToString());
        }

        [Fact]
        public void Calculate_ZeroAverageSale_ReturnsBadRequest()
        {
            var request = new CommissionCalculationRequest
            {
                LocalSalesCount = 10,
                ForeignSalesCount = 10,
                AverageSaleAmount = 0
            };

            var result = _controller.Calculate(request) as BadRequestObjectResult;

            Assert.NotNull(result);
            Assert.Equal("AverageSaleAmount must be > 0.", result.Value);
        }

        [Fact]
        public void Calculate_ExceedsMaxAverageSale_ReturnsBadRequest()
        {
            var request = new CommissionCalculationRequest
            {
                LocalSalesCount = 10,
                ForeignSalesCount = 10,
                AverageSaleAmount = 20_000_000 // exceeds 10,000,000
            };

            var result = _controller.Calculate(request) as BadRequestObjectResult;

            Assert.NotNull(result);
            Assert.Contains("AverageSaleAmount must be <=", result.Value.ToString());
        }

        [Fact]
        public void Calculate_ZeroSales_ReturnsZeroCommission()
        {
            var request = new CommissionCalculationRequest
            {
                LocalSalesCount = 0,
                ForeignSalesCount = 0,
                AverageSaleAmount = 100
            };

            var result = _controller.Calculate(request) as OkObjectResult;
            var response = result.Value as CommissionCalculationResponse;

            Assert.Equal(0, response.AvalphaLocal);
            Assert.Equal(0, response.AvalphaForeign);
            Assert.Equal(0, response.AvalphaTechnologiesCommissionAmount);
        }
    }
}
