using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
   public class BranchTypeSales:CommonTableTrackingWithId
    {
        public int Whs_BranchId_FK { get; set; }
        public int Cat_Retail_TypeSaleId_FK { get; set; }

        public virtual Warehouse Warehouse { get; set; }
        public virtual RetailTypeSale RetailTypeSale { get; set; }
    }
}
