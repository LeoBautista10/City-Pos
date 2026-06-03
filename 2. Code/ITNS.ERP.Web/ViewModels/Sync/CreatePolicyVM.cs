using ITNS.ERP.Model;
using System;
using System.Collections.Generic;

namespace ITNS.ERP.Web.ViewModels.Sync
{
    public class CreatePolicyVM
    {

        public string ChargeAccount { get; set; }
        public string SubscriptionAccount { get; set; }
        public decimal Ammount { get; set; }
        public string Concept { get; set; }
        public int PolicyType { get; set; }
        public DateTime? OriginalDate { get; set; }
        public int? Currency { get; set; }
        public int? InvoiceId { get; set; }
        public IEnumerable<PolicyItemVM> PolicyItems { get; set; }
        public CreatePolicyVM(Policy m)
        {
            this.Ammount = m.Ammount;
            this.ChargeAccount = m.ChargeAccount;
            this.Concept = m.Concept;
            this.Currency = m.Currency;
            this.OriginalDate = m.OriginalDate;
            this.PolicyType = m.PolicyType;
            this.SubscriptionAccount = m.SubscriptionAccount;
            this.InvoiceId = m.InvoiceId;
            ICollection<PolicyItemVM> PolicyItems = new List<PolicyItemVM>();
            if (m.PolicyItems != null)
            {
                foreach (var item in m.PolicyItems)
                {
                    PolicyItems.Add(new PolicyItemVM(item));
                }
            }
            this.PolicyItems = PolicyItems;
        }

        public CreatePolicyVM() { }

    }
}