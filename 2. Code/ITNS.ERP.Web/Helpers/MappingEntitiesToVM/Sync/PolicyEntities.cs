using ITNS.ERP.Model;
using ITNS.ERP.Web.ViewModels.Sync;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.Helpers.MappingEntitiesToVM.Sync
{
    public static class PolicyEntities
    {
        public static void NewPolicy(this Policy m, PolicyVM vm)
        {
            m.Account = vm.Account;
            m.Ammount = vm.Ammount;
            m.ChargeAccount = vm.ChargeAccount;
            m.Concept = vm.Concept;
            m.Currency = vm.Currency;
            m.OriginalDate = vm.OriginalDate;
            m.PolicyType = vm.PolicyType;
            m.SubscriptionAccount = vm.SubscriptionAccount;

            ICollection<PolicyItem> PolicyItems = new List<PolicyItem>();
            if (vm.PolicyItems != null)
            {
                foreach (var item in vm.PolicyItems)
                {
                    PolicyItem _item = new PolicyItem();
                    _item.Account = item.Account;
                    _item.Ammount = item.Ammount;
                    _item.Concept = item.Concept;
                    _item.MovementType = item.MovementType;

                    PolicyItems.Add(_item);
                }
                m.PolicyItems = PolicyItems;
            }
        }

    }
}