using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Catalog.SpecialOffers
{
    public class SpecialOfferCustomersVM
    {
        public int? Id { get; set; }
        public int? SpecialOfferId { get; set; }
        public int? CustomerId { get; set; }
        public string CustomerName { get; set; }
        public bool Enable { get; set; } = false;

        public SpecialOfferCustomersVM(Model.Customer _Customer) {
            this.CustomerId = _Customer.Id;
            this.CustomerName = _Customer.Name;
        }
        public SpecialOfferCustomersVM(SpecialOfferSpecificCustomers _Customer)
        {
            this.Id = _Customer.Id;
            this.SpecialOfferId = _Customer.Cat_SpecialOfferId_FK;
            this.CustomerId = _Customer.Cat_CustomerId_FK;
            this.CustomerName = _Customer.Customer.Name;
            this.Enable = true;
        }
        public SpecialOfferCustomersVM() { }

    }
}