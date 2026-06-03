using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
    public class RequestQuotationFiles:CommonTableTrackingWithId
    {
        public RequestQuotationFiles() { }

        public int RequestQuotationID_FK { get; set; }
        public int Department { get; set; }
        public string Name { get; set; }
        public string Route { get; set; }

        public virtual RequestQuotation RequestQuotation { get; set; }

    }
}
