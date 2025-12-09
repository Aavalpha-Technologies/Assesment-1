using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace avalpha.models.DTOs
{
    public sealed class CommissionBreakdown
    {
        public decimal Local { get; init; }
        public decimal Foreign { get; init; }
        public decimal Total => Local + Foreign;
    }
}
