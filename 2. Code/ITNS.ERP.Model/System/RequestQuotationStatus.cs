using System;
using System.Collections.Generic;

namespace ITNS.ERP.Model
{
    public class RequestQuotationStatus
    {
        public RequestQuotationStatus()
        { 
            this.RequestQuotation = new HashSet<RequestQuotation>();
            this.RequestQuotationLog = new HashSet<RequestQuotationLog>();
        }

        public int Id { get; set; }
        public string Name { get; set; }
        public int Created_User { get; set; }
        public DateTime Created_Date { get; set; }


        public virtual ICollection<RequestQuotation> RequestQuotation { get; set; }
        public virtual ICollection<RequestQuotationLog> RequestQuotationLog { get; set; }
    }
}
