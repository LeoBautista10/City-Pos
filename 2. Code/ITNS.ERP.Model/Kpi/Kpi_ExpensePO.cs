using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
    public class Kpi_ExpensePO : CommonTableTrackingWithId
    {
        public Kpi_ExpensePO()
        {
            this.Kpi_ExpenseArt = new HashSet<Kpi_ExpenseArt>();
            this.Kpi_ExpenseAcount = new HashSet<Kpi_ExpenseAcount>();
        }
        public int Kpi_ExpenseId_FK { get; set; }
        public int PurchaseOrderId_FK { get; set; }
        public decimal TotalKG { get; set; }
        public decimal TotalExpense { get; set; }
        public decimal ExpenseKG { get; set; }
        public virtual User User { get; set; }
        public virtual Kpi_Expense Kpi_Expense { get; set; }
        public virtual PurchaseOrder PurchaseOrder { get; set; }
        public virtual ICollection<Kpi_ExpenseArt> Kpi_ExpenseArt { get; set; }
        public virtual ICollection<Kpi_ExpenseAcount> Kpi_ExpenseAcount { get; set; }
    }
}
