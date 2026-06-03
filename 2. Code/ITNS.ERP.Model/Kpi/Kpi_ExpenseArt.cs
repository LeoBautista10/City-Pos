using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
    public class Kpi_ExpenseArt : CommonTableTrackingWithId
    {
        public int Kpi_ExpensePOId_FK { get; set; }
        public int ArticleId_FK { get; set; }
        public decimal UnitCost { get; set; }
        public decimal NewUnitCost { get; set; }
        public decimal TotalEXInv { get; set; }
        public int Type { get; set; }
        public decimal TotalKG { get; set; }
        public virtual User User { get; set; }
        public virtual Kpi_ExpensePO Kpi_ExpensePO { get; set; }
        public virtual Article Article { get; set; }
    }
}
