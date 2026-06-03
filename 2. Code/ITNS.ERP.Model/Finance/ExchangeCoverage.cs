using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
    public class ExchangeCoverage: CommonTableTrackingWithId
    {
        public ExchangeCoverage()
        {
            this.PurchaseOrderExternal = new HashSet<PurchaseOrderExternal>();

        }
        public int Folio { get; set; }
        public int CompanyId_FK { get; set; }
        public int CurrencyId_FK { get; set; }
        public decimal ExchangeRate { get; set; }
        public string Contract { get; set; }
        public DateTime DateContract { get; set; }
        public DateTime DueDate { get; set; }
        public string Observation { get; set; }
        public bool Active { get; set; }


        public Company Company { get; set; }
        public Currency Currency { get; set; }
        public virtual ICollection<PurchaseOrderExternal> PurchaseOrderExternal { get; set; } 
        
    }
}
