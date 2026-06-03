using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
    public class RetailTypeSaleSubGroupDown : CommonTableTrackingWithId
    {


        public RetailTypeSaleSubGroupDown()
        {

        }

        public int RetailTypeSaleId_FK { get; set; }
        public int Cat_SubGroupId_FK { get; set; }
        public virtual RetailTypeSale RetailTypeSale { get; set; }
        public virtual SubGroup SubGroup { get; set; }
    }
}
