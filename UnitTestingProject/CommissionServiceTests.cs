using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UnitTestingProject
{
    using AvalphaTechnologies.CommissionCalculator.Services;
    using AvalphaTechnologies.CommissionCalculator.Models;
    using Xunit;

    public class CommissionServiceTests
    {
        private readonly ICommissionService _commissionService;

        public CommissionServiceTests()
        {
            _commissionService = new CommissionService();
        }

        [Fact]
        public void Calculate_ReturnsCorrectValues()
        {
            var service = new CommissionService();

            var req = new CommissionCalculationRequest
            {
                LocalSalesCount = 10,
                ForeignSalesCount = 10,
                AverageSaleAmount = 100
            };

            var res = service.Calculate(req);

            Assert.Equal(200, res.AvalphaCommission.Local);
            Assert.Equal(350, res.AvalphaCommission.Foreign);
            Assert.Equal(20, res.CompetitorCommission.Local);
            Assert.Equal(75.5m, res.CompetitorCommission.Foreign);
        }

        [Fact]
        public void CalculateCommission_ShouldReturnCorrectValue()
        {
            decimal salesAmount = 1000m;

            var req = new CommissionCalculationRequest
            {
                LocalSalesCount = 10,
                ForeignSalesCount = 10,
                AverageSaleAmount = 100
            };

            var res = _commissionService.Calculate(req);

            Assert.Equal(200, res.AvalphaCommission.Local);
            Assert.Equal(350, res.AvalphaCommission.Foreign);
            Assert.Equal(20, res.CompetitorCommission.Local);
            Assert.Equal(75.5m, res.CompetitorCommission.Foreign);
        }
    }

}
