using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
   public class RetailTypeSaleFiles:CommonTableTrackingWithId
    {
        public RetailTypeSaleFiles()
        {
            
        }

        public int RetailTypeSaleId_FK { get; set; }
        public int RetailTypeFilesId_Fk { get; set; }
        public virtual RetailTypeSale RetailTypeSale { get; set; }
        public virtual RetailTypeFiles RetailTypeFiles { get; set; }
    }
}
