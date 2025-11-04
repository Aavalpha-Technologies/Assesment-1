using AvalphaTechnologies.CommissionCalculator;
using AvalphaTechnologies.CommissionCalculator.Controllers;
using Microsoft.AspNetCore.Mvc.Testing;
using System.Net.Http.Json;
using Xunit;

public class CommissionApiTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient _client;

    public CommissionApiTests(WebApplicationFactory<Program> factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task CalculateEndpoint_ReturnsOk()
    {
        var request = new CommissionCalculationRequest
        {
            LocalSalesCount = 10,
            ForeignSalesCount = 10,
            AverageSaleAmount = 100m
        };

        var response = await _client.PostAsJsonAsync("/api/Commission", request);
        response.EnsureSuccessStatusCode();

        var data = await response.Content.ReadFromJsonAsync<CommissionCalculationResponse>();

        Assert.NotNull(data);
        Assert.Equal(10 * 100 * 0.2m + 10 * 100 * 0.35m, data.AvalphaTechnologiesCommissionAmount);
        Assert.Equal(10 * 100 * 0.02m + 10 * 100 * 0.0755m, data.CompetitorCommissionAmount);
    }
}
