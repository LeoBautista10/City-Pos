using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
   public class ConfigurationLedgerLMX:CommonTableTrackingWithId
    {
        public bool EnableDistributionCost { get; set; }
        public decimal DistributionCost { get; set; }
        public bool EnableFinanceCost { get; set; }
        public decimal FinanceCostIn { get; set; }
        public decimal FinanceCostOut { get; set; }

        public int Cat_CompanyId_FK { get; set; }

        public Company Company { get; set; }


    }
}
