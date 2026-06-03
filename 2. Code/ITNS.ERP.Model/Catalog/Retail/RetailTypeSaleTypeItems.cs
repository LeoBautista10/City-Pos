using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
    public class RetailTypeSaleTypeItems : CommonTableTrackingWithId
    {
        public int RetailTypeSaleId_FK { get; set; }
        public System.enums.Retail.TypeItems RetailTypeItems { get; set; }

        public virtual RetailTypeSale RetailTypeSale { get; set; }
    }
}
