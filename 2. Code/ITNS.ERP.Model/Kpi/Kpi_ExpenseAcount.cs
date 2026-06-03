using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
    public class Kpi_ExpenseAcount : CommonTableTrackingWithId
    {
        public Kpi_ExpenseAcount() { }
        public decimal Total { get; set; }
        public string AccountCode { get; set; }
        public int AccountId_FK { get; set; }
        public int Kpi_ExpensePOId_FK { get; set; }
        public virtual Kpi_ExpensePO Kpi_ExpensePO { get; set; }
        public virtual Account Account { get; set; }
    }
}
