using AvalphaTechnologies.CommissionCalculator.Controllers;
using AvalphaTechnologies.CommissionCalculator.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;

namespace AvalphaTechnologies.CommissionCalculator.Tests
{
    public class CommissionControllerTests
    {
        [Fact]
        public void Calculate_ShouldReturnCorrectCommissions()
        {
            // Arrange
            var commissionServiceMock = new Mock<ICommissionService>();
            commissionServiceMock
                .Setup(s => s.CalculateCommission(It.IsAny<CommissionCalculationRequest>()))
                .Returns((CommissionCalculationRequest req) => new CommissionCalculationResponse
                {
                    AvalphaTechnologiesCommissionAmount = req.LocalSalesCount * req.AverageSaleAmount * 0.2m +
                                                          req.ForeignSalesCount * req.AverageSaleAmount * 0.35m,
                    CompetitorCommissionAmount = req.LocalSalesCount * req.AverageSaleAmount * 0.02m +
                                                req.ForeignSalesCount * req.AverageSaleAmount * 0.0755m
                });

            var loggerMock = new Mock<ILogger<CommissionController>>();
            var controller = new CommissionController(commissionServiceMock.Object, loggerMock.Object);

            var request = new CommissionCalculationRequest
            {
                LocalSalesCount = 10,
                ForeignSalesCount = 10,
                AverageSaleAmount = 100m
            };

            // Act
            var result = controller.Calculate(request) as OkObjectResult;
            var data = result.Value as CommissionCalculationResponse;

            // Assert
            Assert.Equal(550, data.AvalphaTechnologiesCommissionAmount);
            Assert.Equal(95.5m, data.CompetitorCommissionAmount);
        }

    }
}
