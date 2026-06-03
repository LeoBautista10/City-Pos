using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.ReportsServices.Entities.ledger
{
   public class ConfigurationLedgerLMXVM
    {
        public int? Id { get; set; }
        public bool EnableDistributionCost { get; set; } = false;
        public decimal DistributionCost { get; set; } = 0;
        public bool EnableFinanceCost { get; set; } = false;
        public decimal FinanceCostIn { get; set; } = 0;
        public decimal FinanceCostOut { get; set; } = 0;

        public ConfigurationLedgerLMXVM(Model.ConfigurationLedgerLMX c)
        {
            this.Id = c.Id;
            this.EnableDistributionCost = c.EnableDistributionCost;
            this.DistributionCost = c.DistributionCost;
            this.EnableFinanceCost = c.EnableFinanceCost;
            this.FinanceCostIn = c.FinanceCostIn;
            this.FinanceCostOut = c.FinanceCostOut;

        }

        public ConfigurationLedgerLMXVM() { }
    }
}
