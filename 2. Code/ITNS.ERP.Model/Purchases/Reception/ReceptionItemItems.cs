using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
    public class ReceptionItemItems:CommonTableTrackingWithId//This model is use by Entry Orders
    {
        public ReceptionItemItems()
        {

        }
        public int RE_ReceptionItemId_FK { get; set; }
        public int Index { get; set; }
        public decimal NetWeight  { get; set; }
        public decimal? Tara { get; set; }
        public decimal? TotalWeight { get; set; }
        public bool Completed { get; set; }
        public decimal? UnitCost { get; set; }
        public bool IsItPaidInCash { get; set; }
        public int? WeighingMachineId_FK { get; set; }
        public virtual ReceptionItem ReceptionItem { get; set; }
        public virtual CompanyDevices CompanyDevices { get; set; }
    }
}
