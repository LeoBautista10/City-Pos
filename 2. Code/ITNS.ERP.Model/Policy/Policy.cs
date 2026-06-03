using System;
using System.Collections.Generic;

namespace ITNS.ERP.Model
{
    public class Policy
    {

        public Policy()
        {
            this.PolicyItems = new HashSet<PolicyItem>();
        }

        public int Id { get; set; }
        public string Account { get; set; }
        public string ChargeAccount { get; set; }
        public string SubscriptionAccount { get; set; }
        public decimal Ammount { get; set; }
        public decimal Ammount2 { get; set; }
        public decimal ExchangeRate { get; set; }
        public string Concept { get; set; }
        public string Concept2 { get; set; }
        public int RecordType { get; set; }
        public int PolicyType { get; set; }
        public DateTime? OriginalDate { get; set; }
        public int? Currency { get; set; }
        public int? InvoiceId { get; set; }
        public int Sys_PolicyProcessTypeId_FK { get; set; }

        public virtual ICollection<PolicyItem> PolicyItems { get; set; }


    }
}
