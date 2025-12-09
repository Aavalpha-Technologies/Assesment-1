using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace avalpha.models.POCO
{
    public class CommissionRateSettings
    {
        public decimal AvalphaLocal { get; init; }
        public decimal AvalphaForeign { get; init; }
        public decimal CompetitorLocal { get; init; }
        public decimal CompetitorForeign { get; init; }
    }

}
