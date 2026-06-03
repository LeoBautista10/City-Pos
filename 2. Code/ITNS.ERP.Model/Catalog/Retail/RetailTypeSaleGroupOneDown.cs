using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
    public class RetailTypeSaleGroupOneDown : CommonTableTrackingWithId
    {
        public RetailTypeSaleGroupOneDown()
        {

        }
        public int RetailTypeSaleId_FK { get; set; }
        public int Cat_GroupId_FK { get; set; }
        public virtual RetailTypeSale RetailTypeSale { get; set; }
        public virtual Group Group { get; set; }
    }
}
