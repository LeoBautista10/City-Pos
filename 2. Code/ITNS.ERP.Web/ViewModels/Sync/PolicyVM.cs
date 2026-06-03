using ITNS.ERP.Model;
using System;
using System.Collections.Generic;

namespace ITNS.ERP.Web.ViewModels.Sync
{
    public class PolicyVM
    {

        public int Id { get; set; }
        public string Account { get; set; }
        public string ChargeAccount { get; set; }
        public string SubscriptionAccount { get; set; }
        public decimal Ammount { get; set; }
        public decimal Ammount2 { get; set; }
        public string Concept { get; set; }
        public string Concept2 { get; set; }
        public string Reference { get; set; }
        public int PolicyType { get; set; }
        public DateTime? OriginalDate { get; set; }
        public int? Currency { get; set; }
        public int? InvoiceId { get; set; }
        public int Sys_PolicyProcessTypeId_FK { get; set; }
        public List<PolicyItemVM> PolicyItems { get; set; }
        public PolicyVM(Policy m)
        {
            this.Account = m.Account;
            this.Ammount = m.Ammount;
            this.Ammount2 = m.Ammount2;
            this.ChargeAccount = m.ChargeAccount;
            this.Concept = m.Concept;
            this.Concept2 = m.Concept2;
            this.Currency = m.Currency;
            this.OriginalDate = m.OriginalDate;
            this.PolicyType = m.PolicyType;
            this.SubscriptionAccount = m.SubscriptionAccount;
            this.InvoiceId = m.InvoiceId;
            List<PolicyItemVM> PolicyItems = new List<PolicyItemVM>();
            if (m.PolicyItems != null)
            {
                foreach (var item in m.PolicyItems)
                {
                    PolicyItems.Add(new PolicyItemVM(item));
                }
            }
            this.PolicyItems = PolicyItems;
        }

        public PolicyVM(SyncPOL m)
        {
            this.Ammount = m.Ammount;
            this.Concept = m.Concept;
            this.OriginalDate = m.Record_Original_Date;
            this.PolicyType = m.Cat_PolicyTypeId_FK;
            List<PolicyItemVM> PolicyItems = new List<PolicyItemVM>();
            if (m.SyncPOLDetail!= null)
            {
                foreach (var item in m.SyncPOLDetail)
                {
                    PolicyItems.Add(new PolicyItemVM(item));
                }
            }
            this.PolicyItems = PolicyItems;
        }
        public PolicyVM(SyncPOL m, bool Clone)
        {
            this.Ammount = m.Ammount;
            this.Concept = m.Concept;
            this.OriginalDate = m.Record_Original_Date;
            this.PolicyType = m.Cat_PolicyTypeId_FK;
            List<PolicyItemVM> PolicyItems = new List<PolicyItemVM>();
            if (m.SyncPOLDetail != null)
            {
                foreach (var item in m.SyncPOLDetail)
                {
                    PolicyItems.Add(new PolicyItemVM(item, Clone));
                }
            }
            this.PolicyItems = PolicyItems;
        }

        public PolicyVM() { }

    }
}