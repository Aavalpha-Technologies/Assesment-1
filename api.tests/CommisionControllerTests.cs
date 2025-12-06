using Xunit;
using Moq;
using Microsoft.AspNetCore.Mvc;
using AvalphaTechnologies.CommissionCalculator.Controllers;
using AvalphaTechnologies.CommissionCalculator.Services;

namespace AvalphaTechnologies.CommissionCalculator.Tests
{
    public class CommisionControllerTests
    {
        private readonly Mock<ICommissionCalculatorService> _mockCalculatorService;
        private readonly CommisionController _controller;

        public CommisionControllerTests()
        {
            _mockCalculatorService = new Mock<ICommissionCalculatorService>();
            _controller = new CommisionController(_mockCalculatorService.Object);
        }

        #region Valid Request Tests

        [Fact]
        public void Calculate_WithValidRequest_ReturnsOkResult()
        {
            var request = new CommissionCalculationRequest
            {
                LocalSalesCount = 10,
                ForeignSalesCount = 10,
                AverageSaleAmount = 100m
            };

            _mockCalculatorService
                .Setup(s => s.CalculateCommissions(10, 10, 100m))
                .Returns((550m, 95.5m));

            var result = _controller.Calculate(request);

            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.NotNull(okResult.Value);

            var response = okResult.Value as CommissionCalculationResponse;
            Assert.NotNull(response);
            Assert.Equal(550m, response.AvalphaTechnologiesCommissionAmount);
            Assert.Equal(95.50m, response.CompetitorCommissionAmount);
        }

        [Fact]
        public void Calculate_WithZeroValues_ReturnsOkResult()
        {
            var request = new CommissionCalculationRequest
            {
                LocalSalesCount = 0,
                ForeignSalesCount = 0,
                AverageSaleAmount = 0m
            };

            _mockCalculatorService
                .Setup(s => s.CalculateCommissions(0, 0, 0m))
                .Returns((0m, 0m));

            var result = _controller.Calculate(request);

            var okResult = Assert.IsType<OkObjectResult>(result);
            var response = okResult.Value as CommissionCalculationResponse;
            Assert.Equal(0m, response.AvalphaTechnologiesCommissionAmount);
            Assert.Equal(0m, response.CompetitorCommissionAmount);
        }

        #endregion

        #region Null Request Tests

        [Fact]
        public void Calculate_WithNullRequest_ReturnsBadRequest()
        {
            CommissionCalculationRequest nullRequest = null;

            var result = _controller.Calculate(nullRequest);

            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
            Assert.NotNull(badRequestResult.Value);
        }

        #endregion

        #region Negative Value Tests

        [Fact]
        public void Calculate_WithNegativeLocalSalesCount_ReturnsBadRequest()
        {
            var request = new CommissionCalculationRequest
            {
                LocalSalesCount = -1,
                ForeignSalesCount = 10,
                AverageSaleAmount = 100m
            };

            var result = _controller.Calculate(request);

            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
            Assert.NotNull(badRequestResult.Value);
        }

        [Fact]
        public void Calculate_WithNegativeForeignSalesCount_ReturnsBadRequest()
        {

            var request = new CommissionCalculationRequest
            {
                LocalSalesCount = 10,
                ForeignSalesCount = -5,
                AverageSaleAmount = 100m
            };

            var result = _controller.Calculate(request);

            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
            Assert.NotNull(badRequestResult.Value);
        }

        [Fact]
        public void Calculate_WithNegativeAverageSaleAmount_ReturnsBadRequest()
        {
            var request = new CommissionCalculationRequest
            {
                LocalSalesCount = 10,
                ForeignSalesCount = 10,
                AverageSaleAmount = -50m
            };

            var result = _controller.Calculate(request);

            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
            Assert.NotNull(badRequestResult.Value);
        }

        #endregion

        #region Maximum Value Tests

        [Fact]
        public void Calculate_WithAverageSaleAmountExceedingMax_ReturnsBadRequest()
        {
            var request = new CommissionCalculationRequest
            {
                LocalSalesCount = 10,
                ForeignSalesCount = 10,
                AverageSaleAmount = 1000001m
            };

            var result = _controller.Calculate(request);

            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
            Assert.NotNull(badRequestResult.Value);
        }

        [Fact]
        public void Calculate_WithLocalSalesCountExceedingMax_ReturnsBadRequest()
        {
            var request = new CommissionCalculationRequest
            {
                LocalSalesCount = 1000001,
                ForeignSalesCount = 10,
                AverageSaleAmount = 100m
            };

            var result = _controller.Calculate(request);

            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
            Assert.NotNull(badRequestResult.Value);
        }

        [Fact]
        public void Calculate_WithForeignSalesCountExceedingMax_ReturnsBadRequest()
        {
            var request = new CommissionCalculationRequest
            {
                LocalSalesCount = 10,
                ForeignSalesCount = 1000001,
                AverageSaleAmount = 100m
            };

            var result = _controller.Calculate(request);

            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
            Assert.NotNull(badRequestResult.Value);
        }

        #endregion

        #region Service Interaction Tests

        [Fact]
        public void Calculate_CallsCalculatorServiceWithCorrectParameters()
        {
            var request = new CommissionCalculationRequest
            {
                LocalSalesCount = 15,
                ForeignSalesCount = 20,
                AverageSaleAmount = 150m
            };

            _mockCalculatorService
                .Setup(s => s.CalculateCommissions(15, 20, 150m))
                .Returns((750m, 100m));

            _controller.Calculate(request);

            _mockCalculatorService.Verify(
                s => s.CalculateCommissions(15, 20, 150m),
                Times.Once);
        }

        #endregion
    }
}
