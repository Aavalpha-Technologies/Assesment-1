namespace api.Tests;

public class UnitTest1
{
    [Fact]
    public void Test1()
    {
{
    // Arrange
    var controller = new CommissionController();

    var request = new CommissionRequestDto
    {
        LocalSalesCount = 10,
        ForeignSalesCount = 10,
        AverageSaleAmount = 100
    };

    // Act
    var result = controller.Calculate(request);

    // Assert
    var okResult = Assert.IsType<OkObjectResult>(result.Result);
    var response = Assert.IsType<CommissionResponseDto>(okResult.Value);

    Assert.Equal(200, response.Avalpha.Local);
    Assert.Equal(350, response.Avalpha.Foreign);
    Assert.Equal(550, response.Avalpha.Total);

    Assert.Equal(20, response.Competitor.Local);
    Assert.Equal(75.5m, response.Competitor.Foreign);
    Assert.Equal(95.5m, response.Competitor.Total);
}
    }
}
