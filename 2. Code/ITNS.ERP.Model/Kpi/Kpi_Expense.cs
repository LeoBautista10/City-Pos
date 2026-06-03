using ITNS.ERP.Model;
using System.Collections.Generic;

namespace ITNS.ERP.Model
{
    public class Kpi_Expense : CommonTableTrackingWithId
    {
        public Kpi_Expense()
        {
            this.Kpi_ExpensePO = new HashSet<Kpi_ExpensePO>();
        }
        public int Year { get; set; }
        public int Month { get; set; }
        public decimal ExpenseAmount { get; set; }
        public decimal SaleAmount { get; set; }
        public decimal InventoryAmount { get; set; }
        public decimal TransitAmount { get; set; }
        public decimal TotalNotApply { get; set; }
        public decimal TotalSinPO { get; set; }
        public decimal TotalOtherPol { get; set; }
        public virtual User User { get; set; }
        public virtual ICollection<Kpi_ExpensePO> Kpi_ExpensePO { get; set; }
    }
}
