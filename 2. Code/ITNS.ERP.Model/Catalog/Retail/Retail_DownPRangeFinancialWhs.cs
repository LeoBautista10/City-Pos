using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
   public class Retail_DownPRangeFinancialWhs : CommonTableTrackingWithId
    {
        public int Cat_Retail_DownPRangeFinancialId_FK { get; set; }
        public int WHS_WarehouseId_FK { get; set; }

        public virtual Retail_DownPRangeFinancial Retail_DownPRangeFinancial { get; set; }
        public virtual Warehouse Warehouse { get; set; }


    }
}
