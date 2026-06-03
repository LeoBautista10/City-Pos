using System;
using System.Collections.Generic;

namespace ITNS.ERP.Model
{
    public class RequestQuotationStandardDays : CommonTableTrackingWithId
    {
        public RequestQuotationStandardDays()
        {
        }
        
        public string Department { get; set; }
        public int Days { get; set; }
    }
}
