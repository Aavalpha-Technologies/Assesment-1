using AvalphaTechnologies.CommissionCalculator.Controllers;

namespace AvalphaTechnologies.CommissionCalculator.Tests
{
    public class CommissionCalculatorTests
    {
        [Fact]
        public void Calculate_Commission_ReturnsExpectedValues()
        {
            // Arrange
            var controller = new CommissionController();
            var request = new CommissionCalculationRequest
            {
                LocalSalesCount = 10,
                ForeignSalesCount = 10,
                AverageSaleAmount = 100
            };

            // Act
            var result = controller.Calculate(request) as Microsoft.AspNetCore.Mvc.OkObjectResult;
            var response = result?.Value as CommissionCalculationResponse;

            // Assert
            Assert.NotNull(response);
            Assert.Equal(550.00m, response!.AvalphaTechnologiesCommissionAmount);
            Assert.Equal(95.50m, response.CompetitorCommissionAmount);

            Assert.Equal(200.00m, response.Details.AvalphaLocal);
            Assert.Equal(350.00m, response.Details.AvalphaForeign);
            Assert.Equal(20.00m, response.Details.CompetitorLocal);
            Assert.Equal(75.50m, response.Details.CompetitorForeign);
        }

        [Fact]
        public void Calculate_ShouldReturnBadRequest_ForNegativeInput()
        {
            // Arrange
            var controller = new CommissionController();
            var request = new CommissionCalculationRequest
            {
                LocalSalesCount = -5,
                ForeignSalesCount = 10,
                AverageSaleAmount = 100
            };

            // Act
            var result = controller.Calculate(request);

            // Assert
            Assert.IsType<Microsoft.AspNetCore.Mvc.BadRequestObjectResult>(result);
        }
    }
}
