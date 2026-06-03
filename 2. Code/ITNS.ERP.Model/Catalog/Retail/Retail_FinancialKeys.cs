using ITNS.ERP.Model.System.enums.Retail;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
   public class Retail_FinancialKeys : CommonTableTrackingWithId
    {

        public Retail_FinancialKeys()
        {
           this.WarehouseFinancial = new HashSet<WarehouseFinancial>();
        }
        public int Cat_CompanyId_FK { get; set; }
        public FinancialCompanies Financial { get; set; }
        public string Credential { get; set; }
        public string CredentialId { get; set; }
        public bool Active { get; set; }

        public virtual ICollection<WarehouseFinancial> WarehouseFinancial { get; set; }
    }
}
