using AvalphaTechnologies.CommissionCalculator.Models;
using AvalphaTechnologies.CommissionCalculator.Queries;
using FluentValidation.TestHelper;

[TestFixture]
public class CommissionCalculatorTests
{
    private CommissionCalculationRequestValidator _validator;

    [SetUp]
    public void Setup()
    {
        _validator = new CommissionCalculationRequestValidator();
    }


    [Test]
    public async Task Should_Calculate_Correct_Commission()
    {
        var result = await new CalculateCommissionQueryHandler().Handle(new CalculateCommissionQuery
        {
            LocalSalesCount = 100,
            ForeignSalesCount = 200,
            AverageSaleAmount = 1000
        }, new CancellationToken());

        Assert.AreEqual(result.AvalphaTechnologiesCommissionAmount, 90000);
        Assert.AreEqual(result.CompetitorCommissionAmount, 17100);
    }

    [Test]
    public void Should_Fail_When_AverageSaleAmount_Is_Negative()
    {
        var model = new CommissionCalculationRequest
        {
            AverageSaleAmount = -100
        };

        var result = _validator.TestValidate(model);

        result.ShouldHaveValidationErrorFor(x => x.AverageSaleAmount);
    }
}