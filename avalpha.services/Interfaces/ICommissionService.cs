using avalpha.models.Requests;
using avalpha.models.Responses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace avalpha.services.Interfaces
{
    public interface ICommissionService
    {
        CommissionCalculationResponse Calculate(CommissionCalculationRequest request);
    }
}
