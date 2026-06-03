using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
    public class RetailTypeSaleSubGroupTwo : CommonTableTrackingWithId
    {
        public RetailTypeSaleSubGroupTwo()
        {

        }
        public int RetailTypeSaleId_FK { get; set; }
        public int Cat_ThirdGroupId_FK { get; set; }

        public virtual RetailTypeSale RetailTypeSale { get; set; }
        public virtual ThirdGroup ThirdGroup { get; set; }
    }
}
