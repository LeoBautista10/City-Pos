using System;
using System.Collections.Generic;

namespace ITNS.ERP.Model
{
    public class MonthlyClosure : CommonTableTrackingWithId
    {
        public MonthlyClosure()
        {
            this.MonthlyClosureInvoices = new HashSet<MonthlyClosureInvoices>();
        }

        public int Cat_CompanyId_FK { get; set; }
        public int Year { get; set; }
        public int Month { get; set; }
        public decimal TotalPlanning { get; set; }
        public decimal StandardTotalMaterial { get; set; }
        public decimal StandardTotalMachine { get; set; }
        public decimal StandardTotalMan { get; set; }
        public decimal StandardTotal { get; set; }
        public decimal RealTotalMaterial { get; set; }
        public decimal RealTotalMachine { get; set; }
        public decimal RealTotalMan { get; set; }
        public decimal RealTotal { get; set; }
        public decimal ExtraTotalMaterial { get; set; }
        public decimal ExtraTotalMachine { get; set; }
        public decimal ExtraTotalMan { get; set; }
        public decimal ExtraTotal { get; set; }
        public bool Closed { get; set; }
        public DateTime? PolicyDate { get; set; }


        public virtual Company Company { get; set; }
        public virtual User User_Created { get; set; }
        public virtual User User_Modified { get; set; }
        public virtual ICollection<MonthlyClosureInvoices> MonthlyClosureInvoices { get; set; }
    }
}
